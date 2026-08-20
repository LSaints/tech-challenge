import { HttpErrorResponse } from '@angular/common/http';
import { KeyValuePipe } from '@angular/common';
import { Component, DestroyRef, computed, effect, inject, input, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Subject, takeUntil } from 'rxjs';

import { mensagemDeErro } from '../nucleo/api';
import { Plano } from '../planos/plano';
import { Beneficiario, StatusBeneficiario } from './beneficiario';
import { BeneficiarioServico, DadosCadastro, DadosEdicao } from './beneficiario-servico';

function validarCpf(cpf: string): boolean {
  if (!/^\d{11}$/.test(cpf)) {
    return false;
  }

  if (/^(\d)\1{10}$/.test(cpf)) {
    return false;
  }

  let soma = 0;
  for (let i = 0; i < 9; i++) {
    soma += parseInt(cpf.charAt(i), 10) * (10 - i);
  }
  let resto = (soma * 10) % 11;
  if (resto === 10) {
    resto = 0;
  }
  if (resto !== parseInt(cpf.charAt(9), 10)) {
    return false;
  }

  soma = 0;
  for (let i = 0; i < 10; i++) {
    soma += parseInt(cpf.charAt(i), 10) * (11 - i);
  }
  resto = (soma * 10) % 11;
  if (resto === 10) {
    resto = 0;
  }
  return resto === parseInt(cpf.charAt(10), 10);
}

@Component({
  selector: 'app-beneficiarios-formulario',
  imports: [FormsModule, KeyValuePipe],
  templateUrl: './beneficiario-formulario.html',
  styleUrl: './beneficiario-formulario.css'
})
export class BeneficiarioFormulario {
  private readonly destroy$ = new Subject<void>();
  private readonly destruicao = inject(DestroyRef);
  private readonly servico = inject(BeneficiarioServico);

  readonly beneficiario = input<Beneficiario | null>(null);
  readonly planos = input.required<Plano[]>();
  readonly salvou = output<void>();
  readonly cancelou = output<void>();

  protected readonly editando = computed(() => this.beneficiario() !== null);
  protected readonly titulo = computed(() => this.editando() ? 'Editar Beneficiário' : 'Novo Beneficiário');

  protected readonly StatusBeneficiario = StatusBeneficiario;

  protected nome_completo = '';
  protected cpf = '';
  protected data_nascimento = '';
  protected plano_id = '';
  protected status: StatusBeneficiario = StatusBeneficiario.Ativo;

  protected readonly salvando = signal(false);
  protected readonly erro = signal<string | null>(null);
  protected readonly errosCampos = signal<Record<string, string>>({});

  constructor() {
    this.destruicao.onDestroy(() => this.destroy$.next());
    effect(() => {
      const b = this.beneficiario();
      if (b) {
        this.nome_completo = b.nome_completo;
        this.cpf = b.cpf;
        this.data_nascimento = b.data_nascimento;
        this.plano_id = b.plano_id;
        this.status = b.status;
      } else {
        this.nome_completo = '';
        this.cpf = '';
        this.data_nascimento = '';
        this.plano_id = '';
        this.status = StatusBeneficiario.Ativo;
      }
    });
  }

  protected salvar(): void {
    this.erro.set(null);
    this.errosCampos.set({});

    const erros: Record<string, string> = {};

    if (!this.nome_completo.trim()) {
      erros['nome_completo'] = 'Nome é obrigatório.';
    } else if (this.nome_completo.trim().length < 3 || this.nome_completo.trim().length > 120) {
      erros['nome_completo'] = 'Nome deve ter de 3 a 120 caracteres.';
    }

    if (!this.editando()) {
      if (!this.cpf) {
        erros['cpf'] = 'CPF é obrigatório.';
      } else if (!validarCpf(this.cpf)) {
        erros['cpf'] = 'CPF inválido.';
      }
    }

    if (!this.data_nascimento) {
      erros['data_nascimento'] = 'Data de nascimento é obrigatória.';
    } else {
      const hoje = new Date();
      hoje.setHours(0, 0, 0, 0);
      const nascimento = new Date(this.data_nascimento + 'T00:00:00');
      if (nascimento >= hoje) {
        erros['data_nascimento'] = 'Data de nascimento deve ser no passado.';
      }
    }

    if (!this.plano_id) {
      erros['plano_id'] = 'Plano é obrigatório.';
    }

    if (Object.keys(erros).length > 0) {
      this.errosCampos.set(erros);
      return;
    }

    this.salvando.set(true);

    if (this.editando()) {
      const dados: DadosEdicao = {
        nome_completo: this.nome_completo.trim(),
        data_nascimento: this.data_nascimento,
        plano_id: this.plano_id,
        status: this.status
      };

      this.servico
        .editar(this.beneficiario()!.id, dados)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: () => {
            this.salvando.set(false);
            this.salvou.emit();
          },
          error: (resposta: HttpErrorResponse) => {
            this.erro.set(mensagemDeErro(resposta));
            this.salvando.set(false);
          }
        });
    } else {
      const dados: DadosCadastro = {
        nome_completo: this.nome_completo.trim(),
        cpf: this.cpf,
        data_nascimento: this.data_nascimento,
        plano_id: this.plano_id
      };

      this.servico
        .cadastrar(dados)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: () => {
            this.salvando.set(false);
            this.salvou.emit();
          },
          error: (resposta: HttpErrorResponse) => {
            this.erro.set(mensagemDeErro(resposta));
            this.salvando.set(false);
          }
        });
    }
  }

  protected cancelar(): void {
    this.cancelou.emit();
  }

  protected cpfFormatado(): string {
    const v = this.cpf;
    if (v.length !== 11) return v;
    return `${v.slice(0, 3)}.${v.slice(3, 6)}.${v.slice(6, 9)}-${v.slice(9)}`;
  }

  protected onCpfInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.cpf = input.value.replace(/\D/g, '').slice(0, 11);
    input.value = this.cpfFormatado();
  }
}

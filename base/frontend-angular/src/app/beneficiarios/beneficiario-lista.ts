import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { KeyValuePipe } from '@angular/common';
import { Subject, takeUntil } from 'rxjs';

import { mensagemDeErro } from '../nucleo/api';
import { Plano } from '../planos/plano';
import { PlanoServico } from '../planos/plano-servico';
import { Beneficiario, FiltrosBeneficiarios, StatusBeneficiario } from './beneficiario';
import { BeneficiarioFormulario } from './beneficiario-formulario';
import { BeneficiarioServico } from './beneficiario-servico';

@Component({
  selector: 'app-beneficiarios-lista',
  imports: [FormsModule, KeyValuePipe, BeneficiarioFormulario],
  templateUrl: './beneficiario-lista.html',
  styleUrl: './beneficiario-lista.css'
})
export class BeneficiarioLista {
  private readonly destroy$ = new Subject<void>();
  private readonly destruicao = inject(DestroyRef);

  private readonly servico = inject(BeneficiarioServico);
  private readonly planoServico = inject(PlanoServico);

  protected readonly StatusBeneficiario = StatusBeneficiario;

  protected readonly beneficiarios = signal<Beneficiario[]>([]);
  protected readonly carregando = signal(true);
  protected readonly erro = signal<string | null>(null);

  protected readonly planos = signal<Plano[]>([]);

  protected readonly pagina = signal(1);
  protected readonly tamanho = signal(10);
  protected readonly opcoesTamanho = [10, 20, 50, 100];
  protected readonly total = signal(0);
  protected readonly filtroStatus = signal<StatusBeneficiario | ''>('');
  protected readonly filtroPlanoId = signal('');

  protected readonly totalPaginas = computed(() => Math.ceil(this.total() / this.tamanho()));

  protected readonly mostrandoFormulario = signal(false);
  protected readonly beneficiarioEmEdicao = signal<Beneficiario | null>(null);

  constructor() {
    this.destruicao.onDestroy(() => this.destroy$.next());
    this.carregarPlanos();
    this.carregar();
  }

  protected carregar(): void {
    this.carregando.set(true);
    this.erro.set(null);

    const filtros: FiltrosBeneficiarios = {
      pagina: this.pagina(),
      tamanho: this.tamanho()
    };

    const status = this.filtroStatus();
    if (status) {
      filtros.status = status;
    }

    const planoId = this.filtroPlanoId();
    if (planoId) {
      filtros.plano_id = planoId;
    }

    this.servico
      .listar(filtros)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (resposta) => {
          this.beneficiarios.set(resposta.dados);
          this.total.set(resposta.total);
          this.carregando.set(false);
        },
        error: (resposta: HttpErrorResponse) => {
          this.erro.set(mensagemDeErro(resposta));
          this.carregando.set(false);
        }
      });
  }

  protected paginaAnterior(): void {
    this.pagina.set(this.pagina() - 1);
    this.carregar();
  }

  protected proximaPagina(): void {
    this.pagina.set(this.pagina() + 1);
    this.carregar();
  }

  protected aplicarFiltros(): void {
    this.pagina.set(1);
    this.carregar();
  }

  protected mudarTamanho(valor: number): void {
    this.tamanho.set(valor);
    this.pagina.set(1);
    this.carregar();
  }

  protected novo(): void {
    this.beneficiarioEmEdicao.set(null);
    this.mostrandoFormulario.set(true);
  }

  protected editar(beneficiario: Beneficiario): void {
    this.beneficiarioEmEdicao.set(beneficiario);
    this.mostrandoFormulario.set(true);
  }

  protected excluir(beneficiario: Beneficiario): void {
    if (!confirm(`Tem certeza que deseja excluir ${beneficiario.nome_completo}?`)) {
      return;
    }

    this.erro.set(null);

    this.servico
      .excluir(beneficiario.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.beneficiarios.update((lista) => lista.filter((b) => b.id !== beneficiario.id));
          this.total.update((t) => t - 1);
        },
        error: (resposta: HttpErrorResponse) => {
          this.erro.set(mensagemDeErro(resposta));
        }
      });
  }

  protected aoSalvar(): void {
    this.mostrandoFormulario.set(false);
    this.beneficiarioEmEdicao.set(null);
    this.carregar();
  }

  protected aoCancelar(): void {
    this.mostrandoFormulario.set(false);
    this.beneficiarioEmEdicao.set(null);
  }

  private carregarPlanos(): void {
    this.planoServico
      .listar()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (planos) => this.planos.set(planos),
        error: () => {}
      });
  }

  protected nomeDoPlano(planoId: string): string {
    const plano = this.planos().find((p) => p.id === planoId);
    return plano?.nome ?? 'Sem plano';
  }
}

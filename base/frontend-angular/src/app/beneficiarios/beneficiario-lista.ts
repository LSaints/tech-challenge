import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal, DestroyRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { KeyValuePipe } from '@angular/common';

import { mensagemDeErro } from '../nucleo/api';
import { Plano } from '../planos/plano';
import { PlanoServico } from '../planos/plano-servico';
import { Beneficiario, FiltrosBeneficiarios, StatusBeneficiario } from './beneficiario';
import { BeneficiarioServico } from './beneficiario-servico';

@Component({
  selector: 'app-beneficiarios-lista',
  imports: [FormsModule, KeyValuePipe],
  templateUrl: './beneficiario-lista.html',
  styleUrl: './beneficiario-lista.css'
})
export class BeneficiarioLista {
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
  protected readonly total = signal(0);
  protected readonly filtroStatus = signal<StatusBeneficiario | ''>('');
  protected readonly filtroPlanoId = signal('');

  protected readonly totalPaginas = computed(() => Math.ceil(this.total() / this.tamanho()));

  constructor() {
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
      .pipe(takeUntilDestroyed(this.destruicao))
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

  private carregarPlanos(): void {
    this.planoServico
      .listar()
      .pipe(takeUntilDestroyed())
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

import { HttpParams } from '@angular/common/http';
import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { API_BASE, RespostaPaginada } from '../nucleo/api';
import { Beneficiario, FiltrosBeneficiarios } from './beneficiario';

export interface DadosCadastro {
  nome_completo: string;
  cpf: string;
  data_nascimento: string;
  plano_id: string;
}

export interface DadosEdicao {
  nome_completo: string;
  data_nascimento: string;
  plano_id: string;
  status: string;
}

/**
 * Todo acesso à API passa por um serviço. Componente não chama HttpClient direto.
 */
@Injectable({ providedIn: 'root' })
export class BeneficiarioServico {
  private readonly http = inject(HttpClient);
  private readonly base = inject(API_BASE);

  listar(filtros: FiltrosBeneficiarios = {}): Observable<RespostaPaginada<Beneficiario[]>> {
    let params = new HttpParams();

    if (filtros.pagina != null) {
      params = params.set('pagina', String(filtros.pagina));
    }
    if (filtros.tamanho != null) {
      params = params.set('tamanho', String(filtros.tamanho));
    }
    if (filtros.status) {
      params = params.set('status', filtros.status);
    }
    if (filtros.plano_id) {
      params = params.set('plano_id', filtros.plano_id);
    }

    return this.http.get<RespostaPaginada<Beneficiario[]>>(
      `${this.base}/beneficiarios`,
      { params }
    );
  }

  cadastrar(dados: DadosCadastro): Observable<Beneficiario> {
    return this.http.post<Beneficiario>(`${this.base}/beneficiarios`, dados);
  }

  editar(id: string, dados: DadosEdicao): Observable<Beneficiario> {
    return this.http.put<Beneficiario>(`${this.base}/beneficiarios/${id}`, dados);
  }

  excluir(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/beneficiarios/${id}`);
  }
}

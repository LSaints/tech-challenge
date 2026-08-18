import { Plano } from '../planos/plano';

export interface Beneficiario {
  id: string;
  nome_completo: string;
  cpf: string;
  data_nascimento: string;
  status: StatusBeneficiario;
  plano_id: string;
  plano?: Plano;
  data_cadastro: string;
}

export enum StatusBeneficiario {
  Ativo = 'ATIVO',
  Inativo = 'INATIVO'
}

export interface FiltrosBeneficiarios {
  pagina?: number;
  tamanho?: number;
  status?: StatusBeneficiario;
  plano_id?: string;
}
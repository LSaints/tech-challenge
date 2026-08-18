import { Plano } from "../planos/plano";

export interface Beneficiario {
  id: string;
  nomeCompleto: string;
  cpf: string;
  dataNascimento: string;
  status: StatusBeneficiario;
  planoId: string;
  plano?: Plano;
  dataCadastro: string;
}

export enum StatusBeneficiario {
  Ativo = "ATIVO",
  Inativo = "INATIVO"
}
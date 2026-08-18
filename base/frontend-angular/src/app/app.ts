import { Component } from '@angular/core';

import { PlanosLista } from './planos/planos-lista';
import { BeneficiarioLista } from './beneficiarios/beneficiario-lista';

@Component({
  selector: 'app-root',
  imports: [PlanosLista, BeneficiarioLista],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {}

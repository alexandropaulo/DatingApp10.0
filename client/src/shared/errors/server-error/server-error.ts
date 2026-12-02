import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { ApiError } from '../../../app/types/error';

@Component({
  selector: 'app-server-error',
  imports: [],
  templateUrl: './server-error.html',
  styleUrl: './server-error.css',
})
export class ServerError {
  //protected error = signal<ApiError | null>(null); alterado pois faremos o sinal dentro do construtor da classe
  protected error: ApiError;
  private router = inject(Router);
  protected showDetails = false;

  constructor() {
    //const navigation = this.router.getCurrentNavigation(); função caiu em desuso
    const navigation = this.router.currentNavigation();
    this.error = navigation?.extras?.state?.['error']
  }

  detailsToggle() {
    this.showDetails = !this.showDetails;
  }
}

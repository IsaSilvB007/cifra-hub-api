import { Clipboard } from '@angular/cdk/clipboard';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { FamiliaResponse } from '../../core/models/familia.models';
import { FamiliaService } from '../../core/services/familia.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-familia',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatListModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './familia.component.html',
})
export class FamiliaComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly familiaService = inject(FamiliaService);
  private readonly toastService = inject(ToastService);
  private readonly clipboard = inject(Clipboard);

  readonly loading = signal(true);
  readonly submitting = signal(false);
  readonly familia = signal<FamiliaResponse | null>(null);

  readonly criarForm = this.fb.nonNullable.group({
    nome: ['', [Validators.required, Validators.minLength(2)]],
  });

  readonly entrarForm = this.fb.nonNullable.group({
    codigoConvite: ['', [Validators.required, Validators.minLength(4)]],
  });

  ngOnInit(): void {
    this.carregarFamilia();
  }

  carregarFamilia(): void {
    this.loading.set(true);
    this.familiaService
      .obterMinhaFamilia()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (res) => this.familia.set(res),
        error: (err: HttpErrorResponse) => {
          if (err.status === 404) {
            this.familia.set(null);
            return;
          }
          this.toastService.error('Não foi possível carregar os dados da família.');
        },
      });
  }

  criarFamilia(): void {
    if (this.criarForm.invalid || this.submitting()) {
      this.criarForm.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    const payload = { nome: this.criarForm.getRawValue().nome.trim() };

    this.familiaService
      .criarFamilia(payload)
      .pipe(finalize(() => this.submitting.set(false)))
      .subscribe({
        next: (res) => {
          this.familia.set(res);
          this.criarForm.reset();
          this.toastService.success('Família criada com sucesso!');
        },
        error: (err: HttpErrorResponse) => {
          const msg = (err.error as { message?: string } | null)?.message;
          this.toastService.error(msg ?? 'Não foi possível criar a família.');
        },
      });
  }

  entrarFamilia(): void {
    if (this.entrarForm.invalid || this.submitting()) {
      this.entrarForm.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    const payload = {
      codigoConvite: this.entrarForm.getRawValue().codigoConvite.trim(),
    };

    this.familiaService
      .entrarFamilia(payload)
      .pipe(finalize(() => this.submitting.set(false)))
      .subscribe({
        next: (res) => {
          this.familia.set(res);
          this.entrarForm.reset();
          this.toastService.success('Você entrou na família!');
        },
        error: (err: HttpErrorResponse) => {
          const msg = (err.error as { message?: string } | null)?.message;
          this.toastService.error(msg ?? 'Código de convite inválido ou expirado.');
        },
      });
  }

  copiarCodigo(codigo: string): void {
    this.clipboard.copy(codigo);
    this.toastService.success('Código de convite copiado!');
  }
}

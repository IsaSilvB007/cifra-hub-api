import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import {
  CategoriaResponse,
  CriarCategoriaRequest,
  TipoCategoria,
} from '../../../core/models/categoria.models';

@Component({
  selector: 'app-categoria-form-dialog',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
  ],
  templateUrl: './categoria-form-dialog.component.html',
})
export class CategoriaFormDialogComponent {
  private readonly fb = inject(FormBuilder);
  private readonly dialogRef = inject(MatDialogRef<CategoriaFormDialogComponent>);
  readonly categoria = inject<CategoriaResponse | null>(MAT_DIALOG_DATA, { optional: true });

  readonly TipoCategoria = TipoCategoria;
  readonly editando = Boolean(this.categoria);

  readonly form = this.fb.nonNullable.group({
    nome: [
      this.categoria?.nome ?? '',
      [Validators.required, Validators.minLength(2), Validators.maxLength(100)],
    ],
    tipo: [this.categoria?.tipo ?? TipoCategoria.Despesa, [Validators.required]],
  });

  cancelar(): void {
    this.dialogRef.close(null);
  }

  salvar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { nome, tipo } = this.form.getRawValue();
    const resultado: CriarCategoriaRequest = {
      nome: nome.trim(),
      tipo: Number(tipo) as TipoCategoria,
    };

    this.dialogRef.close(resultado);
  }
}

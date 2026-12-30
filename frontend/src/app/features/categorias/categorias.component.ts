import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { finalize } from 'rxjs';
import {
  CategoriaResponse,
  CriarCategoriaRequest,
  TipoCategoria,
} from '../../core/models/categoria.models';
import { CategoriaService } from '../../core/services/categoria.service';
import { ToastService } from '../../core/services/toast.service';
import { CategoriaFormDialogComponent } from './categoria-form-dialog/categoria-form-dialog.component';

type FiltroTipo = 'TODOS' | TipoCategoria;

@Component({
  selector: 'app-categorias',
  standalone: true,
  imports: [MatButtonModule, MatIconModule, MatDialogModule, MatProgressSpinnerModule],
  templateUrl: './categorias.component.html',
})
export class CategoriasComponent implements OnInit {
  private readonly categoriaService = inject(CategoriaService);
  private readonly toastService = inject(ToastService);
  private readonly dialog = inject(MatDialog);

  readonly TipoCategoria = TipoCategoria;

  readonly categorias = signal<CategoriaResponse[]>([]);
  readonly filtroTipo = signal<FiltroTipo>('TODOS');
  readonly loading = signal(false);
  readonly excluindoId = signal<number | null>(null);

  readonly categoriasFiltradas = computed(() => {
    const filtro = this.filtroTipo();
    const lista = this.categorias();

    if (filtro === 'TODOS') {
      return lista;
    }

    return lista.filter((c) => c.tipo === filtro);
  });

  readonly totalDespesas = computed(
    () => this.categorias().filter((c) => c.tipo === TipoCategoria.Despesa).length
  );

  readonly totalReceitas = computed(
    () => this.categorias().filter((c) => c.tipo === TipoCategoria.Receita).length
  );

  ngOnInit(): void {
    this.carregarCategorias();
  }

  carregarCategorias(): void {
    this.loading.set(true);

    this.categoriaService
      .listar()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (dados) => this.categorias.set(dados),
        error: (err: HttpErrorResponse) => {
          const msg = (err.error as { message?: string } | null)?.message;
          this.toastService.error(msg ?? 'Não foi possível carregar as categorias.');
        },
      });
  }

  selecionarFiltro(filtro: FiltroTipo): void {
    this.filtroTipo.set(filtro);
  }

  abrirModalCriar(): void {
    const ref = this.dialog.open<
      CategoriaFormDialogComponent,
      CategoriaResponse | null,
      CriarCategoriaRequest | null
    >(CategoriaFormDialogComponent, {
      width: '440px',
      data: null,
    });

    ref.afterClosed().subscribe((resultado) => {
      if (!resultado) {
        return;
      }

      this.categoriaService.criar(resultado).subscribe({
        next: () => {
          this.toastService.success('Categoria criada com sucesso!');
          this.carregarCategorias();
        },
        error: (err: HttpErrorResponse) => {
          const msg = (err.error as { message?: string } | null)?.message;
          this.toastService.error(msg ?? 'Não foi possível criar a categoria.');
        },
      });
    });
  }

  abrirModalEditar(categoria: CategoriaResponse): void {
    const ref = this.dialog.open<
      CategoriaFormDialogComponent,
      CategoriaResponse | null,
      CriarCategoriaRequest | null
    >(CategoriaFormDialogComponent, {
      width: '440px',
      data: categoria,
    });

    ref.afterClosed().subscribe((resultado) => {
      if (!resultado) {
        return;
      }

      this.categoriaService.atualizar(categoria.id, resultado).subscribe({
        next: () => {
          this.toastService.success('Categoria atualizada com sucesso!');
          this.carregarCategorias();
        },
        error: (err: HttpErrorResponse) => {
          const msg = (err.error as { message?: string } | null)?.message;
          this.toastService.error(msg ?? 'Não foi possível atualizar a categoria.');
        },
      });
    });
  }

  excluir(categoria: CategoriaResponse): void {
    const confirmou = window.confirm(
      `Tem certeza que deseja excluir a categoria "${categoria.nome}"?`
    );

    if (!confirmou) {
      return;
    }

    this.excluindoId.set(categoria.id);

    this.categoriaService
      .remover(categoria.id)
      .pipe(finalize(() => this.excluindoId.set(null)))
      .subscribe({
        next: () => {
          this.toastService.success('Categoria excluída com sucesso!');
          this.categorias.update((lista) => lista.filter((c) => c.id !== categoria.id));
        },
        error: (err: HttpErrorResponse) => {
          const msg = (err.error as { message?: string } | null)?.message;
          if (err.status === 409) {
            this.toastService.error(
              msg ?? 'Não é possível excluir uma categoria que possui despesas vinculadas.'
            );
            return;
          }
          this.toastService.error(msg ?? 'Não foi possível excluir a categoria.');
        },
      });
  }

  labelTipo(tipo: TipoCategoria): string {
    return tipo === TipoCategoria.Receita ? 'Receita' : 'Despesa';
  }
}

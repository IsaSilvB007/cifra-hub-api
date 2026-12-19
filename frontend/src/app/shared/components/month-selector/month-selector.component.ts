import { Component, computed, input, output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

export interface Competencia {
  mes: number; // 1..12
  ano: number;
}

@Component({
  selector: 'app-month-selector',
  standalone: true,
  imports: [MatButtonModule, MatIconModule],
  templateUrl: './month-selector.component.html',
})
export class MonthSelectorComponent {
  readonly mes = input<number>(new Date().getMonth() + 1);
  readonly ano = input<number>(new Date().getFullYear());
  readonly competenciaChange = output<Competencia>();

  readonly labelFormatado = computed(() => {
    const data = new Date(this.ano(), this.mes() - 1, 1);
    const texto = new Intl.DateTimeFormat('pt-BR', {
      month: 'long',
      year: 'numeric',
    }).format(data);

    return texto.charAt(0).toUpperCase() + texto.slice(1);
  });

  anterior(): void {
    const mesAtual = this.mes();
    const anoAtual = this.ano();

    if (mesAtual === 1) {
      this.competenciaChange.emit({ mes: 12, ano: anoAtual - 1 });
      return;
    }

    this.competenciaChange.emit({ mes: mesAtual - 1, ano: anoAtual });
  }

  proximo(): void {
    const mesAtual = this.mes();
    const anoAtual = this.ano();

    if (mesAtual === 12) {
      this.competenciaChange.emit({ mes: 1, ano: anoAtual + 1 });
      return;
    }

    this.competenciaChange.emit({ mes: mesAtual + 1, ano: anoAtual });
  }
}
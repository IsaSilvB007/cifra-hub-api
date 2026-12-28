import { Component } from '@angular/core';

@Component({
  selector: 'app-dashboard-placeholder',
  standalone: true,
  template: `
    <div class="rounded-lg border border-dashed border-slate-300 bg-white p-8 text-center">
      <h2 class="text-lg font-semibold text-slate-900">Em construção</h2>
      <p class="mt-1 text-sm text-slate-600">
        Área autenticada carregada com sucesso! As próximas tasks vão preencher esta tela.
      </p>
    </div>
  `,
})
export class DashboardPlaceholderComponent {}
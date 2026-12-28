import { Component, DestroyRef, computed, inject, input, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { BreakpointObserver } from '@angular/cdk/layout';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { AuthService } from '../../../core/services/auth.service';

export interface NavItem {
  label: string;
  route: string;
  icon: string;
}

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    MatSidenavModule,
    MatToolbarModule,
    MatListModule,
    MatButtonModule,
    MatIconModule,
  ],
  templateUrl: './layout.component.html',
})
export class LayoutComponent {
  private readonly breakpointObserver = inject(BreakpointObserver);
  private readonly destroyRef = inject(DestroyRef);
  private readonly authService = inject(AuthService);

  readonly userName = input<string>('Usuário');
  readonly logoutClick = output<void>();

  readonly isMobile = signal(false);
  readonly sidenavOpened = signal(true);

  readonly navItems: NavItem[] = [
    { label: 'Dashboard', route: '/dashboard', icon: 'dashboard' },
    { label: 'Despesas', route: '/despesas', icon: 'receipt_long' },
    { label: 'Categorias', route: '/categorias', icon: 'category' },
    { label: 'Família', route: '/familia', icon: 'groups' },
  ];

  readonly displayUserName = computed(
    () => this.authService.currentUser()?.nome ?? this.userName()
  );

  readonly userInitial = computed(() => {
    const nome = this.displayUserName().trim();
    return nome ? nome.charAt(0).toUpperCase() : 'U';
  });

  constructor() {
    this.breakpointObserver
      .observe('(max-width: 767px)')
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((result) => {
        const mobile = result.matches;
        this.isMobile.set(mobile);
        this.sidenavOpened.set(!mobile);
      });
  }

  toggleSidenav(): void {
    this.sidenavOpened.update((aberto) => !aberto);
  }

  onNavItemClick(): void {
    if (this.isMobile()) {
      this.sidenavOpened.set(false);
    }
  }

  onLogout(): void {
    if (this.isMobile()) {
      this.sidenavOpened.set(false);
    }
    this.authService.logout();
    this.logoutClick.emit();
  }
}
import { Component } from '@angular/core';
import { AuthService } from '../../admin/login/services/auth.service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent {

  sections: string[] = ['Ground', 'Random', 'EFlow', 'Neutral'];

  constructor(private authService: AuthService) { }

  checkClaim(claim: string): boolean {
    return this.authService.claimGuard(claim);
  }

}
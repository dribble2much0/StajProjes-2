import { AfterViewInit, Component, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { AlertifyService } from 'app/core/services/alertify.service';
import { AuthService } from '../../admin/login/services/auth.service';
import { Machine } from './models/machine';
import { MachineService } from './services/machine.service';

declare var jQuery: any;

@Component({
  selector: 'app-machine',
  templateUrl: './machine.component.html',
  styleUrls: ['./machine.component.scss']
})
export class MachineComponent implements AfterViewInit, OnInit {

  dataSource: MatTableDataSource<Machine>;
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns: string[] = ['id', 'name', 'machineType', 'update', 'delete'];
  machineTypes: string[] = ['Washing', 'Drying', 'Squeezing'];

  machineForm: FormGroup;

  constructor(
    private machineService: MachineService,
    private alertifyService: AlertifyService,
    private formBuilder: FormBuilder,
    private authService: AuthService) { }

  ngAfterViewInit(): void {
    this.getMachineList();
  }

  ngOnInit() {
    this.createMachineForm();
  }

  createMachineForm() {
    this.machineForm = this.formBuilder.group({
      id: [0],
      name: ['', [Validators.required, Validators.pattern('.*\\S.*')]],
      machineType: ['Washing', Validators.required]
    });
  }

  clearForm() {
    this.machineForm.reset({ id: 0, name: '', machineType: 'Washing' });
  }

  getMachineList() {
    this.machineService.getMachineList().subscribe(data => {
      this.dataSource = new MatTableDataSource(data);
      this.dataSource.paginator = this.paginator;
      this.dataSource.sort = this.sort;
    });
  }

  getMachineById(id: number) {
    this.clearForm();
    this.machineService.getMachineById(id).subscribe(data => {
      this.machineForm.patchValue(data);
    });
  }

  save() {
    if (this.machineForm.invalid) {
      this.machineForm.markAllAsTouched();
      return;
    }

    const machine: Machine = this.machineForm.value;

    if (machine.id == 0)
      this.addMachine(machine);
    else
      this.updateMachine(machine);
  }

  addMachine(machine: Machine) {
    this.machineService.addMachine(machine).subscribe(data => this.afterSave(data));
  }

  updateMachine(machine: Machine) {
    this.machineService.updateMachine(machine).subscribe(data => this.afterSave(data));
  }

  afterSave(message: string) {
    this.getMachineList();
    jQuery('#machine').modal('hide');
    this.alertifyService.success(message);
    this.clearForm();
  }

  deleteMachine(id: number) {
    this.machineService.deleteMachine(id).subscribe(data => {
      this.alertifyService.success(data);
      this.getMachineList();
    });
  }

  checkClaim(claim: string): boolean {
    return this.authService.claimGuard(claim);
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();
  }

}
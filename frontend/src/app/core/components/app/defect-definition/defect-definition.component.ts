import { AfterViewInit, Component, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { AlertifyService } from 'app/core/services/alertify.service';
import { AuthService } from '../../admin/login/services/auth.service';
import { DefectDefinition } from './models/defect-definition';
import { DefectDefinitionService } from './services/defect-definition.service';

declare var jQuery: any;

@Component({
  selector: 'app-defect-definition',
  templateUrl: './defect-definition.component.html',
  styleUrls: ['./defect-definition.component.scss']
})
export class DefectDefinitionComponent implements AfterViewInit, OnInit {

  dataSource: MatTableDataSource<DefectDefinition>;
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns: string[] = ['id', 'name', 'isDefect', 'orderIndex', 'section', 'colorCode', 'update', 'delete'];
  sections: string[] = ['Ground', 'Random', 'EFlow', 'Neutral'];

  defectDefinitionForm: FormGroup;

  constructor(
    private defectDefinitionService: DefectDefinitionService,
    private alertifyService: AlertifyService,
    private formBuilder: FormBuilder,
    private authService: AuthService) { }

  ngAfterViewInit(): void {
    this.getDefectDefinitionList();
  }

  ngOnInit() {
    this.createDefectDefinitionForm();
  }

  createDefectDefinitionForm() {
    this.defectDefinitionForm = this.formBuilder.group({
      id: [0],
      name: ['', [Validators.required, Validators.pattern('.*\\S.*')]],
      isDefect: [true],
      orderIndex: [1, [Validators.required, Validators.min(1), Validators.pattern('^[0-9]+$')]],
      section: ['Ground', Validators.required],
      colorCode: ['#eeeeee', Validators.required]
    });
  }

  clearForm() {
    this.defectDefinitionForm.reset({ id: 0, name: '', isDefect: true, orderIndex: 1, section: 'Ground', colorCode: '#eeeeee' });
  }

  getDefectDefinitionList() {
    this.defectDefinitionService.getDefectDefinitionList().subscribe(data => {
      this.dataSource = new MatTableDataSource(data);
      this.dataSource.paginator = this.paginator;
      this.dataSource.sort = this.sort;
    });
  }

  getDefectDefinitionById(id: number) {
    this.clearForm();
    this.defectDefinitionService.getDefectDefinitionById(id).subscribe(data => {
      this.defectDefinitionForm.patchValue(data);
    });
  }

  save() {
    if (this.defectDefinitionForm.invalid) {
      this.defectDefinitionForm.markAllAsTouched();
      return;
    }

    const defectDefinition: DefectDefinition = this.defectDefinitionForm.value;

    if (defectDefinition.id == 0)
      this.addDefectDefinition(defectDefinition);
    else
      this.updateDefectDefinition(defectDefinition);
  }

  addDefectDefinition(defectDefinition: DefectDefinition) {
    this.defectDefinitionService.addDefectDefinition(defectDefinition).subscribe(data => this.afterSave(data));
  }

  updateDefectDefinition(defectDefinition: DefectDefinition) {
    this.defectDefinitionService.updateDefectDefinition(defectDefinition).subscribe(data => this.afterSave(data));
  }

  afterSave(message: string) {
    this.getDefectDefinitionList();
    jQuery('#defectDefinition').modal('hide');
    this.alertifyService.success(message);
    this.clearForm();
  }

  deleteDefectDefinition(id: number) {
    this.defectDefinitionService.deleteDefectDefinition(id).subscribe(data => {
      this.alertifyService.success(data);
      this.getDefectDefinitionList();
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
import { Component, OnInit } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { AlertifyService } from 'app/core/services/alertify.service';
import Swal from 'sweetalert2';
import { DefectDefinition } from '../defect-definition/models/defect-definition';
import { DefectDefinitionService } from '../defect-definition/services/defect-definition.service';
import { MachineService } from '../machine/services/machine.service';
import { OrderService } from '../order/services/order.service';
import { SelectedDefect } from './models/selected-defect';
import { QualityControlService } from './services/quality-control.service';

@Component({
  selector: 'app-quality-control',
  templateUrl: './quality-control.component.html',
  styleUrls: ['./quality-control.component.scss']
})
export class QualityControlComponent implements OnInit {

  section: string;
  isStarted = false;
  isSaving = false;

  controlForm: FormGroup;

  // autocomplete inputs of the form
  selectFields = [
    { name: 'order', label: 'Order', list: [] },
    { name: 'washingMachine', label: 'WashingMachine', list: [] },
    { name: 'dryingMachine', label: 'DryingMachine', list: [] },
    { name: 'squeezingMachine', label: 'SqueezingMachine', list: [] },
    { name: 'machinist', label: 'Machinist', list: [] },
    { name: 'sectionManager', label: 'SectionManager', list: [] }
  ];

  qualityControlId: number;
  defectDefinitions: DefectDefinition[] = [];
  selectedDefects: SelectedDefect[] = [];
  evaluation = '';

  // stopwatch
  startTime: number;
  elapsedTime = 0;

  constructor(
    private formBuilder: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private translateService: TranslateService,
    private alertifyService: AlertifyService,
    private orderService: OrderService,
    private machineService: MachineService,
    private defectDefinitionService: DefectDefinitionService,
    private qualityControlService: QualityControlService) { }

  ngOnInit() {
    this.section = this.route.snapshot.paramMap.get('section');
    this.createControlForm();
    this.getLists();
  }

  createControlForm() {
    this.controlForm = this.formBuilder.group({
      order: ['', [Validators.required, this.selectedFromList]],
      washingMachine: ['', [Validators.required, this.selectedFromList]],
      dryingMachine: ['', [Validators.required, this.selectedFromList]],
      squeezingMachine: ['', [Validators.required, this.selectedFromList]],
      machinist: ['', [Validators.required, this.selectedFromList]],
      sectionManager: ['', [Validators.required, this.selectedFromList]],
      totalProductCount: [null, [Validators.required, Validators.min(1), Validators.pattern('^[0-9]+$')]],
      tarpaulinNumber: ['', [Validators.required, Validators.pattern('.*\\S.*')]],
      isNight: [false]
    });
  }

  getLists() {
    this.orderService.getOrderList().subscribe(data => {
      this.setList('order', data.map(x => ({ id: x.id, label: x.orderNumber, modelName: x.modelName, fabricType: x.fabricType })));
    });

    this.machineService.getMachineList().subscribe(data => {
      const machines = data.map(x => ({ id: x.id, label: x.name, machineType: x.machineType }));
      this.setList('washingMachine', machines.filter(x => x.machineType == 'Washing'));
      this.setList('dryingMachine', machines.filter(x => x.machineType == 'Drying'));
      this.setList('squeezingMachine', machines.filter(x => x.machineType == 'Squeezing'));
    });

    this.qualityControlService.getMachinists().subscribe(data => this.setList('machinist', data));
    this.qualityControlService.getSectionManagers().subscribe(data => this.setList('sectionManager', data));

    this.defectDefinitionService.getDefectDefinitionListBySection(this.section).subscribe(data => {
      this.defectDefinitions = data;
    });
  }

  setList(name: string, list: any[]) {
    this.selectFields.find(x => x.name == name).list = list;
  }

  // Value is an object only when it is selected from the autocomplete list
  selectedFromList(control: AbstractControl) {
    if (control.value && typeof control.value == 'string')
      return { notSelected: true };
    return null;
  }

  filterList(list: any[], value: any) {
    if (!value || typeof value != 'string')
      return list;
    const text = this.toLower(value);
    return list.filter(x => this.toLower(x.label).includes(text));
  }

  toLower(text: string) {
    return text.toLocaleLowerCase('tr-TR').replace(/ı/g, 'i');
  }

  displayLabel(item: any) {
    return item ? item.label : '';
  }

  startControl() {
    if (this.controlForm.invalid) {
      this.controlForm.markAllAsTouched();
      return;
    }

    const form = this.controlForm.value;
    this.isSaving = true;

    this.qualityControlService.addQualityControl({
      section: this.section,
      orderId: form.order.id,
      washingMachineId: form.washingMachine.id,
      dryingMachineId: form.dryingMachine.id,
      squeezingMachineId: form.squeezingMachine.id,
      machinistUserId: Number(form.machinist.id),
      sectionManagerUserId: Number(form.sectionManager.id),
      totalProductCount: Number(form.totalProductCount),
      tarpaulinNumber: form.tarpaulinNumber,
      shift: form.isNight ? 'Night' : 'Day'
    }).subscribe(data => {
      this.isSaving = false;
      this.qualityControlId = data.id;
      this.isStarted = true;
      this.startTimer();
    }, () => this.isSaving = false);
  }

  startTimer() {
    this.startTime = Date.now();
  }

  stopTimer() {
    this.elapsedTime += Date.now() - this.startTime;
  }

  get controlledCount() {
    return this.selectedDefects.reduce((total, x) => total + x.count, 0);
  }

  get defectCount() {
    return this.selectedDefects.filter(x => x.isDefect).reduce((total, x) => total + x.count, 0);
  }

  getPercent(count: number) {
    return this.controlledCount == 0 ? 0 : count * 100 / this.controlledCount;
  }

  addDefect(defectDefinition: DefectDefinition) {
    if (this.controlledCount >= this.controlForm.value.totalProductCount) {
      this.alertifyService.error('TotalProductCountExceeded');
      return;
    }

    this.isSaving = true;
    this.qualityControlService.addDefect(this.qualityControlId, defectDefinition.id).subscribe(() => {
      this.isSaving = false;
      const selected = this.selectedDefects.find(x => x.defectDefinitionId == defectDefinition.id);

      if (selected) {
        selected.count++;
      } else {
        this.selectedDefects.push({
          defectDefinitionId: defectDefinition.id,
          name: defectDefinition.name,
          isDefect: defectDefinition.isDefect,
          count: 1
        });
      }
    }, () => this.isSaving = false);
  }

  deleteDefect(defectDefinitionId: number) {
    this.isSaving = true;
    this.qualityControlService.deleteDefect(this.qualityControlId, defectDefinitionId).subscribe(() => {
      this.isSaving = false;
      this.selectedDefects = this.selectedDefects.filter(x => x.defectDefinitionId != defectDefinitionId);
    }, () => this.isSaving = false);
  }

  finishControl(finishType: string) {
    this.isSaving = true;
    this.stopTimer();

    this.qualityControlService.finishQualityControl(this.qualityControlId, {
      finishType: finishType,
      evaluation: this.evaluation,
      durationSeconds: Math.round(this.elapsedTime / 1000)
    }).subscribe(() => {
      this.isSaving = false;
      this.showFinishPopup();
    }, () => {
      this.isSaving = false;
      this.startTimer();
    });
  }

  showFinishPopup() {
    Swal.fire({
      icon: 'success',
      title: this.translateService.instant('SaveSuccessful'),
      showCancelButton: true,
      confirmButtonText: this.translateService.instant('BackToHome'),
      cancelButtonText: this.translateService.instant('StayOnThisPage'),
      allowOutsideClick: false,
      allowEscapeKey: false
    }).then(result => {
      if (result.isConfirmed)
        this.router.navigateByUrl('/dashboard');
      else
        this.startTimer();
    });
  }

}

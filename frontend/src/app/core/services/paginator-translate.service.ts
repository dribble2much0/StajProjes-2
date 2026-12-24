import { Injectable } from '@angular/core';
import { MatPaginatorIntl } from '@angular/material/paginator';
import { TranslateService } from '@ngx-translate/core';

@Injectable()
export class PaginatorTranslateService extends MatPaginatorIntl {

  constructor(private translateService: TranslateService) {
    super();

    this.translateService.stream(['ItemsPerPage', 'NextPage', 'PreviousPage']).subscribe(words => {
      this.itemsPerPageLabel = words['ItemsPerPage'];
      this.nextPageLabel = words['NextPage'];
      this.previousPageLabel = words['PreviousPage'];
      this.changes.next();
    });
  }

  getRangeLabel = (page: number, pageSize: number, length: number) => {
    if (length == 0)
      return '0 / 0';
    const start = page * pageSize;
    return `${start + 1} - ${Math.min(start + pageSize, length)} / ${length}`;
  }

}
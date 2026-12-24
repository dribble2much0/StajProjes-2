import { Injectable } from '@angular/core';
import { HttpEvent, HttpInterceptor, HttpHandler, HttpRequest, HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, throwError } from "rxjs";
import { catchError,filter,switchMap, take } from 'rxjs/operators';
import { TokenService } from '../components/admin/login/services/token.service';
import { AlertifyService } from '../services/alertify.service';


@Injectable()
export class AuthInterceptorService implements HttpInterceptor {
  constructor(private tokenService:TokenService, private alertifyService:AlertifyService, private router:Router) {

  }
  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {

    req = this.addToken(req);

    return next.handle(req).pipe(
      catchError((error) => {
        if (error instanceof HttpErrorResponse && error.status === 401 && !req.url.includes('/Auth/')) {
          return this.handle401Error(req,next);
        }
        else if (req.url.includes('/Auth/refresh-token')) {
          return throwError(error);
        }
        else {
          return this.showError(error);
        }        
      })
    )
  }
  // Api returns the translate code of the message
  private showError(error: any) {
    var isMessage = error.status >= 400 && error.status < 500 && error.error && typeof error.error == 'string';
    this.alertifyService.error(isMessage ? error.error : 'UnexpectedError');
    return throwError(error);
  }

  private addToken(req:HttpRequest<any>){
    var lang = localStorage.getItem("lang") || "tr-TR"
    
    //TODO: Refactoring needed
   
     return req.clone({
       setHeaders: {
         'Accept-Language': lang,
         'Authorization': `Bearer ${localStorage.getItem('token')}`

       },
      
       responseType: req.method == "DELETE" ? "text" : req.responseType
     });

   
  }
  private isRefreshing = false;
  private refreshTokenSubject: BehaviorSubject<any> = new BehaviorSubject<any>(null);

  private handle401Error(req: HttpRequest<any>, next: HttpHandler):Observable<HttpEvent<any>> {
    if(!this.isRefreshing)  {
      this.isRefreshing=true;
      this.refreshTokenSubject.next(null);

      return this.tokenService.refreshToken().pipe(
       catchError((error) => {
         // session can not be refreshed, user must login again
         this.isRefreshing = false;
         localStorage.removeItem('token');
         localStorage.removeItem('refreshToken');
         this.router.navigateByUrl('/login');
         return throwError(error);
       }),
       switchMap((token:any) => {
         this.isRefreshing = false;
         this.refreshTokenSubject.next(token.data.token);
         return next.handle(this.addToken(req)).pipe(catchError((error) => this.showError(error)));
       }));
    }
    else{
        return this.refreshTokenSubject.pipe(
          filter(token => token != null),
          take(1),
          switchMap(jwt => {
            return next.handle(this.addToken(req));
          })
        )
    }
  }
  
}

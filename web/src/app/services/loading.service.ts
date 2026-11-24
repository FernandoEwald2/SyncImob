import { Injectable, computed, signal } from '@angular/core';
import { Observable, finalize } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class LoadingService {
  private readonly pendingRequests = signal(0);

  readonly isLoading = computed(() => this.pendingRequests() > 0);

  trackObservable<T>(observable: Observable<T>): Observable<T> {
    this.pendingRequests.update((c) => c + 1);
    return observable.pipe(finalize(() => this.pendingRequests.update((c) => Math.max(0, c - 1))));
  }
}

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CreateTodoItemDto, TodoItemDto, UpdateTodoItemDto } from '../models/todo.models';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class TodoApiService {
  private readonly baseUrl = 'http://localhost:5091/api/todos';

  constructor(private http: HttpClient) {}

  getAll(): Observable<TodoItemDto[]> {
    return this.http.get<TodoItemDto[]>(this.baseUrl);
  }

  create(dto: CreateTodoItemDto): Observable<TodoItemDto> {
    return this.http.post<TodoItemDto>(this.baseUrl, dto);
  }

  toggle(id: number): Observable<void> {
    return this.http.patch<void>(`${this.baseUrl}/${id}/toggle`, null);
  }

  update(id: number, dto: UpdateTodoItemDto): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, dto);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}

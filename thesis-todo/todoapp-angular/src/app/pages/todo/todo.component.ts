import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { TodoApiService } from '../../services/todo-api.service';
import { CreateTodoItemDto, TodoItemDto, UpdateTodoItemDto } from '../../models/todo.models';

import { TodoAddFormComponent } from '../../components/todo-add-form/todo-add-form.component';
import { TodoListComponent } from '../../components/todo-list/todo-list.component';
import { TodoStatsComponent } from '../../components/todo-stats/todo-stats.component';

type Filter = 'all' | 'active' | 'done';

@Component({
  selector: 'app-todo',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    TodoAddFormComponent,
    TodoListComponent,
    TodoStatsComponent
  ],
  templateUrl: './todo.component.html'
})
export class TodoComponent implements OnInit {
  items: TodoItemDto[] = [];
  loading = false;
  error: string | null = null;

  filter: Filter = 'all';

  editOpen = false;
  editId = 0;
  editError: string | null = null;

  editForm;

  constructor(private api: TodoApiService, private fb: FormBuilder) {
    this.editForm = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', [Validators.maxLength(1000)]],
      isDone: [false]
    });
  }

  ngOnInit(): void {
    this.load();
  }

  get filteredItems(): TodoItemDto[] {
    switch (this.filter) {
      case 'active': return this.items.filter(x => !x.isDone);
      case 'done': return this.items.filter(x => x.isDone);
      default: return this.items;
    }
  }

  load() {
    this.error = null;
    this.loading = true;
    this.api.getAll().subscribe({
      next: data => { this.items = data; this.loading = false; },
      error: _ => { this.error = 'Nie udało się pobrać danych z API.'; this.loading = false; }
    });
  }

  onAdd(dto: CreateTodoItemDto) {
    this.error = null;
    this.loading = true;

    this.api.create(dto).subscribe({
      next: _ => this.load(),
      error: _ => { this.error = 'Nie udało się dodać zadania.'; this.loading = false; }
    });
  }

  onToggle(id: number) {
    this.error = null;
    this.loading = true;

    this.api.toggle(id).subscribe({
      next: _ => this.load(),
      error: _ => { this.error = 'Nie udało się zmienić statusu.'; this.loading = false; }
    });
  }

  onDelete(id: number) {
    if (!confirm('Czy na pewno usunąć zadanie?')) return;

    this.error = null;
    this.loading = true;

    this.api.delete(id).subscribe({
      next: _ => this.load(),
      error: _ => { this.error = 'Nie udało się usunąć zadania.'; this.loading = false; }
    });
  }

  openEdit(item: TodoItemDto) {
    this.editError = null;
    this.editId = item.id;

    this.editForm.setValue({
      title: item.title,
      description: item.description ?? '',
      isDone: item.isDone
    });

    this.editOpen = true;
  }

  closeEdit() {
    this.editOpen = false;
    this.editError = null;
    this.editId = 0;
  }

  saveEdit() {
    if (this.editForm.invalid) {
      this.editForm.markAllAsTouched();
      return;
    }

    this.loading = true;
    this.editError = null;

    const dto: UpdateTodoItemDto = {
      title: (this.editForm.value.title ?? '').trim(),
      description: this.editForm.value.description ?? null,
      isDone: !!this.editForm.value.isDone
    };

    this.api.update(this.editId, dto).subscribe({
      next: _ => { this.closeEdit(); this.load(); },
      error: _ => { this.editError = 'Nie udało się zapisać zmian.'; this.loading = false; }
    });
  }
}

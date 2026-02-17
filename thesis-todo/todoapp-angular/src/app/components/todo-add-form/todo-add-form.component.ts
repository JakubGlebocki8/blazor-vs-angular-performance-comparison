import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { CreateTodoItemDto } from '../../models/todo.models';

@Component({
  selector: 'app-todo-add-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './todo-add-form.component.html'
})
export class TodoAddFormComponent {
  @Input() disabled = false;
  @Input() error: string | null = null;
  @Output() add = new EventEmitter<CreateTodoItemDto>();

  form;

  constructor(private fb: FormBuilder) {
    this.form = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', [Validators.maxLength(1000)]]
    });
  }

  submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const dto: CreateTodoItemDto = {
      title: (this.form.value.title ?? '').trim(),
      description: this.form.value.description ?? null
    };

    this.add.emit(dto);
    this.form.reset();
  }
}

import { Component, Input } from '@angular/core';
import { TodoItemDto } from '../../models/todo.models';

@Component({
  selector: 'app-todo-stats',
  standalone: true,
  templateUrl: './todo-stats.component.html'
})
export class TodoStatsComponent {
  @Input() items: TodoItemDto[] = [];

  get total(): number {
    return this.items.length;
  }

  get done(): number {
    return this.items.filter(x => x.isDone).length;
  }

  get active(): number {
    return this.items.filter(x => !x.isDone).length;
  }
}

export interface TodoItemDto {
  id: number;
  title: string;
  description?: string | null;
  isDone: boolean;
}

export interface CreateTodoItemDto {
  title: string;
  description?: string | null;
}

export interface UpdateTodoItemDto {
  title: string;
  description?: string | null;
  isDone: boolean;
}

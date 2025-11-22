using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiApp1
{
    public class ToDoListViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<TodoItem> _tasks;
        private string _newTaskText;

        public ObservableCollection<TodoItem> Tasks
        {
            get => _tasks;
            set
            {
                _tasks = value;
                OnPropertyChanged();
            }
        }

        public string NewTaskText
        {
            get => _newTaskText;
            set
            {
                _newTaskText = value;
                OnPropertyChanged();
            }
        }

        public int TotalTasks { get; private set; }
        public int CompletedTasks { get; private set; }
            
        public Command AddTaskCommand { get; }
        public Command<TodoItem> ToggleCompletedCommand { get; }
        public Command<TodoItem> DeleteTaskCommand { get; }

        public ToDoListViewModel()
        {
            Tasks = new ObservableCollection<TodoItem>();

            AddTaskCommand = new Command(ExecuteAddTask, () => !string.IsNullOrWhiteSpace(NewTaskText));
            ToggleCompletedCommand = new Command<TodoItem>(ExecuteToggleCompleted);
            DeleteTaskCommand = new Command<TodoItem>(ExecuteDeleteTask);

            // Обновляем доступность команды добавления при изменении текста
            PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(NewTaskText))
                    AddTaskCommand.ChangeCanExecute();
            };
        }

        private void ExecuteAddTask()
        {
            if (!string.IsNullOrWhiteSpace(NewTaskText))
            {
                Tasks.Add(new TodoItem { Text = NewTaskText.Trim() });
                NewTaskText = string.Empty;
            }
        }

        private void ExecuteToggleCompleted(TodoItem task)
        {
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
            }
        }

        private void ExecuteDeleteTask(TodoItem task)
        {
            if (task != null)
            {
                Tasks.Remove(task);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

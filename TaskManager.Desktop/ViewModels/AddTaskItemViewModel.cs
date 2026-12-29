using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.ComponentModel.DataAnnotations;
using TaskManager.Desktop.Models;

namespace TaskManager.Desktop.ViewModels;

public partial class AddTaskItemViewModel : ObservableValidator, IAddTaskItemViewModel
{
    private readonly TaskItem _model;

    public AddTaskItemViewModel(TaskItem model)
    {
        _model = model;
        Title = _model.Title;
        IsCompleted = _model.IsCompleted;
    }

    public Guid Id => _model.Id;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Введите название.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Название должно быть до 100 символов.")]
    private string _title;

    [ObservableProperty]
    private bool _isCompleted;

    public DateTime CreatedAt => _model.CreatedAt;

    public TaskItem GetAppliedModel()
    {
        var result = new TaskItem
        {
            Id = _model.Id,
            Title = this.Title,
            CreatedAt = _model.CreatedAt,
            IsCompleted = this.IsCompleted
        };

        return result;
    }

    partial void OnTitleChanged(string value)
    {
        ValidateProperty(value, nameof(Title));
    }
}
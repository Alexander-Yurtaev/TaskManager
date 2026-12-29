using System;
using CommunityToolkit.Mvvm.ComponentModel;
using TaskManager.Desktop.Models;

namespace TaskManager.Desktop.ViewModels;

public partial class EditTaskItemViewModel : ObservableObject, IEditTaskItemViewModel
{
    private readonly TaskItem _model;

    public EditTaskItemViewModel(TaskItem model)
    {
        _model = model;
        IsCompleted = _model.IsCompleted;
    }

    public Guid Id => _model.Id;

    public string Title
    {
        get => _model.Title;
        set{}
    }

    public DateTime CreatedAt => _model.CreatedAt;

    [ObservableProperty]
    private bool _isCompleted;

    [ObservableProperty]
    private bool _hasChanged;

    public TaskItem GetAppliedModel()
    {
        var result = new TaskItem
        {
            Id = _model.Id,
            Title = _model.Title,
            CreatedAt = _model.CreatedAt,
            IsCompleted = this.IsCompleted
        };

        return result;
    }

    partial void OnIsCompletedChanged(bool value)
    {
        HasChanged = IsCompleted != _model.IsCompleted;
    }
}
using System;
using CommunityToolkit.Mvvm.ComponentModel;
using TaskManager.Desktop.Models;

namespace TaskManager.Desktop.ViewModels;

public partial class TaskItemViewModel : ViewModelBase
{
    public TaskItemViewModel(TaskItem model)
    {
        Model = model;

        Title = Model.Title;
        CreatedAt = Model.CreatedAt;
        IsNew = Model.Id == Guid.Empty;
        IsEditing = IsNew;
        IsCompleted = Model.IsCompleted;
        RefreshHasChanged();
    }

    public TaskItem Model { get; }

    [ObservableProperty]
    private bool _isEditing;

    [ObservableProperty]
    private string _title;

    public DateTime CreatedAt { get; }

    public bool IsNew { get; }

    [ObservableProperty]
    private bool _isCompleted;

    [ObservableProperty]
    private bool _isDeleted;

    [ObservableProperty] 
    private bool _hasChanged;

    partial void OnTitleChanged(string value)
    {
        RefreshHasChanged();
    }

    partial void OnIsCompletedChanged(bool value)
    {
        RefreshHasChanged();
    }

    public TaskItem GetAppliedModel()
    {
        return new TaskItem
        {
            Id = Model.Id,
            Title = this.Title,
            CreatedAt = Model.CreatedAt,
            IsCompleted = this.IsCompleted
        };
    }

    private void RefreshHasChanged()
    {
        HasChanged = (IsCompleted != Model.IsCompleted) || IsDeleted || IsNew;
    }
}
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using MileLogger.Database;
using MileLogger.DataModel;

namespace MileLogger.ViewModel;

public enum EditMode
{
    Create,
    Edit,
}

public abstract class ObservableModifyViewModel<T> : ObservableViewModel, IQueryAttributable where T : IDataModel, new()
{
    private readonly IGetEntity<T> _getEntity;
    
    public Command SaveCommand { get; }
    
    public Command DeleteCommand { get; }
    
    protected ObservableModifyViewModel(IGetEntity<T> getEntity)
    {
        _getEntity = getEntity;
        SaveCommand = new Command(() => CallAsyncActionOnce(SaveAsync), CanSave);
        DeleteCommand = new Command(() => CallAsyncActionOnce(DeleteAsync), CanDelete);
    }

    protected virtual bool CanSave() => true;

    protected virtual Task SaveAsync() => Task.CompletedTask;
    
    protected virtual bool CanDelete() => Mode == EditMode.Edit && DataModel is not null;
    
    protected virtual Task DeleteAsync() => Task.CompletedTask;

    private T? _dataModel;
    protected T? DataModel
    {
        get => _dataModel;
        private set => _dataModel = value;
    }
    
    private void LoadModel(int modelId)
    {
        if (Mode == EditMode.Edit || DataModel is not null)
        {
            Trace.TraceError($"Model '{modelId}' already set.");
            return;
        }

        if (_getEntity.Get(modelId) is not { } item)
        {
            Trace.TraceError($"Model '{modelId}' does not exist.");
            return;
        }

        DataModel = item;
        Mode = EditMode.Edit;
        
        DataModelLoaded(DataModel);
    }

    protected virtual void DataModelLoaded(T model) { }
    
    public EditMode Mode
    {
        get => _mode;
        private set => SetField(ref _mode, value);
    }
    
    void IQueryAttributable.ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(QueryArgConstants.ArgumentId, out var value))
        {
            LoadModel((int)value);
        }
    }

    private bool _alreadyCalling;

    private async void CallAsyncActionOnce(Func<Task> action)
    {
        try
        {
            if (_alreadyCalling)
                return;

            _alreadyCalling = true;
            await action();
        }
        catch (Exception ex)
        {
            Trace.TraceError(ex.ToString());
            await Shell.Current.DisplayAlert("Exception", ex.ToString(), "Ok");
        }
        finally
        {
            _alreadyCalling = false;
        }
    }
    
    private EditMode _mode = EditMode.Create;
}
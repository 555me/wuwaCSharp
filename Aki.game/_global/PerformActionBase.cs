using System;

public class PerformActionBase : IPerformActionBase
{
	public IActionParamMap? Param;

	public BasePerformComponent? PerformComp;

	public Action? OnFinish;

	public Action<int>? OnBeforeExecute;

	public Action<int>? OnAfterExecute;

	public EPerformAction Name { get; private set; }

	public int Id { get; set; }

	public EPerformMode Mode { get; set; }

	public EPerformGroup Group { get; set; }

	public bool Executed { get; set; }

	public virtual bool IsAtomic { get; }

	public bool IsValid { get; set; }

	public bool IsPersistent { get; set; }

	public PerformActionBase(EPerformAction name)
	{
		Name = name;
	}

	public void Execute()
	{
		if (IsValid)
		{
			if (Executed)
			{
				OnRestore();
				return;
			}
			Executed = true;
			OnBeforeExecute?.Invoke(Id);
			OnExecute();
		}
		else
		{
			OnFinish?.Invoke();
		}
	}

	protected void FinishExecute()
	{
		OnAfterExecute?.Invoke(Id);
		OnFinish?.Invoke();
	}

	public void Interrupt()
	{
		OnInterrupt();
	}

	public void Reset()
	{
		IsValid = false;
		Id = 0;
		Executed = false;
		Param = null;
		PerformComp = null;
		Mode = EPerformMode.Undetermined;
		Group = EPerformGroup.DefaultGroup;
		IsPersistent = false;
		OnFinish = null;
		OnBeforeExecute = null;
		OnReset();
	}

	protected virtual void OnExecute()
	{
	}

	protected virtual void OnInterrupt()
	{
	}

	protected virtual void OnRestore()
	{
		OnExecute();
	}

	protected virtual void OnReset()
	{
	}
}

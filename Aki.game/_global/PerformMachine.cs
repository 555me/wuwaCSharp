using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class PerformMachine
{
	private readonly BasePerformComponent PerformComp;

	public readonly EPerformGroup Group;

	private int InstanceId;

	public Dictionary<EPerformMode, PerformModeBase> Modes = new Dictionary<EPerformMode, PerformModeBase>();

	private EPerformMode CurrentMode;

	private readonly Dictionary<int, IPerformActionBase> PendingActionCache = new Dictionary<int, IPerformActionBase>();

	public IPerformActionBase? CurrentAction;

	public EntityHandle? EntityHandle;

	public int CurrentVolatileLoadId = -1;

	public int CurrentVolatileActionId = -1;

	public int CurrentVolatileMontageId = -1;

	public PerformMachine(BasePerformComponent performComp, EPerformGroup group = EPerformGroup.DefaultGroup)
	{
		PerformComp = performComp;
		Group = group;
	}

	public void Init()
	{
		Modes[EPerformMode.Plot] = new PlotMode(EPerformMode.Plot, PerformComp, this);
		Modes[EPerformMode.Action] = new ActionMode(EPerformMode.Action, PerformComp, this);
		Modes[EPerformMode.Ecology] = new EcologyMode(EPerformMode.Ecology, PerformComp, this);
		EntityHandle = CreatureModel.Instance.GetEntityById(((ObjectBase)((EntityComponent)PerformComp).Entity).Id);
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)PerformComp).Entity, EEventName.AnimCompActiveStateChange, (Delegate)new Action<bool>(OnAnimCompActiveStateChange));
	}

	public void Clear()
	{
		foreach (PerformModeBase value in Modes.Values)
		{
			value.Clear();
		}
		Modes.Clear();
		if (CurrentAction != null)
		{
			PerformActionPool.ReturnAction(CurrentAction);
		}
		CurrentAction = null;
		PendingActionCache.Clear();
		EntityHandle = null;
		CurrentVolatileLoadId = -1;
		CurrentVolatileActionId = -1;
		CurrentVolatileMontageId = -1;
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)PerformComp).Entity, EEventName.AnimCompActiveStateChange, (Delegate)new Action<bool>(OnAnimCompActiveStateChange));
	}

	public void CleanAction()
	{
		if (CurrentAction != null)
		{
			PerformActionPool.ReturnAction(CurrentAction);
			CurrentAction = null;
		}
		foreach (PerformModeBase value in Modes.Values)
		{
			value.Clear();
		}
	}

	public EPerformMode GetCurrentMode()
	{
		return CurrentMode;
	}

	public int DoAction(EPerformMode mode, EPerformAction actionType, IActionParamMap param, Action<int>? onBeforeExecute = null, Action<int>? onAfterExecute = null, bool bPersistent = false)
	{
		InstanceId++;
		int instanceId = InstanceId;
		IPerformActionBase action = PerformActionPool.GetAction(actionType, instanceId, param, PerformComp, Group, OnActionFinish, onBeforeExecute, onAfterExecute);
		action.IsValid = true;
		action.Mode = mode;
		action.IsPersistent = bPersistent;
		PendingActionCache[instanceId] = action;
		Modes[mode].PushAction(action, bRestore: false);
		Refresh();
		return instanceId;
	}

	public bool EnableAction(int id, bool bEnable)
	{
		if (!PendingActionCache.ContainsKey(id))
		{
			return false;
		}
		PendingActionCache[id].IsValid = bEnable;
		return true;
	}

	public void Update()
	{
		if (PendingActionCache.Count > 0)
		{
			Refresh();
		}
	}

	private void Refresh()
	{
		IPerformActionBase? currentAction = CurrentAction;
		if (currentAction != null && currentAction.IsAtomic)
		{
			return;
		}
		BaseAnimationComponent component = ((EntityComponent)PerformComp).Entity.GetComponent<BaseAnimationComponent>();
		if (component == null || !((EntityComponent)component).Active)
		{
			return;
		}
		bool flag = true;
		if (CurrentMode != EPerformMode.Undetermined && Modes[CurrentMode].CheckExit())
		{
			CurrentMode = EPerformMode.Undetermined;
		}
		if (CurrentMode == EPerformMode.Undetermined)
		{
			flag = CheckModeEnter(EPerformMode.Plot) || CheckModeEnter(EPerformMode.Action) || CheckModeEnter(EPerformMode.Ecology);
		}
		if (!flag)
		{
			return;
		}
		IPerformActionBase performActionBase = Modes[CurrentMode].PopAction();
		if (performActionBase == null)
		{
			return;
		}
		PendingActionCache.Remove(performActionBase.Id);
		if (CurrentAction != null)
		{
			if (!CurrentAction.IsPersistent || CurrentAction.Mode == CurrentMode)
			{
				PerformActionPool.ReturnAction(CurrentAction);
			}
			else
			{
				CurrentAction.Interrupt();
				PendingActionCache[performActionBase.Id] = performActionBase;
				Modes[CurrentAction.Mode].PushAction(CurrentAction, bRestore: true);
			}
		}
		CurrentAction = null;
		ExecuteAction(performActionBase);
		Refresh();
	}

	private bool CheckModeEnter(EPerformMode mode)
	{
		if (Modes[mode].CheckEnter())
		{
			CurrentMode = mode;
			return true;
		}
		return false;
	}

	private void ExecuteAction(IPerformActionBase actionInfo)
	{
		CurrentAction = actionInfo;
		actionInfo.Execute();
	}

	private void OnActionFinish()
	{
		PerformActionPool.ReturnAction(CurrentAction);
		CurrentAction = null;
		Refresh();
	}

	private void OnAnimCompActiveStateChange(bool enable)
	{
		if (enable)
		{
			Refresh();
		}
	}
}

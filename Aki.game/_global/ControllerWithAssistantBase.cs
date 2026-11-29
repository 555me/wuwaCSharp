using System.Collections.Generic;

public abstract class ControllerWithAssistantBase : ControllerBase
{
	protected Dictionary<int, ControllerAssistantBase>? Assistants;

	public override bool Init()
	{
		bool result = ((ControllerBase)this).Init();
		OnRegisterNetEvent();
		OnAddEvents();
		return result;
	}

	public override bool Clear()
	{
		OnUnRegisterNetEvent();
		OnRemoveEvents();
		return ((ControllerBase)this).Clear();
	}

	protected override bool OnInit()
	{
		InitAssistants();
		return true;
	}

	protected override bool OnClear()
	{
		ClearAssistant();
		return ((ControllerBase)this).OnClear();
	}

	protected virtual void OnRegisterNetEvent()
	{
		AssistantRegisterNetEvent();
	}

	protected virtual void OnUnRegisterNetEvent()
	{
		AssistantUnRegisterNetEvent();
	}

	protected virtual void OnAddEvents()
	{
		AssistantAddEvents();
	}

	protected virtual void OnRemoveEvents()
	{
		AssistantRemoveEvents();
	}

	private void InitAssistants()
	{
		Assistants = new Dictionary<int, ControllerAssistantBase>();
		RegisterAssistant();
	}

	protected virtual void RegisterAssistant()
	{
	}

	private void ClearAssistant()
	{
		if (Assistants == null)
		{
			return;
		}
		foreach (ControllerAssistantBase value in Assistants.Values)
		{
			value.Destroy();
		}
		Assistants.Clear();
		Assistants = null;
	}

	private void AssistantRegisterNetEvent()
	{
		if (Assistants == null)
		{
			return;
		}
		foreach (ControllerAssistantBase value in Assistants.Values)
		{
			value.OnRegisterNetEvent();
		}
	}

	private void AssistantUnRegisterNetEvent()
	{
		if (Assistants == null)
		{
			return;
		}
		foreach (ControllerAssistantBase value in Assistants.Values)
		{
			value.OnUnRegisterNetEvent();
		}
	}

	private void AssistantAddEvents()
	{
		if (Assistants == null)
		{
			return;
		}
		foreach (ControllerAssistantBase value in Assistants.Values)
		{
			value.OnAddEvents();
		}
	}

	private void AssistantRemoveEvents()
	{
		if (Assistants == null)
		{
			return;
		}
		foreach (ControllerAssistantBase value in Assistants.Values)
		{
			value.OnRemoveEvents();
		}
	}

	public void AddAssistant(int assistantType, ControllerAssistantBase? assistantObj)
	{
		if (assistantObj != null)
		{
			assistantObj.Init();
			Assistants[assistantType] = assistantObj;
		}
	}
}

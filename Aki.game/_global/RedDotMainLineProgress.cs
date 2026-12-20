using System;
using Aki.Game.Module.MainLineProgress;
using CSharpScript.Game.Common.Event;

public class RedDotMainLineProgress : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.BattleViewMenu;
	}

	protected override bool OnCheck(int uId = 0)
	{
		return MainLineProgressModel.Instance.HasTerminalRedDot();
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.MainLineProgressRedDotChanged, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)EventCheck);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, OnFunctionOpenChanged);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenChanged);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.MainLineProgressRedDotChanged, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenSet, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenChanged));
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenChanged));
	}

	private void OnFunctionOpenChanged(EFunctionType functionType, bool isOpen)
	{
		if (functionType == EFunctionType.MainLineProgress)
		{
			EventCheck();
		}
	}
}

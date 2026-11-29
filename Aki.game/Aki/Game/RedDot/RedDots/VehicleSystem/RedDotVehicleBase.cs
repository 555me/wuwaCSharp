using System;
using CSharpScript.Game.Common.Event;

namespace Aki.Game.RedDot.RedDots.VehicleSystem;

public abstract class RedDotVehicleBase : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnServerStorageInfoInited, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		EventSystem.Instance.Add(EEventName.OnFunctionOpenUpdateNotify, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnPlayerCurrencyChange, (Delegate)new Action<int>(OnPlayerCurrencyChange));
		EventSystem.Instance.Add(EEventName.OnResponseCommonItemFinished, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnServerStorageInfoInited, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdateNotify, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnPlayerCurrencyChange, (Delegate)new Action<int>(OnPlayerCurrencyChange));
		EventSystem.Instance.Remove(EEventName.OnResponseCommonItemFinished, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
	}

	protected virtual void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
	}

	protected virtual void OnPlayerCurrencyChange(int itemId)
	{
		EventCheck();
	}

	protected virtual void OnCommonItemCountAnyChange(int itemId, int count)
	{
		EventCheck();
	}
}

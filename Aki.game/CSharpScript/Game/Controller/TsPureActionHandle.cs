using System;
using UnrealEngine;

namespace CSharpScript.Game.Controller;

public class TsPureActionHandle
{
	private TsBasePlayerController? PlayerController;

	private string? ActionName;

	private Action<string, bool, FKey>? OnInputActionCallback;

	private Stat? OnPressStat;

	private Stat? OnReleaseStat;

	private FActionBindingDelegate? OnPressActionDelegate;

	private FActionBindingDelegate? OnReleaseActionDelegate;

	public void Initialize(TsBasePlayerController playerController)
	{
		PlayerController = playerController;
		OnPressStat = Stat.Create("TsPureActionHandle.OnPressAction", "", "STATGROUP_KuroBattle");
		OnReleaseStat = Stat.Create("TsPureActionHandle.OnReleaseAction", "", "STATGROUP_KuroBattle");
	}

	public void AddActionBinding(string actionName, Action<string, bool, FKey> onInputAction)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		ActionName = actionName;
		OnInputActionCallback = onInputAction;
		FName value = FNameUtil.GetDynamicFName(actionName).Value;
		if (OnPressActionDelegate == null)
		{
			OnPressActionDelegate = DelegateUtils.ToManualReleaseDelegate<FActionBindingDelegate>((Delegate)new Action<FKey>(OnPressAction));
		}
		UKuroInputDelegateLibrary.RegisterActionBinding(value, (EInputEvent)0, (AActor)(object)PlayerController, ref OnPressActionDelegate);
		if (OnReleaseActionDelegate == null)
		{
			OnReleaseActionDelegate = DelegateUtils.ToManualReleaseDelegate<FActionBindingDelegate>((Delegate)new Action<FKey>(OnReleaseAction));
		}
		UKuroInputDelegateLibrary.RegisterActionBinding(value, (EInputEvent)1, (AActor)(object)PlayerController, ref OnReleaseActionDelegate);
	}

	private void OnPressAction(FKey key)
	{
		if (OnInputActionCallback != null)
		{
			OnInputActionCallback(ActionName, arg2: true, key);
		}
	}

	private void OnReleaseAction(FKey key)
	{
		if (OnInputActionCallback != null)
		{
			OnInputActionCallback(ActionName, arg2: false, key);
		}
	}

	public void Reset()
	{
		PlayerController = null;
		ActionName = null;
		OnInputActionCallback = null;
		if (OnReleaseActionDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FKey>(OnPressAction));
			OnReleaseActionDelegate = null;
		}
		if (OnPressActionDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FKey>(OnReleaseAction));
			OnPressActionDelegate = null;
		}
	}
}

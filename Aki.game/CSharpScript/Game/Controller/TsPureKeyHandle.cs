using System;
using UnrealEngine;

namespace CSharpScript.Game.Controller;

public class TsPureKeyHandle
{
	private TsBasePlayerController? PlayerController;

	private PlayerInputHandle? PlayerInputHandle;

	private FKeyBindingDelegate? OnPressAnyKeyDelegate;

	private FKeyBindingDelegate? OnReleaseAnyKeyDelegate;

	public void Initialize(TsBasePlayerController? playerController, PlayerInputHandle? playerInputHandle)
	{
		PlayerController = playerController;
		PlayerInputHandle = playerInputHandle;
	}

	public void Reset()
	{
		PlayerController = null;
		PlayerInputHandle = null;
	}

	public void BindKey()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		//IL_00fc: Expected Obj, but got Unknown
		if (OnPressAnyKeyDelegate == null)
		{
			OnPressAnyKeyDelegate = new FKeyBindingDelegate();
			OnPressAnyKeyDelegate.Bind((Action<FKey>)OnPressAnyKey);
		}
		if (OnReleaseAnyKeyDelegate == null)
		{
			OnReleaseAnyKeyDelegate = new FKeyBindingDelegate();
			OnReleaseAnyKeyDelegate.Bind((Action<FKey>)OnReleaseAnyKey);
		}
		UKuroInputDelegateLibrary.RegisterKeyBinding(new FInputChord
		{
			Key = new FKey
			{
				KeyName = (FNameUtil.GetDynamicFName("AnyKey") ?? FName.NAME_None)
			}
		}, (EInputEvent)0, (AActor)(object)(PlayerController ?? throw new NullReferenceException()), ref OnPressAnyKeyDelegate);
		UKuroInputDelegateLibrary.RegisterKeyBinding(new FInputChord
		{
			Key = new FKey
			{
				KeyName = (FNameUtil.GetDynamicFName("AnyKey") ?? FName.NAME_None)
			}
		}, (EInputEvent)1, (AActor)(object)(PlayerController ?? throw new NullReferenceException()), ref OnReleaseAnyKeyDelegate);
	}

	protected void OnPressAnyKey(FKey key)
	{
		PlatformModel.Instance.OnPressAnyKey(key);
		LogReportModel.Instance.RecordOperateTime();
		(PlayerInputHandle ?? throw new NullReferenceException()).PressAnyKey(key);
	}

	protected void OnReleaseAnyKey(FKey key)
	{
		(PlayerInputHandle ?? throw new NullReferenceException()).ReleaseAnyKey(key);
	}
}

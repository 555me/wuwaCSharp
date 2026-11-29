using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Controller;

public class TsPureUiKeyHandle
{
	private static readonly FName LEFT_BARACKET_NAME = new FName("LeftBracket");

	private static readonly FName RIGHT_BARACKET_NAME = new FName("RightBracket");

	private TsCharacterController? PlayerController;

	private FKeyBindingDelegate? OnSetUiRootActiveDelegate;

	private FKeyBindingDelegate? OnSetUiRootDeactivateDelegate;

	public void Initialize(TsCharacterController playerController)
	{
		PlayerController = playerController;
	}

	public void Reset()
	{
		PlayerController = null;
		if (OnSetUiRootActiveDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FKey>(OnSetUiRootActive));
			OnSetUiRootActiveDelegate = null;
		}
		if (OnSetUiRootDeactivateDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FKey>(OnSetUiRootDeactivate));
			OnSetUiRootDeactivateDelegate = null;
		}
	}

	public void BindKey()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0071: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		//IL_00bd: Expected Obj, but got Unknown
		if (PlayerController == null)
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)37, "[TsPureUiKeyHandle::BindTouch]PlayerController为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (OnSetUiRootActiveDelegate == null)
		{
			OnSetUiRootActiveDelegate = DelegateUtils.ToManualReleaseDelegate<FKeyBindingDelegate>((Delegate)new Action<FKey>(OnSetUiRootActive));
		}
		UKuroInputDelegateLibrary.RegisterKeyBinding(new FInputChord
		{
			Key = new FKey
			{
				KeyName = LEFT_BARACKET_NAME
			}
		}, (EInputEvent)1, (AActor)(object)PlayerController, ref OnSetUiRootActiveDelegate);
		if (OnSetUiRootDeactivateDelegate == null)
		{
			OnSetUiRootDeactivateDelegate = DelegateUtils.ToManualReleaseDelegate<FKeyBindingDelegate>((Delegate)new Action<FKey>(OnSetUiRootDeactivate));
		}
		UKuroInputDelegateLibrary.RegisterKeyBinding(new FInputChord
		{
			Key = new FKey
			{
				KeyName = RIGHT_BARACKET_NAME
			}
		}, (EInputEvent)1, (AActor)(object)PlayerController, ref OnSetUiRootDeactivateDelegate);
	}

	private void OnSetUiRootActive(FKey key)
	{
		if (SundryModel.Instance.CanOpenGmView)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "按下 】 键显示所有界面", default(ReadOnlySpan<(string, object)>));
			UiLayer.Instance.ForceShowUi();
		}
	}

	private void OnSetUiRootDeactivate(FKey key)
	{
		if (SundryModel.Instance.CanOpenGmView)
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "按下 【 键隐藏所有界面", default(ReadOnlySpan<(string, object)>));
			UiLayer.Instance.ForceHideUi();
		}
	}

	static TsPureUiKeyHandle()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}

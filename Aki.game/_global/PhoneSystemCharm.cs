using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhoneSystemCharm : UiPanelBase
{
	private enum EComponent
	{
		SkinSpine,
		BtnSpineClick
	}

	private enum EAnimState
	{
		Idle,
		Standby,
		Touch
	}

	private int CurCharmId;

	private EAnimState CurState;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(USpineSkeletonAnimationComponent)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickedBtn)) };
	}

	public void Play(int charmId)
	{
		CurCharmId = charmId;
		USpineSkeletonAnimationComponent spine = GetSpine(0);
		if (spine != null && ((UnrealObject)spine).IsValid())
		{
			((FMulticastScriptDelegate)spine.AnimationComplete).Clear();
			spine.AnimationComplete.Add((Action<UTrackEntry>)OnSpineAnimComplete);
			PlayIdle();
		}
	}

	private void PlayIdle()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatCharmConfig = PhoneMsgConfig.Instance.GetChatCharmConfig(CurCharmId);
		if (!chatCharmConfig.HasValue)
		{
			return;
		}
		USpineSkeletonAnimationComponent spine = GetSpine(0);
		if (spine != null && ((UnrealObject)spine).IsValid())
		{
			ChatCharm value = chatCharmConfig.Value;
			string spineAnimIdle = value.SpineAnimIdle;
			if (!(spineAnimIdle == ""))
			{
				CurState = EAnimState.Idle;
				spine.SetAnimation(0, spineAnimIdle, false);
			}
		}
	}

	private void PlayStandby()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatCharmConfig = PhoneMsgConfig.Instance.GetChatCharmConfig(CurCharmId);
		if (!chatCharmConfig.HasValue)
		{
			return;
		}
		USpineSkeletonAnimationComponent spine = GetSpine(0);
		if (spine == null || !((UnrealObject)spine).IsValid())
		{
			return;
		}
		ChatCharm value = chatCharmConfig.Value;
		if (value.SpineAnimStandbyLength <= 0)
		{
			PlayIdle();
			return;
		}
		MathUtils instance = MathUtils.Instance;
		value = chatCharmConfig.Value;
		int num = (int)instance.GetRandomRange(0.0, (double)value.SpineAnimStandbyLength);
		value = chatCharmConfig.Value;
		string text = value.SpineAnimStandby(num);
		if (text == "")
		{
			PlayIdle();
			return;
		}
		CurState = EAnimState.Standby;
		spine.SetAnimation(0, text, false);
	}

	public void TriggerInteract()
	{
		OnClickedBtn();
	}

	private void OnClickedBtn()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatCharmConfig = PhoneMsgConfig.Instance.GetChatCharmConfig(CurCharmId);
		if (!chatCharmConfig.HasValue)
		{
			return;
		}
		USpineSkeletonAnimationComponent spine = GetSpine(0);
		if (spine == null || !((UnrealObject)spine).IsValid())
		{
			return;
		}
		ChatCharm value = chatCharmConfig.Value;
		if (value.SpineAnimTouchLength > 0)
		{
			MathUtils instance = MathUtils.Instance;
			value = chatCharmConfig.Value;
			int num = (int)instance.GetRandomRange(0.0, (double)value.SpineAnimTouchLength);
			value = chatCharmConfig.Value;
			string text = value.SpineAnimTouch(num);
			if (!(text == ""))
			{
				CurState = EAnimState.Touch;
				spine.SetAnimation(0, text, false);
			}
		}
	}

	private void OnSpineAnimComplete(UTrackEntry? entry)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatCharmConfig = PhoneMsgConfig.Instance.GetChatCharmConfig(CurCharmId);
		if (!chatCharmConfig.HasValue)
		{
			return;
		}
		if (CurState == EAnimState.Idle)
		{
			float num = (float)MathUtils.Instance.GetRandomRange(0.0, 1.0);
			ChatCharm value = chatCharmConfig.Value;
			if (num < value.SpineProbability)
			{
				PlayStandby();
			}
			else
			{
				PlayIdle();
			}
		}
		else
		{
			PlayIdle();
		}
	}

	protected override void OnBeforeDestroy()
	{
		USpineSkeletonAnimationComponent? spine = GetSpine(0);
		if (spine != null)
		{
			((FMulticastScriptDelegate)spine.AnimationComplete).Clear();
		}
	}
}

using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class AdviceSelectMotionContent : UiPanelBase
{
	private static class EAdviceSelectMotionContent
	{
		public const int Toggle = 0;

		public const int LockImg = 1;

		public const int Text = 2;
	}

	private AdviceMotionSelectData? Data;

	public AdviceSelectMotionContent(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(ButtonClick)) };
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnClickAdviceMotion, (Action)OnClickMotion);
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanClickLikeToggle);
		}
	}

	private bool CanClickLikeToggle()
	{
		if (Data == null)
		{
			return false;
		}
		int? motionRoleId = MotionConfig.Instance.GetMotionRoleId(Data.GetIndex());
		MotionModel.EMotionState roleMotionState = MotionModel.Instance.GetRoleMotionState(motionRoleId.GetValueOrDefault(), Data.GetIndex());
		if ((roleMotionState == MotionModel.EMotionState.Lock || roleMotionState == MotionModel.EMotionState.CanUnlock) && Data.GetIndex() != -1)
		{
			return false;
		}
		if (AdviceModel.Instance.PreSelectMotionId != Data.GetIndex())
		{
			return true;
		}
		EventSystem.Instance.Emit(EEventName.OnClickAdviceMotion);
		return false;
	}

	private void ButtonClick(EToggleState state)
	{
		if (Data != null)
		{
			AdviceModel.Instance.PreSelectMotionId = Data.GetIndex();
			AdviceModel.Instance.CurrentSelectMotionId = Data.GetIndex();
			EventSystem.Instance.Emit(EEventName.OnClickAdviceMotion);
		}
	}

	private void OnClickMotion()
	{
		RefreshToggleState();
	}

	public void RefreshView(AdviceMotionSelectData data)
	{
		Data = data;
		string text = "";
		if (data.GetIndex() == AdviceConfig.Instance.GetAdviceMotionDefaultConfigId())
		{
			text = AdviceConfig.Instance.GetAdviceSpecialParamsContent(data.GetIndex()) ?? "";
			LguiUtil.Instance.SetLocalText(GetText(2), "NoneMotion");
		}
		else
		{
			text = MotionConfig.Instance.GetMotionTitle(data.GetIndex()) ?? "";
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
		}
		RefreshLockImg();
		RefreshToggleState();
	}

	private void RefreshToggleState()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			EToggleState toggleState = GetExtendToggle(0).ToggleState;
			EToggleState val = (EToggleState)((AdviceModel.Instance.PreSelectMotionId == Data.GetIndex()) ? 1 : 0);
			if (toggleState != val)
			{
				GetExtendToggle(0).SetToggleStateForce(val, false, false, false);
			}
		}
	}

	private void RefreshLockImg()
	{
		if (Data == null)
		{
			return;
		}
		if (Data.GetIndex() == AdviceConfig.Instance.GetAdviceMotionDefaultConfigId())
		{
			UUISprite? sprite = GetSprite(1);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		int? motionRoleId = MotionConfig.Instance.GetMotionRoleId(Data.GetIndex());
		MotionModel.EMotionState roleMotionState = MotionModel.Instance.GetRoleMotionState(motionRoleId.GetValueOrDefault(), Data.GetIndex());
		bool uIActive = roleMotionState == MotionModel.EMotionState.Lock || roleMotionState == MotionModel.EMotionState.CanUnlock;
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(uIActive);
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnClickAdviceMotion, (Action)OnClickMotion);
	}
}

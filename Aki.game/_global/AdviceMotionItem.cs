using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Manufacture.Compose;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceMotionItem : UiPanelBase
{
	private static class EChildType
	{
		public const int Toggle = 0;

		public const int NameText = 1;

		public const int MiddleTexture = 2;

		public const int GrayTexture = 3;

		public const int SelectItem = 4;

		public const int LockItem = 5;
	}

	private int CurrentId;

	public AdviceMotionItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		}
		EventSystem.Instance.Add(EEventName.OnClickAdviceMotion, (Action)OnClickMotion);
	}

	private void OnClickToggle(EToggleState state)
	{
		AdviceModel.Instance.PreSelectMotionId = CurrentId;
		EventSystem.Instance.Emit(EEventName.OnClickAdviceMotion);
	}

	private void OnClickMotion()
	{
		RefreshToggleState();
	}

	private bool CanExecuteChange()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CurrentId == AdviceModel.Instance.PreSelectMotionId;
		if (CurrentId == AdviceConfig.Instance.GetAdviceMotionDefaultConfigId())
		{
			return !flag;
		}
		int? motionRoleId = MotionConfig.Instance.GetMotionRoleId(CurrentId);
		MotionModel.EMotionState roleMotionState = MotionModel.Instance.GetRoleMotionState(motionRoleId.GetValueOrDefault(), CurrentId);
		bool flag2 = roleMotionState == MotionModel.EMotionState.Lock || roleMotionState == MotionModel.EMotionState.CanUnlock;
		if (flag2)
		{
			Nullable motionConfig = MotionConfig.Instance.GetMotionConfig(CurrentId);
			if (motionConfig.HasValue)
			{
				ComposeConfig instance = ComposeConfig.Instance;
				Motion value = motionConfig.Value;
				Nullable conditionInfo = instance.GetConditionInfo(value.CondGroupId);
				if (conditionInfo.HasValue)
				{
					ComposeConfig instance2 = ComposeConfig.Instance;
					ConditionGroup value2 = conditionInfo.Value;
					string localText = instance2.GetLocalText(value2.HintText);
					GenericPromptController.Instance.ShowPromptByCode("UnlockCondition", localText);
				}
			}
		}
		if (!flag)
		{
			return !flag2;
		}
		return false;
	}

	public void Update(int id)
	{
		CurrentId = id;
		RefreshView();
	}

	private void RefreshView()
	{
		RefreshSelectState();
		RefreshTexture();
		RefreshName();
		RefreshToggleState();
		RefreshLockState();
	}

	private void RefreshName()
	{
		string text = "";
		text = ((CurrentId != AdviceConfig.Instance.GetAdviceMotionDefaultConfigId()) ? (MotionConfig.Instance.GetMotionContent(CurrentId) ?? "") : (AdviceConfig.Instance.GetAdviceSpecialParamsContent(CurrentId) ?? ""));
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private void RefreshTexture()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		if (CurrentId == AdviceConfig.Instance.GetAdviceMotionDefaultConfigId())
		{
			Nullable adviceSpecialParams = AdviceConfig.Instance.GetAdviceSpecialParams(CurrentId);
			object obj;
			if (!adviceSpecialParams.HasValue)
			{
				obj = null;
			}
			else
			{
				AdviceParams valueOrDefault = adviceSpecialParams.GetValueOrDefault();
				obj = valueOrDefault.MotionImg;
			}
			if (obj == null)
			{
				obj = "";
			}
			text = (string)obj;
		}
		else
		{
			Nullable motionConfig = MotionConfig.Instance.GetMotionConfig(CurrentId);
			object obj2;
			if (!motionConfig.HasValue)
			{
				obj2 = null;
			}
			else
			{
				Motion valueOrDefault2 = motionConfig.GetValueOrDefault();
				obj2 = valueOrDefault2.MotionImg;
			}
			if (obj2 == null)
			{
				obj2 = "";
			}
			text = (string)obj2;
		}
		SetTextureByPath(text, GetTexture(2));
	}

	private void RefreshSelectState()
	{
		bool uIActive = CurrentId == AdviceModel.Instance.CurrentSelectMotionId;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshToggleState()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)((CurrentId == AdviceModel.Instance.PreSelectMotionId) ? 1 : 0);
		if (GetExtendToggle(0).ToggleState != val)
		{
			GetExtendToggle(0).SetToggleStateForce(val, false, false, false);
		}
	}

	private void RefreshLockState()
	{
		if (CurrentId == AdviceConfig.Instance.GetAdviceMotionDefaultConfigId())
		{
			UUISprite? sprite = GetSprite(3);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		int? motionRoleId = MotionConfig.Instance.GetMotionRoleId(CurrentId);
		MotionModel.EMotionState roleMotionState = MotionModel.Instance.GetRoleMotionState(motionRoleId.GetValueOrDefault(), CurrentId);
		bool uIActive = roleMotionState == MotionModel.EMotionState.Lock || roleMotionState == MotionModel.EMotionState.CanUnlock;
		UUISprite? sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive);
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnClickAdviceMotion, (Action)OnClickMotion);
	}
}

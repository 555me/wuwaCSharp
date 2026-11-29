using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.DeadRevive;
using CSharpScript.Game.Module.FlagChallenge;
using CSharpScript.Game.Module.TrainingDegree;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

public class FlagChallengeReviveView : UiTickViewBase
{
	private enum EComponentType
	{
		Revive,
		Fail,
		ReviveBtn,
		GiveUpBtn,
		WaitTime,
		ReviveTitle,
		ReviveContent,
		RoleTrainingLayout,
		ReviveAtLocationBtn,
		AutoReviveCountDownText,
		ItemTexture,
		ItemText,
		GiveUpBtnText
	}

	private const float TIME_SECOND = 1000f;

	private const float AUTO_REVIVE_TIME = 60f;

	private float TimeCount;

	private bool IsAutoRevived;

	private float AutoReviveCountDownTime;

	private UUIText? AutoReviveCountDown;

	private TrainingView? TrainingView;

	public FlagChallengeReviveView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickRevive));
		num++;
		span2[num] = (3, new Action(OnClickGiveUp));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		IsAutoRevived = false;
		AutoReviveCountDown = GetText(9);
		AutoReviveCountDownTime = 60f;
		((UUIItem)AutoReviveCountDown).SetUIActive(true);
		LguiUtil.Instance.SetLocalText(AutoReviveCountDown, "ReviveItemTips", new _003C_003Ez__ReadOnlySingleElementList<object>(AutoReviveCountDownTime));
		UUIText? text = GetText(5);
		ref Nullable reviveConfig = ref DeadReviveModel.Instance.ReviveConfig;
		object obj;
		Revive valueOrDefault;
		if (!reviveConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = reviveConfig.GetValueOrDefault();
			obj = valueOrDefault.ReviveTitle;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		text.ShowTextNew((string)obj);
		UUIText? text2 = GetText(6);
		ref Nullable reviveConfig2 = ref DeadReviveModel.Instance.ReviveConfig;
		object obj2;
		if (!reviveConfig2.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = reviveConfig2.GetValueOrDefault();
			obj2 = valueOrDefault.ReviveContent;
		}
		if (obj2 == null)
		{
			obj2 = "Morale_title_29";
		}
		string text3 = (string)obj2;
		text2.ShowTextNew(text3);
		TrainingView = new TrainingView();
		TrainingView.Show((UUILayoutBase)(object)GetHorizontalLayout(7), FlagChallengeBattleModel.Instance.GetTrainingDataList());
		LguiUtil.Instance.SetLocalTextNew(GetText(12), "Morale_32_Fail_LowLevelButt");
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(true);
	}

	protected override void OnTick(float delta)
	{
		if (!IsAutoRevived)
		{
			TimeCount += delta;
			if (TimeCount >= 1000f)
			{
				TimeCount = 0f;
				AutoReviveOnTick();
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		TrainingView?.Clear();
		TrainingView = null;
		AutoReviveCountDown = null;
		TimeCount = 0f;
		AutoReviveCountDownTime = 0f;
		IsAutoRevived = false;
		DeadReviveModel.Instance.ClearExternalHandles();
	}

	private void AutoReviveOnTick()
	{
		if (!IsAutoRevived)
		{
			if (AutoReviveCountDownTime <= 0f)
			{
				IsAutoRevived = true;
				OnClickRevive();
			}
			else
			{
				AutoReviveCountDownTime--;
				LguiUtil.Instance.SetLocalText(AutoReviveCountDown, "ReviveItemTips", new _003C_003Ez__ReadOnlySingleElementList<object>(AutoReviveCountDownTime));
			}
		}
	}

	private void OnClickRevive()
	{
		DeadReviveController.Instance.ReviveRequest(useItem: false, null, 0);
		CloseMe();
	}

	private void OnClickGiveUp()
	{
		int activityId = FlagChallengeBattleModel.Instance.ActivityId;
		int levelId = FlagChallengeBattleModel.Instance.LevelId;
		int levelRecommendStrongholdId = FlagChallengeModel.Instance.GetLevelRecommendStrongholdId(activityId, levelId);
		DeadReviveController.Instance.ReviveRequest(useItem: false, null, levelRecommendStrongholdId);
		CloseMe();
	}
}

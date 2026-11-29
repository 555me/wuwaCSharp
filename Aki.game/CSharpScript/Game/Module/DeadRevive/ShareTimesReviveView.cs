using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.DeadRevive;

public class ShareTimesReviveView : UiViewBase
{
	private class EShareTimesReviveViewComponent
	{
		public const int ReviveBtn = 0;

		public const int QuitButton = 1;

		public const int ReviveTitle = 2;

		public const int ReviveContent = 3;

		public const int ReviveWaitTime = 4;
	}

	private float ReviveWaitSeconds;

	private int ReviveTimes;

	public ShareTimesReviveView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickRevive));
		num++;
		span2[num] = (1, new Action(OnClickQuitBtn));
		BtnBindInfo = list2;
	}

	private void OnClickRevive()
	{
		if (CanRevive())
		{
			DeadReviveController.Instance.TryReviveCurrentRoleByShare();
		}
	}

	private void OnClickQuitBtn()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.AbyssExit);
		Action value = () =>
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int id = InstanceDungeonEntranceModel.Instance.SelectInstanceId;
			if (GameModeController.Instance.IsInInstance())
			{
				id = CreatureModel.Instance.GetInstanceId();
			}
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(id);
			if (config.HasValue)
			{
				InstanceDungeon valueOrDefault = config.GetValueOrDefault();
				if (valueOrDefault.InstSubType == 33)
				{
					DangoAbyssController.Instance.RequestQuitChallenge();
					return;
				}
			}
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
		};
		confirmBoxDataNew.FunctionMap[2] = value;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected override void OnStart()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(2);
		LguiUtil instance = LguiUtil.Instance;
		ref Nullable reviveConfig = ref DeadReviveModel.Instance.ReviveConfig;
		object obj;
		if (!reviveConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			Revive valueOrDefault = reviveConfig.GetValueOrDefault();
			obj = valueOrDefault.ReviveTitle;
		}
		if (obj == null)
		{
			obj = "";
		}
		instance.SetLocalTextNew(text, (string?)obj);
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		if (getCurrentTeamItem != null)
		{
			ReviveCooldownData value = null;
			DeadReviveModel.Instance.ReviveCooldownCreatureMap.TryGetValue(getCurrentTeamItem.GetCreatureDataId(), out value);
			ReviveWaitSeconds = (float)(0.0010000000474974513 * (value?.RemainMilliseconds ?? 0.0));
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnShareReviveTimesChange, (Action)RefreshReviveView);
		EventSystem.Instance.Add<long, float>(EEventName.OnRoleReviveCooldownChange, OnRoleReviveCooldownChange);
	}

	protected override void OnBeforeShow()
	{
		RefreshReviveView();
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnShareReviveTimesChange, (Action)RefreshReviveView);
		EventSystem.Instance.Remove(EEventName.OnRoleReviveCooldownChange, (Delegate)new Action<long, float>(OnRoleReviveCooldownChange));
	}

	private void RefreshReviveView()
	{
		int currentShareReviveTimes = DeadReviveModel.Instance.CurrentShareReviveTimes;
		int maxShareReviveTimes = DeadReviveModel.Instance.MaxShareReviveTimes;
		ReviveTimes = currentShareReviveTimes;
		UUIText text = GetText(3);
		if (currentShareReviveTimes > 0)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "TuanZiAbyss_RE_NumRemainder", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { currentShareReviveTimes, maxShareReviveTimes }));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, "TuanZiAbyss_RE_NoNum");
		}
		UUIText text2 = GetText(4);
		bool flag = ReviveWaitSeconds > 0f;
		((UUIItem)text2).SetUIActive(flag);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(text2, "TuanZiAbyss_RE_ReTime", new _003C_003Ez__ReadOnlySingleElementList<object>(ReviveWaitSeconds.ToString("F1")));
		}
		((ULGUIBehaviour)GetButton(0)).GetRootComponent().SetUIActive(CanRevive());
	}

	private void OnRoleReviveCooldownChange(long creatureDataId, float remainSeconds)
	{
		if (creatureDataId == SceneTeamModel.Instance.GetCurrentTeamItem?.GetCreatureDataId())
		{
			ReviveWaitSeconds = remainSeconds;
			RefreshReviveView();
		}
	}

	private bool CanRevive()
	{
		if (ReviveTimes > 0)
		{
			return ReviveWaitSeconds <= 0f;
		}
		return false;
	}
}

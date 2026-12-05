using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.TrainingDegree;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.DeadRevive;

public class ReviveView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EReviveViewComponent
	{
		public const int Revive = 0;

		public const int Fail = 1;

		public const int ReviveBtn = 2;

		public const int GiveUpBtn = 3;

		public const int WaitTime = 4;

		public const int ReviveTitle = 5;

		public const int ReviveContent = 6;

		public const int RoleTrainingLayout = 7;

		public const int ReviveAtLocationBtn = 8;

		public const int AutoReviveCountDownText = 9;

		public const int ItemTexture = 10;

		public const int ItemText = 11;

		public const int GiveUpBtnText = 12;
	}

	private const int TIME_SECOND = 1000;

	private const int AUTO_REVIVE_TIME = 60;

	private float TimeCount;

	private int CountNumber;

	private int ReviveNumber = -1;

	private int AutoReviveCountDownTime;

	private bool IsAutoRevived;

	private UUIText? CountDown;

	private UUIText? AutoReviveCountDown;

	private UUIInteractionGroup? ReviveBtnInteraction;

	private string? ItemName;

	private string? ItemCd;

	private bool CanRevive;

	private TrainingView? TrainingView;

	private bool IsInInstance;

	private bool IsMorale;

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
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickRevive));
		num++;
		span2[num] = (3, new Action(OnClickGiveUp));
		num++;
		span2[num] = (8, new Action(OnClickReviveAtLocation));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		CountDown = GetText(4);
		AutoReviveCountDown = GetText(9);
		IsMorale = MoraleBattleModel.Instance.IsMoraleActive();
		UUIItem? item = GetItem(0);
		UUIItem? item2 = GetItem(1);
		UUIButtonComponent button = GetButton(3);
		UUIButtonComponent button2 = GetButton(2);
		UActorComponent componentByClass = ((UActorComponent)button2).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()));
		ReviveBtnInteraction = (UUIInteractionGroup?)(object)((componentByClass is UUIInteractionGroup) ? componentByClass : null);
		IsInInstance = GameModeController.Instance.IsInInstance();
		if (!IsInInstance)
		{
			((ULGUIBehaviour)button2).GetRootComponent().SetAnchorOffset(((ULGUIBehaviour)button).GetRootComponent().GetAnchorOffset());
			((ULGUIBehaviour)button).GetRootComponent().SetUIActive(false);
			InitItemInfo();
		}
		else if (GameModeModel.Instance.IsMulti)
		{
			((ULGUIBehaviour)GetButton(2)).GetRootComponent().SetUIActive(false);
			LguiUtil.Instance.SetLocalText(GetText(12), "ExitInstance");
			LguiUtil.Instance.SetLocalText(GetText(6), "MatchInstanceDead");
		}
		Nullable reviveConfig = DeadReviveModel.Instance.ReviveConfig;
		Revive val;
		if (reviveConfig.HasValue)
		{
			val = reviveConfig.Value;
			ReviveNumber = val.ReviveTimes;
		}
		item2.SetUIActive(true);
		item.SetUIActive(false);
		CountNumber = (int)DeadReviveModel.Instance.ReviveLimitTime;
		CanRevive = false;
		bool uIActive = true;
		if (CountNumber > 0)
		{
			CountDown.SetText(CountNumber + "s", true);
			ReviveBtnInteraction.SetInteractable(false);
		}
		else if (CountNumber <= 0)
		{
			uIActive = false;
			CanRevive = true;
			AutoReviveCountDownTime = 60;
			if (!GameModeController.Instance.IsInInstance())
			{
				((UUIItem)AutoReviveCountDown).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalText(AutoReviveCountDown, "ReviveItemTips", new _003C_003Ez__ReadOnlySingleElementList<object>(AutoReviveCountDownTime));
		}
		else
		{
			LguiUtil.Instance.SetLocalText(CountDown, "ReachReviveCount");
			ReviveBtnInteraction.SetInteractable(false);
		}
		((UUIItem)CountDown).SetUIActive(uIActive);
		UUIText? text = GetText(5);
		ref Nullable reviveConfig2 = ref DeadReviveModel.Instance.ReviveConfig;
		object obj;
		if (!reviveConfig2.HasValue)
		{
			obj = null;
		}
		else
		{
			val = reviveConfig2.GetValueOrDefault();
			obj = val.ReviveTitle;
		}
		if (obj == null)
		{
			obj = "";
		}
		text.ShowTextNew((string)obj);
		UUIText text2 = GetText(6);
		if (!GameModeController.Instance.IsInInstance() && !GameModeModel.Instance.IsMulti)
		{
			text2.ShowTextNew(GetReviveContent());
		}
		TrainingView = new TrainingView();
		TrainingView.Show((UUILayoutBase)(object)GetHorizontalLayout(7), GetTrainingDataList());
	}

	private List<TrainingData>? GetTrainingDataList()
	{
		if (IsMorale)
		{
			return MoraleModel.Instance.GetMoraleBuffDataList();
		}
		return null;
	}

	private string GetReviveContent()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (IsMorale)
		{
			return "Morale_title_29";
		}
		ref Nullable reviveConfig = ref DeadReviveModel.Instance.ReviveConfig;
		object obj;
		if (!reviveConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			Revive valueOrDefault = reviveConfig.GetValueOrDefault();
			obj = valueOrDefault.ReviveContent;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	private void InitItemInfo()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		int num = -1;
		Nullable reviveConfig = DeadReviveModel.Instance.ReviveConfig;
		if (reviveConfig.HasValue)
		{
			Revive value = reviveConfig.Value;
			num = value.UseItemId;
		}
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(num);
		if (itemCountByConfigId <= 0)
		{
			return;
		}
		UUIButtonComponent button = GetButton(8);
		((ULGUIBehaviour)button).GetRootComponent().SetUIActive(true);
		UUITexture texture = GetTexture(10);
		UUIText text = GetText(11);
		BuffItemModel instance = BuffItemModel.Instance;
		SetItemIcon(texture, num);
		ItemName = ItemConfig.Instance.GetItemName(num);
		int buffItemTotalCdTime = BuffItemConfig.Instance.GetBuffItemTotalCdTime(num);
		if ((double)buffItemTotalCdTime < TimeUtil.Instance.Minute)
		{
			ItemCd = buffItemTotalCdTime + TextConfig.Instance.GetTextById("Second");
		}
		else
		{
			ItemCd = Math.Floor((double)buffItemTotalCdTime / TimeUtil.Instance.Minute) + TextConfig.Instance.GetTextById("MinuteText");
			double num2 = (double)buffItemTotalCdTime % TimeUtil.Instance.Minute;
			if (num2 > 0.0)
			{
				ItemCd = ItemCd + num2 + TextConfig.Instance.GetTextById("Second");
			}
		}
		if (instance.GetBuffItemRemainCdTime(num) > 0.0)
		{
			LguiUtil.Instance.SetLocalText(text, "ReviveItemCd");
			UActorComponent componentByClass = ((UActorComponent)button).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()));
			((UUIInteractionGroup)((componentByClass is UUIInteractionGroup) ? componentByClass : null)).SetInteractable(false);
		}
		else
		{
			text.SetText(itemCountByConfigId.ToString(), true);
		}
	}

	private void OnClickRevive()
	{
		if (ReviveNumber == 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("CannotRevive");
		}
		else if (CanRevive)
		{
			DeadReviveController.Instance.ReviveRequest(useItem: false, ReviveFinish);
		}
		else
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)4, "Time Or Times Limit!!!", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void ReviveFinish(bool result)
	{
		if (result && IsMorale)
		{
			MoraleBattleController.Instance.SetReviveFromMoraleBattle(isReviveFromMoraleBattle: true);
		}
	}

	private void OnClickGiveUp()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		CloseMe();
		if (DeadReviveModel.Instance.HandleOnClickGiveUpExternal != null)
		{
			DeadReviveModel.Instance.HandleOnClickGiveUpExternal();
		}
		else
		{
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
		}
	}

	private void OnClickReviveAtLocation()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.UsingItemRevive);
		confirmBoxDataNew.SetTextArgs(ItemName, ItemCd);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			if (CanRevive)
			{
				DeadReviveController.Instance.ReviveRequest(useItem: true);
			}
			else
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)4, "Time Or Times Limit!!!", default(ReadOnlySpan<(string, object)>));
			}
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected override void OnTick(float delta)
	{
		if ((!CanRevive && CountNumber >= 0) || !IsAutoRevived)
		{
			TimeCount += delta;
			if (TimeCount >= 1000f)
			{
				TimeCount = 0f;
				AutoReviveOnTick();
				CanReviveOnTick();
			}
		}
	}

	private void AutoReviveOnTick()
	{
		if (!IsInInstance && !IsAutoRevived)
		{
			if (AutoReviveCountDownTime <= 0)
			{
				IsAutoRevived = true;
				ConfirmBoxController.Instance.CloseConfirmBoxView();
				OnClickRevive();
			}
			else
			{
				AutoReviveCountDownTime--;
				LguiUtil.Instance.SetLocalText(AutoReviveCountDown, "ReviveItemTips", new _003C_003Ez__ReadOnlySingleElementList<object>(AutoReviveCountDownTime));
			}
		}
	}

	private void CanReviveOnTick()
	{
		if (CountNumber <= 0)
		{
			CanRevive = true;
			((UUIItem)CountDown).SetUIActive(false);
			ReviveBtnInteraction.SetInteractable(true);
		}
		else
		{
			CountNumber--;
			CountDown.SetText(CountNumber + "s", true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (TrainingView != null)
		{
			TrainingView.Clear();
		}
		TrainingView = null;
		CountDown = null;
		AutoReviveCountDown = null;
		ReviveBtnInteraction = null;
		ItemName = null;
		ItemCd = null;
		ReviveNumber = -1;
		TimeCount = 0f;
		CountNumber = 0;
		AutoReviveCountDownTime = 0;
		CanRevive = false;
		IsInInstance = false;
		IsAutoRevived = false;
		DeadReviveModel.Instance.ClearExternalHandles();
	}
}

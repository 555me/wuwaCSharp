using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.TrainingDegree;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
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

		public const int BloodLockModeItem = 13;

		public const int HardBattleActionBtn = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ReviveView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ReviveView CS_0024_003C_003E8__locals12 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0123;
					}
					CS_0024_003C_003E8__locals12.HardBattleActionBtnItem = new ButtonItem();
					val2 = CS_0024_003C_003E8__locals12.HardBattleActionBtnItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals12.GetItem(14)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				CS_0024_003C_003E8__locals12.HardBattleActionBtnItem.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals12.OnClickHardBattleAction();
				});
				CS_0024_003C_003E8__locals12.BloodLockToggleItem = new ReviveBloodLockToggleItem();
				val2 = CS_0024_003C_003E8__locals12.BloodLockToggleItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals12.GetItem(13)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val, ref this);
					return;
				}
				goto IL_0123;
				IL_0123:
				val.GetResult();
				CS_0024_003C_003E8__locals12.BloodLockToggleItem.SetToggleStateChangeCallback(CS_0024_003C_003E8__locals12.OnBloodLockToggleStateChange);
				CS_0024_003C_003E8__locals12.SyncHardBattleModeState();
				CS_0024_003C_003E8__locals12.BloodLockToggleItem.SetUiActive(GameModeController.Instance.IsInInstance() && IsHardBattleModeActive());
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int TIME_SECOND = 1000;

	private const int AUTO_REVIVE_TIME = 60;

	private const long QUEST_HP_LOCK_BUFF_ID = 600300114L;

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

	private ReviveBloodLockToggleItem? BloodLockToggleItem;

	private ButtonItem? HardBattleActionBtnItem;

	protected override void OnRegisterComponent()
	{
		int num = 15;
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
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__22))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static bool IsHardBattleModeActive()
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		QuestNewModel instance = QuestNewModel.Instance;
		if (!GameModeController.Instance.IsInInstance())
		{
			int num = instance.GetCurTrackedQuest()?.Id ?? 0;
			int num2;
			if (num != 0)
			{
				IQuest? questConfig = instance.GetQuestConfig(num);
				if (questConfig == null)
				{
					num2 = 0;
				}
				else
				{
					IHardBattleModeSetting hardBattleModeSetting = questConfig.HardBattleModeSetting;
					num2 = ((((hardBattleModeSetting != null) ? hardBattleModeSetting.CanOpenHardBattleMode : ((bool?)null)) == true) ? 1 : 0);
				}
			}
			else
			{
				num2 = 0;
			}
			EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			int num3;
			if (getCurrentEntity == null)
			{
				num3 = 0;
			}
			else
			{
				WorldEntity? entity = getCurrentEntity.Entity;
				num3 = ((((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<BaseBuffComponent>()?.HasBuff(600300114L)) == true) ? 1 : 0);
			}
			bool flag = (byte)num3 != 0;
			return (byte)((uint)num2 & (flag ? 1u : 0u)) != 0;
		}
		if (instance.IsHardBattleModeEnabled)
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(CreatureModel.Instance.GetInstanceId());
			if (!config.HasValue)
			{
				return false;
			}
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.BloodUnlock;
		}
		return false;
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
		InitHardBattleActionBtn();
	}

	private void InitHardBattleActionBtn()
	{
		if (IsHardBattleModeActive())
		{
			((ULGUIBehaviour)GetButton(8)).GetRootComponent().SetUIActive(false);
			HardBattleActionBtnItem?.Show();
			HardBattleActionBtnItem?.SetLocalTextNew(IsInInstance ? "BloodUnlock_Button_Exit" : "BloodUnlock_Button_Close");
			if (!IsInInstance)
			{
				HardBattleActionBtnItem?.SetEnableClick(CanRevive);
			}
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.HardBattleSwitchChange, (Action)SyncHardBattleModeState);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.HardBattleSwitchChange, (Action)SyncHardBattleModeState);
	}

	private void SyncHardBattleModeState()
	{
		bool isHardBattleModeEnabled = QuestNewModel.Instance.IsHardBattleModeEnabled;
		BloodLockToggleItem?.SetToggleState((EToggleState)(!isHardBattleModeEnabled));
	}

	private void OnClickHardBattleAction()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (IsInInstance)
		{
			OnClickGiveUp();
		}
		else if (ReviveNumber == 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("CannotRevive");
		}
		else if (CanRevive)
		{
			QuestNewModel.Instance.RequestHardBattleSwitch(isOpen: false, GetHardBattleChangeReason());
			Log.Instance.Info((ELogModule)106, (ELogAuthor)120, "死亡界面关闭历战模式并复苏", default(ReadOnlySpan<(string, object)>));
			OnClickRevive();
		}
	}

	private HardBattleChangeReason GetHardBattleChangeReason()
	{
		if (IsInInstance)
		{
			return (HardBattleChangeReason)1;
		}
		return (HardBattleChangeReason)2;
	}

	private void OnBloodLockToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)state == 0;
		QuestNewModel.Instance.RequestHardBattleSwitch(flag, GetHardBattleChangeReason());
		Log.Instance.Info((ELogModule)106, (ELogAuthor)120, "死亡界面请求切换历战模式", new ReadOnlySpan<(string, object)>(("enabled", (object)flag)));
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
			HardBattleActionBtnItem?.SetEnableClick(state: true);
		}
		else
		{
			CountNumber--;
			CountDown.SetText(CountNumber + "s", true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		BloodLockToggleItem = null;
		HardBattleActionBtnItem = null;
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

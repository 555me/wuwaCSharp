using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.BattleViewDynamicUI;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views.InGame;

public class MechaSyncFight : BattleViewDynamicUiBase
{
	private enum EChildType
	{
		PnlLinkBar,
		PnlDebuffTips,
		PnlSyncFor,
		BtnQuit,
		BtnDetails
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitImpl_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncFight _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncFight mechaSyncFight = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					mechaSyncFight.LinkBarItem = new MechaSyncLinkBar();
					val2 = mechaSyncFight.LinkBarItem.CreateByActorAsync(((UActorComponent)mechaSyncFight.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitImpl_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_0095;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0122;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0122:
					val.GetResult();
					mechaSyncFight.DebuffTipsItem.SetData(mechaSyncFight.Data);
					mechaSyncFight.SyncForItem = new MechaSyncFor();
					val2 = mechaSyncFight.SyncForItem.CreateByActorAsync(((UActorComponent)mechaSyncFight.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitImpl_003Ed__18>(ref val, ref this);
						return;
					}
					break;
					IL_0095:
					val.GetResult();
					mechaSyncFight.LinkBarItem.SetData(mechaSyncFight.Data);
					mechaSyncFight.DebuffTipsItem = new MechaSyncDebuffTips();
					val2 = mechaSyncFight.DebuffTipsItem.CreateByActorAsync(((UActorComponent)mechaSyncFight.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitImpl_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_0122;
				}
				val.GetResult();
				mechaSyncFight.SyncForItem.SetData(mechaSyncFight.Data);
				mechaSyncFight.InitLevelInfo();
				mechaSyncFight.InitEvent();
				mechaSyncFight.InitData();
				mechaSyncFight.CheckRelinkReadyForGuide(BattleLinkModel.Instance.GetNewLinkStatus());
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

	private MechaSyncDebuffTips? DebuffTipsItem;

	private MechaSyncFor? SyncForItem;

	private MechaSyncLinkBar? LinkBarItem;

	protected MechaSyncInGameData Data = new MechaSyncInGameData();

	private int CurrentSyncLevel;

	private int RoleBattleScoreId;

	private int MechaBattleScoreId;

	private bool HasInit;

	private bool IsRelinkReady;

	private BattleUiChildViewData? ChildViewData;

	private bool IsSystemEntranceHidden;

	private bool IsHomeButtonHidden;

	[StaticVariableRuleIgnore]
	private static readonly EBattleUiChild[] HideSystemEntranceChildren = new EBattleUiChild[2]
	{
		EBattleUiChild.TopButton,
		EBattleUiChild.Chat
	};

	protected override bool NeedTick => true;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickDetails));
		num++;
		span2[num] = (3, new Action(OnClickQuit));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Add(EEventName.OnBattleLinkStatusChanged, (Delegate)new Action<ELinkStatus>(OnBattleLinkStatusChanged));
		EventSystem.Instance.Add<ENewLinkStatus>(EEventName.OnNewLinkStatusChanged, OnNewLinkStatusChanged);
		SetSystemEntranceHidden(isHide: true);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		RefreshHomeButtonHidden();
		GetItem(0).SetUIActive(false);
		GetItem(1).SetUIActive(false);
		GetItem(2).SetUIActive(false);
		ENewLinkStatus newLinkStatus = BattleLinkModel.Instance.GetNewLinkStatus();
		if (newLinkStatus != ENewLinkStatus.None && newLinkStatus != ENewLinkStatus.Lock)
		{
			UniTaskExtensions.Forget(InitImpl());
			HasInit = true;
		}
	}

	[AsyncStateMachine(typeof(_003CInitImpl_003Ed__18))]
	protected UniTask InitImpl()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitImpl_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitImpl_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBattleLinkStatusChanged(ELinkStatus state)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (!HasInit)
		{
			UniTaskExtensions.Forget(InitImpl());
			HasInit = true;
		}
	}

	protected void OnNewLinkStatusChanged(ENewLinkStatus state)
	{
		if (state == ENewLinkStatus.Burst)
		{
			LinkBarItem?.StartBurstCountDown();
		}
		else
		{
			LinkBarItem?.StopBurstCountDown();
		}
		CheckRelinkReadyForGuide(state);
	}

	private void CheckRelinkReadyForGuide(ENewLinkStatus state)
	{
		bool flag = state == ENewLinkStatus.Ready;
		if (IsRelinkReady != flag)
		{
			IsRelinkReady = flag;
			if (flag)
			{
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "MechaSyncRelinkReady");
			}
		}
	}

	protected void InitLevelInfo()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig();
		Data.LevelConfig = levelConfig;
		Data.LinkData = BattleLinkModel.Instance.GetLinkConfig();
		ref Nullable linkData = ref Data.LinkData;
		int roleBattleScoreId;
		LinkData valueOrDefault;
		if (!linkData.HasValue)
		{
			roleBattleScoreId = 0;
		}
		else
		{
			valueOrDefault = linkData.GetValueOrDefault();
			roleBattleScoreId = valueOrDefault.BattleScoreIds(0);
		}
		RoleBattleScoreId = roleBattleScoreId;
		ref Nullable linkData2 = ref Data.LinkData;
		int mechaBattleScoreId;
		if (!linkData2.HasValue)
		{
			mechaBattleScoreId = 0;
		}
		else
		{
			valueOrDefault = linkData2.GetValueOrDefault();
			mechaBattleScoreId = valueOrDefault.BattleScoreIds(1);
		}
		MechaBattleScoreId = mechaBattleScoreId;
	}

	protected Nullable GetLevelConfig()
	{
		int instanceId = CreatureModel.Instance.GetInstanceId();
		return MechaSyncConfig.Instance.GetMechaSyncLevelsByInstId(instanceId);
	}

	protected void InitEvent()
	{
		EventSystem.Instance.Add(EEventName.BattleScoreChanged, (Delegate)new Action<int, int>(OnBattleScoreChanged));
		ChildViewData = BattleUiModel.Instance.ChildViewData;
		if (ChildViewData != null)
		{
			ChildViewData.AddCallback(EBattleUiChild.BattleHud, OnBattleHudVisibleChanged);
			RefreshRootVisible();
		}
	}

	private void OnBattleHudVisibleChanged()
	{
		RefreshRootVisible();
	}

	private void RefreshRootVisible()
	{
		bool uIActive = ChildViewData?.GetChildVisible(EBattleUiChild.BattleHud) ?? true;
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetUIActive(uIActive);
		}
	}

	protected void InitData()
	{
		CurrentSyncLevel = GetSyncLevel();
		float scorePercent = GetScorePercent(RoleBattleScoreId);
		float scorePercent2 = GetScorePercent(MechaBattleScoreId);
		LinkBarItem?.SetSyncLevel(CurrentSyncLevel);
		SyncForItem?.SetSyncLevel(CurrentSyncLevel);
		DebuffTipsItem?.SetSyncLevel(CurrentSyncLevel);
		LinkBarItem?.UpdateMechaScorePercent(scorePercent2, isStart: true);
		LinkBarItem?.UpdateRoleScorePercent(scorePercent, isStart: true);
	}

	protected void OnBattleScoreChanged(int scoreId, int score)
	{
		if (MechaBattleScoreId == scoreId || RoleBattleScoreId == scoreId)
		{
			int syncLevel = GetSyncLevel();
			bool flag = false;
			if (CurrentSyncLevel != syncLevel)
			{
				CurrentSyncLevel = syncLevel;
				LinkBarItem?.SetSyncLevel(CurrentSyncLevel);
				SyncForItem?.SetSyncLevel(CurrentSyncLevel);
				DebuffTipsItem?.SetSyncLevel(CurrentSyncLevel);
				flag = true;
			}
			if ((MechaBattleScoreId == scoreId) | flag)
			{
				float scorePercent = GetScorePercent(MechaBattleScoreId);
				LinkBarItem?.UpdateMechaScorePercent(scorePercent);
			}
			if ((RoleBattleScoreId == scoreId) | flag)
			{
				float scorePercent2 = GetScorePercent(RoleBattleScoreId);
				LinkBarItem?.UpdateRoleScorePercent(scorePercent2);
			}
		}
	}

	public float GetScorePercent(int scoreId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		int score = BattleScoreModel.Instance.GetScore(scoreId);
		Nullable scoreCurLevelConfig = BattleScoreModel.Instance.GetScoreCurLevelConfig(scoreId);
		if (!scoreCurLevelConfig.HasValue)
		{
			return 0f;
		}
		BattleScoreLevelConf value = scoreCurLevelConfig.Value;
		int num = value.LowerUpperLimits(0);
		value = scoreCurLevelConfig.Value;
		int num2 = value.LowerUpperLimits(1);
		if (num == num2)
		{
			return 1f;
		}
		if (score <= num)
		{
			return 0f;
		}
		if (score >= num2)
		{
			return 1f;
		}
		return (float)(score - num) / (float)(num2 - 1 - num);
	}

	public int GetSyncLevel()
	{
		int scoreLevel = BattleScoreModel.Instance.GetScoreLevel(RoleBattleScoreId);
		int scoreLevel2 = BattleScoreModel.Instance.GetScoreLevel(MechaBattleScoreId);
		return Math.Min(scoreLevel, scoreLevel2);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		Clear();
	}

	protected void Clear()
	{
		IsRelinkReady = false;
		EventSystem.Instance.Remove(EEventName.BattleScoreChanged, (Delegate)new Action<int, int>(OnBattleScoreChanged));
		EventSystem.Instance.Remove(EEventName.OnBattleLinkStatusChanged, (Delegate)new Action<ELinkStatus>(OnBattleLinkStatusChanged));
		EventSystem.Instance.Remove(EEventName.OnNewLinkStatusChanged, (Delegate)new Action<ENewLinkStatus>(OnNewLinkStatusChanged));
		if (ChildViewData != null)
		{
			ChildViewData.RemoveCallback(EBattleUiChild.BattleHud, OnBattleHudVisibleChanged);
			ChildViewData = null;
		}
		SetSystemEntranceHidden(isHide: false);
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
		SetHomeButtonHidden(isHide: false);
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		RefreshHomeButtonHidden();
	}

	private void RefreshHomeButtonHidden()
	{
		SetHomeButtonHidden(!Info.Instance.IsInGamepad());
	}

	private void SetHomeButtonHidden(bool isHide)
	{
		if (IsHomeButtonHidden != isHide)
		{
			BattleUiChildViewData childViewData = BattleUiModel.Instance.ChildViewData;
			if (childViewData != null)
			{
				IsHomeButtonHidden = isHide;
				childViewData.SetChildVisible(EBattleUiVisibleReason.Custom, EBattleUiChild.HomeButton, !isHide);
			}
		}
	}

	private void SetSystemEntranceHidden(bool isHide)
	{
		if (IsSystemEntranceHidden != isHide)
		{
			BattleUiChildViewData childViewData = BattleUiModel.Instance.ChildViewData;
			if (childViewData != null)
			{
				IsSystemEntranceHidden = isHide;
				childViewData.SetChildrenVisible(EBattleUiVisibleReason.Custom, HideSystemEntranceChildren, !isHide);
			}
		}
	}

	protected override void OnTick(float delta)
	{
		LinkBarItem?.OnTick(delta);
	}

	private void OnClickDetails()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Data.LevelConfig ?? GetLevelConfig();
		int syncLevel = (HasInit ? CurrentSyncLevel : GetSyncLevel());
		MechaSyncRuleViewData mechaSyncRuleViewData = new MechaSyncRuleViewData
		{
			TipsFrom = EMechaSyncDetailTipsFrom.LevelInside
		};
		int levelId;
		if (!val.HasValue)
		{
			levelId = 0;
		}
		else
		{
			MechaSyncLevels valueOrDefault = val.GetValueOrDefault();
			levelId = valueOrDefault.Id;
		}
		mechaSyncRuleViewData.LevelId = levelId;
		mechaSyncRuleViewData.SyncLevel = syncLevel;
		MechaSyncRuleViewData param = mechaSyncRuleViewData;
		UiManager.Instance.OpenView(EUiViewName.ActivityMechaSyncRuleView, param);
	}

	private void OnClickQuit()
	{
		InstanceDungeonController.Instance.OnClickInstanceDungeonExitButton();
	}
}

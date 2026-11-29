using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.FSM;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlSuccessSettleView : UiViewBase
{
	private enum EComponent
	{
		TxtNum,
		PnlHeartLayout,
		SprHeart,
		SvInfo,
		Uiitem_TuJianPageBItem2,
		PnlTipsNext,
		BtnBack,
		BtnNext,
		TogDetail,
		PnlSelf,
		TxtTitle
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlSuccessSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlSuccessSettleView dangoBrawlSuccessSettleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlSuccessSettleView.HeartLayout = new GenericLayout<DangoBrawlRetryCountItem, DangoBrawlRetryCountInfo>((UUILayoutBase)(object)dangoBrawlSuccessSettleView.GetHorizontalLayout(1), dangoBrawlSuccessSettleView.CreateRetryCountItem);
					dangoBrawlSuccessSettleView.RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(dangoBrawlSuccessSettleView.GetScrollViewWithScrollbar(3), dangoBrawlSuccessSettleView.CreateRewardItem);
					dangoBrawlSuccessSettleView.BackBtn = new DangoBrawlFinalSettleButton();
					dangoBrawlSuccessSettleView.NextBtn = new DangoBrawlFinalSettleButton();
					dangoBrawlSuccessSettleView.BackBtn.OnClickCallBack = dangoBrawlSuccessSettleView.OnClickBack;
					dangoBrawlSuccessSettleView.NextBtn.OnClickCallBack = dangoBrawlSuccessSettleView.OnClickNext;
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						dangoBrawlSuccessSettleView.BackBtn.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlSuccessSettleView.GetItem(6)).GetOwner()),
						dangoBrawlSuccessSettleView.NextBtn.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlSuccessSettleView.GetItem(7)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	private GenericLayout<DangoBrawlRetryCountItem, DangoBrawlRetryCountInfo>? HeartLayout;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private DangoBrawlFinalSettleButton? BackBtn;

	private DangoBrawlFinalSettleButton? NextBtn;

	private readonly List<TItem> RewardDataList = new List<TItem>();

	private bool IsRewardClaimed;

	private EDangoBrawlSuccessSettleBtnMode CurrentLevelMode;

	private int CurrentLevelId;

	private int NextLevelId;

	private readonly Dictionary<EDangoBrawlSettleBtnText, string> btnTextMap = new Dictionary<EDangoBrawlSettleBtnText, string>
	{
		[EDangoBrawlSettleBtnText.Back] = "DangoBrawlBattleUIText_032",
		[EDangoBrawlSettleBtnText.NextLevel] = "DangoBrawlBattleUIText_033",
		[EDangoBrawlSettleBtnText.GoAdventure] = "DangoBrawlBattleUIText_034"
	};

	private ActivityDangoBrawlData? ActData => ActivityDangoBrawlController.Instance.MyActivityData;

	private DangoBrawlOutGameData? OutGameData => ActData?.GetOutGameData();

	public DangoBrawlSuccessSettleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action<EToggleState>(OnClickBackpackDetail));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitLevelInfo();
		InitRewardDataList();
		RefreshInfo();
	}

	protected override void OnBeforeDestroy()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBattleManager? battleManager = DangoBrawlModel.Instance.GetBattleManager(needCheck: false);
		if (battleManager != null)
		{
			DangoBrawlFsm? battleFsm = battleManager.GetBattleFsm();
			if (battleFsm != null)
			{
				UniTaskExtensions.Forget(battleFsm.ChangeState(EDangoBrawlFsmState.GameExit));
			}
		}
		base.OnBeforeDestroy();
	}

	private DangoBrawlRetryCountItem CreateRetryCountItem()
	{
		return new DangoBrawlRetryCountItem();
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = OnShowRewardReceivedCallBack
		};
	}

	private bool OnShowRewardReceivedCallBack(TItem _)
	{
		return IsRewardClaimed;
	}

	private void InitRewardDataList()
	{
		RewardDataList.Clear();
		IsRewardClaimed = false;
		IReadOnlyDictionary<int, int> readOnlyDictionary = ActData?.GetSettleRewardedItems();
		if (readOnlyDictionary == null)
		{
			return;
		}
		if (readOnlyDictionary.Count == 0)
		{
			IsRewardClaimed = true;
			int valueOrDefault = (OutGameData?.GetLevelData(CurrentLevelId)?.FirstClearDropId).GetValueOrDefault();
			if (valueOrDefault > 0)
			{
				RewardDataList.AddRange(RewardConfig.Instance.GetDropPackagePreviewItemList(valueOrDefault));
			}
			return;
		}
		int[] array = OutGameData?.GetLevelData(CurrentLevelId)?.UnlockRoleIdList ?? Array.Empty<int>();
		foreach (KeyValuePair<int, int> item in readOnlyDictionary)
		{
			if (Array.IndexOf(array, item.Key) < 0)
			{
				RewardDataList.Add(new TItem(new InventoryDefine.GetItemData(item.Key, 0), item.Value));
			}
		}
	}

	private void InitLevelInfo()
	{
		DangoBrawlInstBaseNotify val = ActData?.InstBase;
		int currentLevelId = ((val != null) ? val.ChallengeId : 0);
		bool num = (OutGameData?.GetLevelData(currentLevelId))?.IsNormalMode ?? true;
		CurrentLevelId = currentLevelId;
		if (num)
		{
			List<DangoBrawlLevelData> list = OutGameData?.GetLevelDataList(isNormalMode: true) ?? new List<DangoBrawlLevelData>();
			int num2 = list.FindIndex((DangoBrawlLevelData l) => l.Id == currentLevelId);
			DangoBrawlLevelData dangoBrawlLevelData = ((num2 >= 0 && num2 < list.Count - 1) ? list[num2 + 1] : null);
			if (dangoBrawlLevelData != null)
			{
				CurrentLevelMode = EDangoBrawlSuccessSettleBtnMode.Normal;
				NextLevelId = dangoBrawlLevelData.Id;
			}
			else
			{
				CurrentLevelMode = EDangoBrawlSuccessSettleBtnMode.NormalLastLevel;
				List<DangoBrawlLevelData> list2 = OutGameData?.GetLevelDataList(isNormalMode: false) ?? new List<DangoBrawlLevelData>();
				NextLevelId = ((list2.Count > 0) ? list2[0].Id : 0);
			}
		}
		else
		{
			List<DangoBrawlLevelData> list3 = OutGameData?.GetLevelDataList(isNormalMode: false) ?? new List<DangoBrawlLevelData>();
			int num3 = list3.FindIndex((DangoBrawlLevelData l) => l.Id == currentLevelId);
			DangoBrawlLevelData dangoBrawlLevelData2 = ((num3 >= 0 && num3 < list3.Count - 1) ? list3[num3 + 1] : null);
			if (dangoBrawlLevelData2 != null)
			{
				CurrentLevelMode = EDangoBrawlSuccessSettleBtnMode.Normal;
				NextLevelId = dangoBrawlLevelData2.Id;
			}
			else
			{
				CurrentLevelMode = EDangoBrawlSuccessSettleBtnMode.AdventureLastLevel;
				NextLevelId = 0;
			}
		}
	}

	private void RefreshInfo()
	{
		DangoBrawlInstBaseNotify? obj = ActData?.InstBase;
		int levelId = ((obj != null) ? obj.ChallengeId : 0);
		DangoBrawlLevelData dangoBrawlLevelData = OutGameData?.GetLevelData(levelId);
		int value = ((obj != null) ? obj.WinCount : 0);
		int usedCount = ((obj != null) ? obj.LoseCount : 0);
		int maxHp = dangoBrawlLevelData?.MaxRetryCount ?? 0;
		int num = dangoBrawlLevelData?.WinCount ?? 0;
		int num2 = dangoBrawlLevelData?.AdditionRound ?? 0;
		bool flag = DangoBrawlModel.Instance.GetBattleManager(needCheck: false)?.HasEnteredAdditionRound ?? false;
		int value2 = num + (flag ? num2 : 0);
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText($"{value}/{value2}", true);
		}
		var (text2, num3) = OutGameData?.GetLevelModeInfo(levelId) ?? ("", 0);
		LguiUtil.Instance.SetLocalTextNew(GetText(10), "DangoBrawlBattleUIText_042", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { text2, num3 }));
		HeartLayout?.RefreshByData(DangoBrawlUtil.BuildRetryHeartList(maxHp, usedCount));
		RefreshButtonDisplay();
		RefreshRewardDisplay(RewardDataList);
	}

	private void RefreshButtonDisplay()
	{
		bool uIActive = NextLevelId > 0 && OutGameData?.GetLevelData(NextLevelId)?.IsPassed != true;
		switch (CurrentLevelMode)
		{
		case EDangoBrawlSuccessSettleBtnMode.Normal:
		{
			NextBtn?.SetUiActive(visibility: true);
			NextBtn?.SetConfirmText(btnTextMap[EDangoBrawlSettleBtnText.NextLevel]);
			UUIItem? item3 = GetItem(5);
			if (item3 != null)
			{
				item3.SetUIActive(uIActive);
			}
			break;
		}
		case EDangoBrawlSuccessSettleBtnMode.NormalLastLevel:
		{
			NextBtn?.SetUiActive(visibility: true);
			NextBtn?.SetConfirmText(btnTextMap[EDangoBrawlSettleBtnText.GoAdventure]);
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(uIActive);
			}
			break;
		}
		case EDangoBrawlSuccessSettleBtnMode.AdventureLastLevel:
		{
			NextBtn?.SetUiActive(visibility: false);
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			break;
		}
		}
		BackBtn?.SetUiActive(visibility: true);
		BackBtn?.SetConfirmText(btnTextMap[EDangoBrawlSettleBtnText.Back]);
	}

	private void RefreshRewardDisplay(List<TItem> rewardDataList)
	{
		RewardScrollView?.RefreshByData(rewardDataList);
	}

	private void OnClickBack()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		bool isNormalMode = (OutGameData?.GetLevelData(CurrentLevelId))?.IsNormalMode ?? true;
		AfterLeaveInstanceDungeonOpenViewParam afterLeaveInstanceDungeonOpenViewParam = new AfterLeaveInstanceDungeonOpenViewParam();
		afterLeaveInstanceDungeonOpenViewParam.OpenViewName = EDangoBrawlViewName.LevelView;
		afterLeaveInstanceDungeonOpenViewParam.LevelId = CurrentLevelId;
		afterLeaveInstanceDungeonOpenViewParam.IsNormalMode = isNormalMode;
		AfterLeaveInstanceDungeonOpenViewParam openParam = afterLeaveInstanceDungeonOpenViewParam;
		UniTaskExtensions.Forget<bool>(ActivityDangoBrawlController.Instance.RequestLeaveInstanceDungeon(openParam));
	}

	private void OnClickNext()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (NextLevelId > 0)
		{
			AfterLeaveInstanceDungeonOpenViewParam afterLeaveInstanceDungeonOpenViewParam = new AfterLeaveInstanceDungeonOpenViewParam();
			afterLeaveInstanceDungeonOpenViewParam.OpenViewName = EDangoBrawlViewName.RoleSelectView;
			afterLeaveInstanceDungeonOpenViewParam.LevelId = NextLevelId;
			AfterLeaveInstanceDungeonOpenViewParam openParam = afterLeaveInstanceDungeonOpenViewParam;
			UniTaskExtensions.Forget<bool>(ActivityDangoBrawlController.Instance.RequestLeaveInstanceDungeon(openParam));
		}
	}

	private void OnClickBackpackDetail(EToggleState state)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlSettleRoleBagDetailView);
		UUIExtendToggle? extendToggle = GetExtendToggle(8);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}
}

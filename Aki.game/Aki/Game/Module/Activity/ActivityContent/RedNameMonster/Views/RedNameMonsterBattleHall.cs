using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterBattleHall : UiViewBase
{
	private enum EComponents
	{
		ItemCaption,
		ScrollTab,
		ItemTab,
		TxtTitle,
		TxtBaseDesc,
		TxtEnvDesc,
		ScrollReward,
		ItemReward,
		ItemConfirm,
		ItemLock,
		TexBoss,
		PnlBg01,
		PnlBg02,
		SprLevelColor1,
		SprLevelColor2,
		SprLevelColor3,
		TxtBossDesc
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateConfirmButtonProxy_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterBattleHall _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterBattleHall redNameMonsterBattleHall = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					redNameMonsterBattleHall.ConfirmButton = new RedNameMonsterHallBtn();
					UniTask val = redNameMonsterBattleHall.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)redNameMonsterBattleHall.GetItem(8)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateConfirmButtonProxy_003Ed__17>(ref val2, ref this);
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
				redNameMonsterBattleHall.ConfirmButton.SetFunction(redNameMonsterBattleHall.OnClickConfirm);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateLockPanelProxy_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterBattleHall _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterBattleHall redNameMonsterBattleHall = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					redNameMonsterBattleHall.LockPanel = new FunctionalPanelConditionLock();
					UniTask val = redNameMonsterBattleHall.LockPanel.CreateByActorAsync(((UActorComponent)redNameMonsterBattleHall.GetItem(9)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateLockPanelProxy_003Ed__16>(ref val2, ref this);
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
				redNameMonsterBattleHall.LockPanel.ButtonCallBack = redNameMonsterBattleHall.OnClickLockLocate;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RedNameMonsterBattleHall _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RedNameMonsterBattleHall redNameMonsterBattleHall = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						redNameMonsterBattleHall.CreateLockPanelProxy(),
						redNameMonsterBattleHall.CreateConfirmButtonProxy()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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

	private int CurrentBossId;

	private List<int> BossList = new List<int>();

	private FunctionalPanelConditionLock? LockPanel;

	private PopupCaptionItem? CaptionItem;

	private RedNameMonsterHallBtn? ConfirmButton;

	private GenericScrollView<RedNameMonsterBattleHallTabItem>? TabScrollView;

	private GenericScrollView<CommonItemSmallItemGrid>? RewardScrollView;

	private UiSequencePlayer? SequencePlayer;

	private ActivityRedNameMonsterData? ActivityData => ActivityRedNameMonsterController.Instance.MyActivityData;

	public RedNameMonsterBattleHall(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		num2++;
		span[num2] = (15, typeof(UUISprite));
		num2++;
		span[num2] = (16, typeof(UUIText));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitData();
		InitCaption();
		InitTabScrollView();
		InitRewardScrollView();
		InitSequencePlayer();
		InitSequenceEvent();
		RefreshBossDesc();
		RefreshLevelBg();
		RefreshLevelColor();
		RefreshLevelBgPic();
	}

	protected override void OnBeforeDestroy()
	{
		ClearTabScrollView();
		ClearRewardScrollView();
		ClearSequencePlayer();
		ClearSequenceEvent();
		LockPanel = null;
		CaptionItem = null;
		ConfirmButton = null;
	}

	[AsyncStateMachine(typeof(_003CCreateLockPanelProxy_003Ed__16))]
	private UniTask CreateLockPanelProxy()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateLockPanelProxy_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateLockPanelProxy_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateConfirmButtonProxy_003Ed__17))]
	private UniTask CreateConfirmButtonProxy()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateConfirmButtonProxy_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateConfirmButtonProxy_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitData()
	{
		BossList = NoLinq.SelectToList<RedNameBoss, int>((IEnumerable<RedNameBoss>)RedNameMonsterConfig.Instance.GetAllBossConfig(), (Func<RedNameBoss, int>)((RedNameBoss boss) => boss.Id));
		CurrentBossId = ((OpenParam is int num && BossList.Contains(num)) ? num : ((BossList.Count > 0) ? BossList[0] : 0));
		ActivityData?.SetBossUnlockedSeen(CurrentBossId, enable: true);
	}

	private void InitCaption()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickClose);
	}

	private void InitTabScrollView()
	{
		TabScrollView = new GenericScrollView<RedNameMonsterBattleHallTabItem>(GetScrollViewWithScrollbar(1), OnCreateTabItem);
		RefreshTabScrollView();
		RefreshTabSelection();
	}

	private void InitRewardScrollView()
	{
		RewardScrollView = new GenericScrollView<CommonItemSmallItemGrid>(GetScrollViewWithScrollbar(6), OnCreateRewardItem);
		RefreshRewardScrollView();
	}

	private void InitSequencePlayer()
	{
		if (SequencePlayer == null)
		{
			UUIItem rootItem = GetRootItem();
			if (rootItem != null)
			{
				SequencePlayer = new UiSequencePlayer(rootItem);
			}
		}
	}

	private void InitSequenceEvent()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
		}
	}

	private void ClearTabScrollView()
	{
		TabScrollView?.ClearChildren();
		TabScrollView = null;
	}

	private void ClearRewardScrollView()
	{
		RewardScrollView?.ClearChildren();
		RewardScrollView = null;
	}

	private void ClearSequencePlayer()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	private void ClearSequenceEvent()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
	}

	private void RefreshTabScrollView()
	{
		TabScrollView?.RefreshByData(BossList);
	}

	private void RefreshTabSelection()
	{
		List<RedNameMonsterBattleHallTabItem> list = TabScrollView?.GetScrollItemList();
		if (list == null)
		{
			return;
		}
		foreach (RedNameMonsterBattleHallTabItem item in list)
		{
			item.SetSelected(item.GetBossId() == CurrentBossId);
		}
	}

	private void RefreshRewardScrollView()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Nullable redNameBossConfig = RedNameMonsterConfig.Instance.GetRedNameBossConfig(CurrentBossId);
		if (!redNameBossConfig.HasValue)
		{
			RewardScrollView?.RefreshByData(new List<TItem>());
			return;
		}
		RedNameBoss value = redNameBossConfig.Value;
		int firstDropId = value.FirstDropId;
		if (firstDropId <= 0 || !RewardConfig.Instance.GetDropPackage(firstDropId).HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("bossId", CurrentBossId);
			buffer[1] = ("dropId", firstDropId);
			instance.Error((ELogModule)358, (ELogAuthor)107, "[RedNameMonsterBattleHall] 首通奖励掉落包配置无效", (ReadOnlySpan<(string, object)>)buffer);
			RewardScrollView?.RefreshByData(new List<TItem>());
		}
		else
		{
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(firstDropId);
			RewardScrollView?.RefreshByData(dropPackagePreviewItemList);
		}
	}

	private void RefreshBossDesc()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		Nullable redNameBossConfig = RedNameMonsterConfig.Instance.GetRedNameBossConfig(CurrentBossId);
		if (redNameBossConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			RedNameBoss value = redNameBossConfig.Value;
			instance.SetLocalTextNew(text, value.BossTitle);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(4);
			value = redNameBossConfig.Value;
			instance2.SetLocalTextNew(text2, value.BaseDescription);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(5);
			value = redNameBossConfig.Value;
			instance3.SetLocalTextNew(text3, value.EnvDescription);
			LguiUtil instance4 = LguiUtil.Instance;
			UUIText? text4 = GetText(16);
			value = redNameBossConfig.Value;
			instance4.SetLocalTextNew(text4, value.BossDescription);
			EBossLockState bossLockState = RedNameMonsterUtil.GetBossLockState(CurrentBossId);
			bool flag = RedNameMonsterUtil.IsBossUnlocked(CurrentBossId);
			ConfirmButton?.SetUiActive(flag);
			if (flag)
			{
				ConfirmButton?.SetLevel(CurrentBossId);
				ConfirmButton?.SetTextKey(IsCurrentBossCleared() ? "HMMonster_FightAgain" : "HMMonster_StartFight");
				ConfirmButton?.SetRedDotVisible(visible: false);
			}
			LockPanel?.SetUiActive(!flag);
			LockPanel?.SetButtonVisible(bossLockState.HasFlag(EBossLockState.BattleCountNotEnough));
			if (!flag)
			{
				RefreshLockText(bossLockState);
			}
		}
	}

	private void RefreshLockText(EBossLockState lockState)
	{
		string text = ((RedNameMonsterUtil.GetBossLevelAndNeedCount(CurrentBossId).Level > 1) ? (lockState switch
		{
			EBossLockState.BattleCountNotEnough | EBossLockState.PreviousStageNotCleared => "HMMonster_UnlockBoss_2", 
			EBossLockState.BattleCountNotEnough => "HMMonster_UnlockBoss_2_2", 
			EBossLockState.PreviousStageNotCleared => "HMMonster_UnlockBoss_2_3", 
			_ => "HMMonster_UnlockBoss_1", 
		}) : "HMMonster_UnlockBoss_1");
		string textId = text;
		LockPanel?.SetTextByTextId(textId);
	}

	private void RefreshTabRedDots()
	{
		List<RedNameMonsterBattleHallTabItem> list = TabScrollView?.GetScrollItemList();
		if (list == null)
		{
			return;
		}
		foreach (RedNameMonsterBattleHallTabItem item in list)
		{
			item.RefreshRedDot();
		}
	}

	private void RefreshLevelColor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		bool flag = IsLevelOne();
		int[] array = new int[3] { 13, 14, 15 };
		foreach (int name in array)
		{
			UUISprite sprite = GetSprite(name);
			if (sprite != null)
			{
				bool flag2 = !flag;
				Nullable val = ((UUIItem)sprite).changeColor;
				((UUIItem)sprite).SetChangeColor(flag2, ref val);
			}
		}
	}

	private void RefreshLevelBg()
	{
		bool flag = IsLevelOne();
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(12);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
	}

	private void RefreshLevelBgPic()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable redNameBossConfig = RedNameMonsterConfig.Instance.GetRedNameBossConfig(CurrentBossId);
		if (redNameBossConfig.HasValue)
		{
			RedNameBoss value = redNameBossConfig.Value;
			TrySetTextureByPath(value.BossBgPath, GetTexture(10));
		}
	}

	private bool IsCurrentBossCleared()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable redNameBossConfig = RedNameMonsterConfig.Instance.GetRedNameBossConfig(CurrentBossId);
		if (redNameBossConfig.HasValue)
		{
			RedNameBoss value = redNameBossConfig.Value;
			return RedNameMonsterUtil.RedNameMonsterState(value.PlayId) == ERedNameMonsterState.Checked;
		}
		return false;
	}

	private bool IsLevelOne()
	{
		if (BossList.Count > 0)
		{
			return CurrentBossId == BossList[0];
		}
		return false;
	}

	private ILayoutItem<RedNameMonsterBattleHallTabItem> OnCreateTabItem(object rawData, UUIItem uiItem, int index)
	{
		int bossId = (int)rawData;
		RedNameMonsterBattleHallTabItem redNameMonsterBattleHallTabItem = new RedNameMonsterBattleHallTabItem(uiItem);
		redNameMonsterBattleHallTabItem.DataInit(bossId, OnTabButtonClick);
		return new LayoutItem<RedNameMonsterBattleHallTabItem>
		{
			Key = index,
			Value = redNameMonsterBattleHallTabItem
		};
	}

	private ILayoutItem<CommonItemSmallItemGrid> OnCreateRewardItem(object rawData, UUIItem uiItem, int index)
	{
		TItem data = (TItem)rawData;
		CommonItemSmallItemGrid commonItemSmallItemGrid = new CommonItemSmallItemGrid();
		commonItemSmallItemGrid.ShowReceivedCallBack = (TItem _) => IsCurrentBossCleared();
		commonItemSmallItemGrid.Initialize(((UActorComponent)uiItem).GetOwner());
		commonItemSmallItemGrid.Refresh(data);
		return new LayoutItem<CommonItemSmallItemGrid>
		{
			Key = index,
			Value = commonItemSmallItemGrid
		};
	}

	private void OnClickConfirm()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		Nullable redNameBossConfig = RedNameMonsterConfig.Instance.GetRedNameBossConfig(CurrentBossId);
		if (!redNameBossConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[OnClickConfirm] 找不到红名Boss配置。", new ReadOnlySpan<(string, object)>(("bossId", (object)CurrentBossId)));
			return;
		}
		if (!RedNameMonsterUtil.IsBossUnlocked(CurrentBossId))
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[OnClickConfirm] Boss未解锁。", new ReadOnlySpan<(string, object)>(("bossId", (object)CurrentBossId)));
			return;
		}
		RedNameBoss value = redNameBossConfig.Value;
		int instanceId = value.InstanceId;
		int entranceIdByInstanceId = InstanceDungeonEntranceConfig.Instance.GetEntranceIdByInstanceId(instanceId);
		if (entranceIdByInstanceId > 0)
		{
			InstanceDungeonEntranceModel.Instance.InstanceId = instanceId;
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.EnterEntrance(entranceIdByInstanceId));
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnClickLockLocate()
	{
		int monsterId = RedNameMonsterUtil.GetInitialMapMonsterId();
		if (monsterId == 0)
		{
			Log.Instance.Error((ELogModule)358, (ELogAuthor)107, "[OnClickLockLocate] 没有可定位的推荐战点", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CloseMe((bool success) =>
		{
			if (success)
			{
				EventSystem.Instance.Emit(EEventName.RedNameMonsterLocateMonster, monsterId);
			}
		});
	}

	private void OnTabButtonClick(int bossId)
	{
		CurrentBossId = bossId;
		ActivityData?.SetBossUnlockedSeen(bossId, enable: true);
		RefreshBossDesc();
		RefreshLevelColor();
		RefreshLevelBg();
		RefreshTabSelection();
		RefreshTabRedDots();
		RefreshRewardScrollView();
		if (SequencePlayer == null)
		{
			RefreshLevelBgPic();
		}
		else
		{
			SequencePlayer?.PlaySequencePurely("Switch", blockClick: true);
		}
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (eventName == "SwitchEnter")
		{
			RefreshLevelBgPic();
		}
	}
}

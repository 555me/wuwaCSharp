using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorAtmosphereView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorAtmosphereView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorAtmosphereView springManorAtmosphereView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					springManorAtmosphereView.Caption = new PopupCaptionItem();
					list.Add(springManorAtmosphereView.Caption.CreateThenShowByActorAsync(((UActorComponent)springManorAtmosphereView.GetItem(0)).GetOwner()));
					springManorAtmosphereView.ReceiveButton = new ButtonItem();
					springManorAtmosphereView.ReceiveButton.SetFunction(springManorAtmosphereView.OnClickReward);
					list.Add(springManorAtmosphereView.ReceiveButton.OnlyCreateByActorAsync(((UActorComponent)springManorAtmosphereView.GetItem(8)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	private PopupCaptionItem? Caption;

	private NoCircleAttachView<SpringLevelData, LevelItem>? LevelAttachView;

	private GenericScrollViewNew<GetWayItem, int>? GetWayScrollView;

	private GenericScrollViewNew<UnlockItem, int>? UnlockScrollView;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private ButtonItem? ReceiveButton;

	private int SelectLevel = -1;

	private bool CachedReceived;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIScrollViewWithScrollbarComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIScrollViewWithScrollbarComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIText)),
			(17, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitCaption();
		InitLevelAttachView();
		InitGetWayScroll();
		InitUnlockScroll();
		InitRewardScroll();
		ReceiveButton?.SetRedDotVisible(bVisible: true);
	}

	protected override void OnBeforeShow()
	{
		RefreshLevelView();
		RefreshLevelExpDisplay();
	}

	protected override void OnBeforeHide()
	{
		GameSettingsDeviceRender.Instance.CancelPerformanceLimit(ViewInfo.Name);
	}

	private void RefreshView()
	{
		RefreshUnlockScroll();
		RefreshGetWayScroll();
		RefreshRewardPreview();
	}

	private void RefreshLevelExpDisplay()
	{
		SpringManorModel instance = SpringManorModel.Instance;
		int atmosphereLevel = instance.ActivityData.GetAtmosphereLevel();
		bool flag = instance.IsMaxLevel(atmosphereLevel);
		UUIText text = GetText(16);
		if (flag)
		{
			if (text != null)
			{
				text.ShowTextNew("Spring26_Atmosphere_Max");
			}
			return;
		}
		int atmosphere = instance.ActivityData.GetAtmosphere();
		int nextLevel = instance.GetNextLevel();
		int levelNeedExp = instance.GetLevelNeedExp(nextLevel);
		if (text != null)
		{
			text.SetText($"{atmosphere}/{levelNeedExp}", true);
		}
	}

	private void OnSelectLevel(int level, LevelItem levelItem)
	{
		if (SelectLevel != level)
		{
			LevelItem levelItem2 = LevelAttachView?.GetItemByShowIndex(SelectLevel - 1);
			if (levelItem2 != null)
			{
				levelItem2?.PlaySequence("SleToNor");
			}
			levelItem.PlaySequence("NorToSle");
			SelectLevel = level;
			RefreshView();
		}
	}

	private void InitCaption()
	{
		Caption?.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		Caption?.SetHelpCallBack(() =>
		{
			HelpController.Instance.OpenHelpById(495);
		});
	}

	private void InitRewardScroll()
	{
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(6), () => new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = IsReceived
		});
	}

	private bool IsReceived(TItem _)
	{
		return CachedReceived;
	}

	private void RefreshRewardPreview()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		SpringManorModel instance = SpringManorModel.Instance;
		Nullable levelConfig = instance.GetLevelConfig(SelectLevel);
		if (levelConfig.HasValue)
		{
			AtmosphereLevel value = levelConfig.Value;
			if (value.DropId != 0)
			{
				SpringManorData activityData = instance.ActivityData;
				value = levelConfig.Value;
				bool flag = (CachedReceived = activityData.IsLevelRewardClaimed(value.Id));
				RewardConfig instance2 = RewardConfig.Instance;
				value = levelConfig.Value;
				List<TItem> dropPackagePreviewItemList = instance2.GetDropPackagePreviewItemList(value.DropId);
				RewardScrollView?.RefreshByData(dropPackagePreviewItemList);
				if (flag)
				{
					SetRewardState(ERewardState.Received);
				}
				else if (instance.GetAtmosphereLevel() >= SelectLevel)
				{
					SetRewardState(ERewardState.CanReceive);
				}
				else
				{
					SetRewardState(ERewardState.Progress);
				}
				return;
			}
		}
		SetRewardState(ERewardState.None);
	}

	private void SetRewardState(ERewardState state)
	{
		bool flag = state == ERewardState.None;
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(12);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		ReceiveButton?.SetUiActive(state == ERewardState.CanReceive);
		UUIItem? item3 = GetItem(9);
		if (item3 != null)
		{
			item3.SetUIActive(state == ERewardState.Progress);
		}
		UUIItem? item4 = GetItem(10);
		if (item4 != null)
		{
			item4.SetUIActive(state == ERewardState.Received);
		}
	}

	private void InitGetWayScroll()
	{
		GetWayScrollView = new GenericScrollViewNew<GetWayItem, int>(GetScrollViewWithScrollbar(1), () => new GetWayItem
		{
			OnTrackPositionCallback = OnTrackPositionCallback
		});
	}

	private void InitUnlockScroll()
	{
		UnlockScrollView = new GenericScrollViewNew<UnlockItem, int>(GetScrollViewWithScrollbar(4), () => new UnlockItem
		{
			OnTrackPositionCallback = OnTrackPositionCallback
		});
	}

	private void OnTrackPositionCallback()
	{
		UiManager.Instance.ResetToBattleView();
	}

	private void RefreshGetWayScroll()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = SpringManorModel.Instance.GetLevelConfig(SelectLevel);
		if (!levelConfig.HasValue)
		{
			return;
		}
		List<int> list = new List<int>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			AtmosphereLevel value = levelConfig.Value;
			if (num2 >= value.UpgradeWayLength)
			{
				break;
			}
			value = levelConfig.Value;
			list.Add(value.UpgradeWay(num));
			num++;
		}
		GetWayScrollView?.RefreshByData(list);
	}

	private void RefreshUnlockScroll()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = SpringManorModel.Instance.GetLevelConfig(SelectLevel);
		if (!levelConfig.HasValue)
		{
			return;
		}
		List<int> list = new List<int>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			AtmosphereLevel value = levelConfig.Value;
			if (num2 >= value.UnlockFunctionLength)
			{
				break;
			}
			value = levelConfig.Value;
			list.Add(value.UnlockFunction(num));
			num++;
		}
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(list.Count == 0);
		}
		UnlockScrollView?.RefreshByData(list);
	}

	private void InitLevelAttachView()
	{
		LevelAttachView = new NoCircleAttachView<SpringLevelData, LevelItem>(((UActorComponent)GetItem(13)).GetOwner());
		UUIItem item = GetItem(14);
		item.SetUIActive(false);
		LevelAttachView.CreateItems(((UActorComponent)item).GetOwner(), 0f, CreateLevelItem);
	}

	private LevelItem CreateLevelItem(AActor actor, int index, int showNum)
	{
		LevelItem levelItem = new LevelItem();
		levelItem.CreateThenShowByActor(actor);
		levelItem.ClickCallback = OnClickLevel;
		levelItem.SelectCallback = OnSelectLevel;
		levelItem.GetIsSelectLevel = IsSelectLevel;
		return levelItem;
	}

	private void OnClickLevel(int level)
	{
		if (LevelAttachView?.GetCurrentSelectIndex() != level - 1)
		{
			LevelAttachView.AttachToIndex(level - 1);
		}
	}

	private bool IsSelectLevel(int level)
	{
		return SelectLevel == level;
	}

	private void RefreshLevelView()
	{
		List<SpringLevelData> totalLevelData = SpringManorModel.Instance.GetTotalLevelData();
		if (SelectLevel == -1)
		{
			int atmosphereLevel = SpringManorModel.Instance.GetAtmosphereLevel();
			LevelAttachView.ReloadView(totalLevelData.Count, totalLevelData.ToArray(), atmosphereLevel - 1);
			LevelAttachView.AttachToIndex(atmosphereLevel - 1, force: true);
			return;
		}
		foreach (LevelItem item in LevelAttachView.GetItems())
		{
			item.SetData(totalLevelData.ToArray());
			item?.RefreshPerformance();
		}
	}

	private void OnClickReward(int _)
	{
		SpringManorController.Instance.RequestAtmosphereRewardReceive(() =>
		{
			RefreshView();
			RefreshLevelView();
		});
	}
}

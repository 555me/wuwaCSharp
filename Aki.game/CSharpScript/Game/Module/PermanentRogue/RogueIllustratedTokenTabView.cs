using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueIllustratedTokenTabView : UiTabViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueIllustratedTokenTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueIllustratedTokenTabView rogueIllustratedTokenTabView = _003C_003E4__this;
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
						goto IL_014b;
					}
					rogueIllustratedTokenTabView.InitializeItemScrollView();
					rogueIllustratedTokenTabView.RewardItemBtn = new SmallItemGrid();
					val2 = rogueIllustratedTokenTabView.RewardItemBtn.CreateThenShowByActorAsync(((UActorComponent)rogueIllustratedTokenTabView.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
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
				rogueIllustratedTokenTabView.RewardItemBtn.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
				rogueIllustratedTokenTabView.RewardItemBtn.BindOnExtendToggleClicked(rogueIllustratedTokenTabView.OnClickGetReward);
				rogueIllustratedTokenTabView.InfoItem = new RogueIllustratedTokenItem();
				val2 = rogueIllustratedTokenTabView.InfoItem.CreateThenShowByActorAsync(((UActorComponent)rogueIllustratedTokenTabView.GetItem(1)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_014b;
				IL_014b:
				val.GetResult();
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

	private LoopScrollView<RogueIllustratedTokenMediumItemGrid, RogueTokenViewData>? ItemScrollView;

	private List<RogueTokenViewData> ItemViewDataList = new List<RogueTokenViewData>();

	private RogueTokenViewData? SelectedItemViewData;

	private int CurRewardItemId;

	private RogueIllustratedTokenItem? InfoItem;

	private SmallItemGrid? RewardItemBtn;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUITexture)),
			(10, typeof(UUINiagara))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickGetAllReward)),
			(6, (Action)(() =>
			{
				OnClickGetReward(null);
			}))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshItemData();
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.PermanentRogueRewardUpdate, (Action)OnGetRewardUpdate);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PermanentRogueRewardUpdate, (Action)OnGetRewardUpdate);
	}

	protected override void OnStart()
	{
		RefreshGetAllRewardBtn();
	}

	protected override void OnBeforeDestroy()
	{
		SelectedItemViewData = null;
		ItemScrollView = null;
		RewardItemBtn = null;
	}

	private void InitializeItemScrollView()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(7)).GetOwner();
		ItemScrollView = new LoopScrollView<RogueIllustratedTokenMediumItemGrid, RogueTokenViewData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnGridProxyCreate);
	}

	private void RefreshItemData()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ((RogueIllustratedTabData)Params).Config;
		ItemViewDataList = GenerateTokenViewData(config);
		ItemScrollView.RefreshByData(ItemViewDataList, keepContentPosition: false, () =>
		{
			OnItemButtonClicked(ItemViewDataList[0]);
		}, playGridAnim: true);
		ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
		int season;
		if (!config.HasValue)
		{
			season = 0;
		}
		else
		{
			RogueResTheme valueOrDefault = config.GetValueOrDefault();
			season = valueOrDefault.Id;
		}
		int[] tokenCount = instance.GetTokenCount(season);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "RogueRes_UnlockProgress", new _003C_003Ez__ReadOnlySingleElementList<object>($"{tokenCount[0]}/{tokenCount[1]}"));
	}

	private RogueIllustratedTokenMediumItemGrid OnGridProxyCreate()
	{
		RogueIllustratedTokenMediumItemGrid rogueIllustratedTokenMediumItemGrid = new RogueIllustratedTokenMediumItemGrid();
		rogueIllustratedTokenMediumItemGrid.BindOnItemButtonClickedCallback(OnItemButtonClicked);
		return rogueIllustratedTokenMediumItemGrid;
	}

	private void OnItemButtonClicked(RogueTokenViewData data)
	{
		if (SelectedItemViewData == data)
		{
			int gridIndex = ItemViewDataList.IndexOf(data);
			ItemScrollView.DeselectCurrentGridProxy();
			ItemScrollView.SelectGridProxy(gridIndex);
		}
		else
		{
			SelectedItem(data);
		}
	}

	private void OnClickGetAllReward()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		Nullable config = ((RogueIllustratedTabData)Params).Config;
		HashSet<int> tokenIndexSet = ActivityPermanentRogueModel.Instance.GetTokenIndexSet(config);
		List<int> list = new List<int>();
		foreach (int item in tokenIndexSet)
		{
			if ((int)ActivityPermanentRogueModel.Instance.GetCollectItemState(item) == 1)
			{
				list.Add(item);
			}
		}
		(ActivityManager.GetActivityController((ActivityType)45) as ActivityPermanentRogueController).RequestIllustrationAward(list.ToArray());
	}

	private void OnClickGetReward(MediumItemGridExtendCallback _)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if (SelectedItemViewData != null)
		{
			if ((int)ActivityPermanentRogueModel.Instance.GetCollectItemState(SelectedItemViewData.GetCollectionIndex()) != 1)
			{
				ItemController.Instance.OpenItemTipsByItemId(CurRewardItemId);
				return;
			}
			(ActivityManager.GetActivityController((ActivityType)45) as ActivityPermanentRogueController).RequestIllustrationAward(new int[1] { SelectedItemViewData.GetCollectionIndex() });
		}
	}

	private List<RogueTokenViewData> GenerateTokenViewData(Nullable config)
	{
		HashSet<int> tokenIndexSet = ActivityPermanentRogueModel.Instance.GetTokenIndexSet(config);
		List<RogueTokenViewData> list = new List<RogueTokenViewData>();
		List<int> list2 = new List<int>(tokenIndexSet);
		list2.Sort((int a, int b) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = stateSwitch(ActivityPermanentRogueModel.Instance.GetCollectItemState(a));
			int num2 = stateSwitch(ActivityPermanentRogueModel.Instance.GetCollectItemState(b));
			if (num == num2)
			{
				Nullable config2 = ConfigRogueResCollectionByIdKey.GetConfig(a, true);
				Nullable config3 = ConfigRogueResCollectionByIdKey.GetConfig(b, true);
				RogueResCollection value = config2.Value;
				Nullable config4 = ConfigRogueResBuffPoolById.GetConfig(value.Id, true);
				value = config3.Value;
				Nullable config5 = ConfigRogueResBuffPoolById.GetConfig(value.Id, true);
				int? num3;
				RogueResBuffPool val;
				if (!config4.HasValue)
				{
					num3 = null;
				}
				else
				{
					val = config4.GetValueOrDefault();
					num3 = val.Quality;
				}
				int? num4 = num3;
				int? num5;
				if (!config5.HasValue)
				{
					num5 = null;
				}
				else
				{
					val = config5.GetValueOrDefault();
					num5 = val.Quality;
				}
				if (num4 == num5)
				{
					value = config2.Value;
					int sortId = value.SortId;
					value = config3.Value;
					if (sortId != value.SortId)
					{
						value = config2.Value;
						int sortId2 = value.SortId;
						value = config3.Value;
						return sortId2 - value.SortId;
					}
					value = config2.Value;
					int id = value.Id;
					value = config3.Value;
					return id - value.Id;
				}
				val = config5.Value;
				int quality = val.Quality;
				val = config4.Value;
				return quality - val.Quality;
			}
			return num - num2;
		});
		foreach (int item2 in list2)
		{
			RogueTokenViewData item = CreateTokenViewData(item2);
			list.Add(item);
		}
		return list;
		static int stateSwitch(SignState a)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Invalid comparison between Unknown and I4
			if ((int)a == 0)
			{
				return 2;
			}
			if ((int)a == 1)
			{
				return 0;
			}
			return 1;
		}
	}

	private void SelectedItem(RogueTokenViewData? data)
	{
		if (data != null)
		{
			RefreshSelectedItemView(data);
		}
	}

	private void RefreshSelectedItemView(RogueTokenViewData itemViewData)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Invalid comparison between Unknown and I4
		if (SelectedItemViewData != null)
		{
			ItemScrollView.DeselectCurrentGridProxy();
		}
		int gridIndex = ItemViewDataList.IndexOf(itemViewData);
		if (!ItemScrollView.IsGridDisplaying(gridIndex))
		{
			ItemScrollView.ScrollToGridIndex(gridIndex);
		}
		SelectedItemViewData = itemViewData;
		ItemScrollView.SelectGridProxy(gridIndex, fireEvent: true);
		ItemScrollView.RefreshGridProxy(gridIndex);
		RefreshItemTipsComp(itemViewData);
		Nullable config = ConfigRogueResCollectionByIdKey.GetConfig(itemViewData.GetCollectionIndex(), true);
		ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
		RogueResCollection value = config.Value;
		SignState collectItemState = instance.GetCollectItemState(value.IdKey);
		UUIItem item = GetItem(5);
		if ((int)collectItemState == 2)
		{
			item.SetUIActive(false);
			return;
		}
		value = config.Value;
		item.SetUIActive(RefreshRewardItemGrid(value.Award, (int)collectItemState == 0));
	}

	public void RefreshItemTipsComp(RogueTokenViewData itemViewData)
	{
		RogueResGainData tokenTipsData = ActivityPermanentRogueModel.Instance.GetTokenTipsData(itemViewData.GetConfigId());
		InfoItem?.Refresh(tokenTipsData, isSelected: true, 0);
	}

	private RogueTokenViewData CreateTokenViewData(int indexId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		Nullable config = ConfigRogueResCollectionByIdKey.GetConfig(indexId, true);
		Nullable val = ActivityPermanentRogueModel.Instance?.GetCollectItemState(indexId);
		IllustratedTokenDataInfo illustratedTokenDataInfo = new IllustratedTokenDataInfo();
		RogueResCollection value = config.Value;
		illustratedTokenDataInfo.ConfigId = value.Id;
		illustratedTokenDataInfo.CollectionIndex = indexId;
		illustratedTokenDataInfo.IsLock = val == (Nullable)0;
		illustratedTokenDataInfo.HasRedDot = (int)val.GetValueOrDefault() == 1;
		illustratedTokenDataInfo.IsSelectOn = false;
		return new RogueTokenViewData(illustratedTokenDataInfo);
	}

	private bool RefreshRewardItemGrid(int rewardId, bool isLock)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(rewardId);
		if (!dropPackage.HasValue)
		{
			return false;
		}
		DropPackage value = dropPackage.Value;
		using (IEnumerator<DicIntInt> enumerator = value.DropPreviewIter().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				DicIntInt current = enumerator.Current;
				PropSmallItemGrid parameters = new PropSmallItemGrid
				{
					Data = null,
					ItemConfigId = current.Key,
					BottomText = current.Value.ToString()
				};
				CurRewardItemId = current.Key;
				RewardItemBtn.Apply(parameters);
				RewardItemBtn.SetLockBlackVisible(isLock);
				RewardItemBtn.SetReceivableVisible(!isLock);
			}
		}
		string textStringId = (isLock ? "RogueRes_Lock" : "RogueRes_Unlock");
		FColor changeColor = ((UUIItem)GetTexture(9)).changeColor;
		UUITexture? texture = GetTexture(9);
		bool flag = !isLock;
		Nullable val = changeColor;
		((UUIItem)texture).SetChangeColor(flag, ref val);
		LguiUtil.Instance.SetLocalTextNew(GetText(8), textStringId);
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!isLock);
		}
		if (GetUiNiagara(10).GetIsActive() && !isLock)
		{
			GetUiNiagara(10).ActivateSystem(true);
		}
		else
		{
			((UUIItem)GetUiNiagara(10)).SetUIActive(!isLock);
		}
		return true;
	}

	private void RefreshGetAllRewardBtn()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ((RogueIllustratedTabData)Params).Config;
		ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
		int seasonId;
		if (!config.HasValue)
		{
			seasonId = 0;
		}
		else
		{
			RogueResTheme valueOrDefault = config.GetValueOrDefault();
			seasonId = valueOrDefault.Id;
		}
		bool haveTokenAward = instance.GetHaveTokenAward(seasonId);
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(haveTokenAward);
		}
	}

	private void OnGetRewardUpdate()
	{
		RefreshGetAllRewardBtn();
		Nullable config = ((RogueIllustratedTabData)Params).Config;
		int? num = SelectedItemViewData?.GetConfigId();
		ItemViewDataList = GenerateTokenViewData(config);
		foreach (RogueTokenViewData itemViewData in ItemViewDataList)
		{
			if (num == itemViewData.GetConfigId())
			{
				SelectedItemViewData = itemViewData;
				break;
			}
		}
		ItemScrollView.UpdateData(ItemViewDataList);
		RefreshSelectedItemView(SelectedItemViewData);
	}
}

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
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueIllustratedEventTabView : UiTabViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueIllustratedEventTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueIllustratedEventTabView rogueIllustratedEventTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rogueIllustratedEventTabView.RewardItemBtn = new SmallItemGrid();
					UniTask val = rogueIllustratedEventTabView.RewardItemBtn.CreateThenShowByActorAsync(((UActorComponent)rogueIllustratedEventTabView.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				rogueIllustratedEventTabView.RewardItemBtn.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
				rogueIllustratedEventTabView.RewardItemBtn.BindOnExtendToggleClicked(rogueIllustratedEventTabView.OnClickGetReward);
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

	private LoopScrollView<RogueIllustratedEventItem, int>? ScrollView;

	private List<int> ItemViewDataList = new List<int>();

	private int CurRewardItemId;

	private int? SelectedItemViewData;

	private SmallItemGrid? RewardItemBtn;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUITexture)),
			(11, typeof(UUINiagara)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(13, new Action(OnClickGetAllReward)),
			(6, (Action)(() =>
			{
				OnClickGetReward(null);
			}))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitializeScrollView();
	}

	protected override void OnBeforeShow()
	{
		RefreshItemData();
		RefreshGetAllRewardBtn();
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.PermanentRogueRewardUpdate, (Action)OnGetRewardUpdate);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PermanentRogueRewardUpdate, (Action)OnGetRewardUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		SelectedItemViewData = null;
		ScrollView = null;
		RewardItemBtn = null;
	}

	private void InitializeScrollView()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		ScrollView = new LoopScrollView<RogueIllustratedEventItem, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnGridProxyCreate);
	}

	private void RefreshItemData()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		RogueIllustratedTabData rogueIllustratedTabData = (RogueIllustratedTabData)Params;
		Nullable config = rogueIllustratedTabData.Config;
		ItemViewDataList = GenerateTokenViewData(config);
		ScrollView.RefreshByData(ItemViewDataList, keepContentPosition: false, () =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			SignState collectItemState = ActivityPermanentRogueModel.Instance.GetCollectItemState(ItemViewDataList[0]);
			OnItemButtonClicked(ItemViewDataList[0], collectItemState);
		}, playGridAnim: true);
		ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
		ref Nullable config2 = ref rogueIllustratedTabData.Config;
		int season;
		if (!config2.HasValue)
		{
			season = 0;
		}
		else
		{
			RogueResTheme valueOrDefault = config2.GetValueOrDefault();
			season = valueOrDefault.Id;
		}
		int[] eventCount = instance.GetEventCount(season, rogueIllustratedTabData.TabType == ERogueHandbookType.NormalEvent);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "RogueRes_UnlockProgress", new _003C_003Ez__ReadOnlySingleElementList<object>($"{eventCount[0]}/{eventCount[1]}"));
	}

	private RogueIllustratedEventItem OnGridProxyCreate()
	{
		RogueIllustratedEventItem rogueIllustratedEventItem = new RogueIllustratedEventItem();
		rogueIllustratedEventItem.BindOnItemButtonClickedCallback(OnItemButtonClicked);
		return rogueIllustratedEventItem;
	}

	private void OnItemButtonClicked(int data, SignState state)
	{
		if (SelectedItemViewData == data)
		{
			int gridIndex = ItemViewDataList.IndexOf(data);
			ScrollView.DeselectCurrentGridProxy();
			ScrollView.SelectGridProxy(gridIndex);
		}
		else
		{
			SelectedItem(data);
		}
	}

	private void OnClickGetAllReward()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		RogueIllustratedTabData rogueIllustratedTabData = (RogueIllustratedTabData)Params;
		Nullable config = rogueIllustratedTabData.Config;
		HashSet<int> hashSet = ((rogueIllustratedTabData.TabType == ERogueHandbookType.NormalEvent) ? ActivityPermanentRogueModel.Instance.GetNormalIndexSet(config) : ActivityPermanentRogueModel.Instance.GetMapIndexSet(config));
		List<int> list = new List<int>();
		foreach (int item in hashSet)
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
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		if (SelectedItemViewData.HasValue)
		{
			if ((int)ActivityPermanentRogueModel.Instance.GetCollectItemState(SelectedItemViewData.Value) != 1)
			{
				ItemController.Instance.OpenItemTipsByItemId(CurRewardItemId);
				return;
			}
			(ActivityManager.GetActivityController((ActivityType)45) as ActivityPermanentRogueController).RequestIllustrationAward(new int[1] { SelectedItemViewData.Value });
		}
	}

	private List<int> GenerateTokenViewData(Nullable config)
	{
		HashSet<int> hashSet = new HashSet<int>();
		hashSet = ((((RogueIllustratedTabData)Params).TabType != ERogueHandbookType.NormalEvent) ? ActivityPermanentRogueModel.Instance.GetMapIndexSet(config) : ActivityPermanentRogueModel.Instance.GetNormalIndexSet(config));
		List<int> list = new List<int>(hashSet);
		list.Sort((int a, int b) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = stateSwitch(ActivityPermanentRogueModel.Instance.GetCollectItemState(a));
			int num2 = stateSwitch(ActivityPermanentRogueModel.Instance.GetCollectItemState(b));
			if (num == num2)
			{
				RogueResCollection value = ConfigRogueResCollectionByIdKey.GetConfig(a, true).Value;
				RogueResCollection value2 = ConfigRogueResCollectionByIdKey.GetConfig(b, true).Value;
				if (value.SortId != value2.SortId)
				{
					return value.SortId - value2.SortId;
				}
				return value.Id - value2.Id;
			}
			return num - num2;
		});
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

	private void SelectedItem(int? data)
	{
		if (data.HasValue)
		{
			RefreshSelectedItemView(data.Value);
		}
	}

	private void RefreshSelectedItemView(int itemViewData)
	{
		if (SelectedItemViewData.HasValue)
		{
			ScrollView.DeselectCurrentGridProxy();
		}
		int gridIndex = ItemViewDataList.IndexOf(itemViewData);
		if (!ScrollView.IsGridDisplaying(gridIndex))
		{
			ScrollView.ScrollToGridIndex(gridIndex);
		}
		SelectedItemViewData = itemViewData;
		ScrollView.SelectGridProxy(gridIndex, fireEvent: true);
		ScrollView.RefreshGridProxy(gridIndex);
		RefreshItemTipsComp(itemViewData);
	}

	public void RefreshItemTipsComp(int index)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Invalid comparison between Unknown and I4
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Invalid comparison between Unknown and I4
		Nullable config = ConfigRogueResCollectionByIdKey.GetConfig(index, true);
		RogueResCollection value = config.Value;
		int id = value.Id;
		SignState collectItemState = ActivityPermanentRogueModel.Instance.GetCollectItemState(index);
		Nullable config2 = ConfigRogueResGridEventById.GetConfig(id, true);
		MapRogueConfig instance = MapRogueConfig.Instance;
		RogueResGridEvent value2 = config2.Value;
		Nullable rogueEventPlotById = instance.GetRogueEventPlotById(value2.Plot);
		MapRogueConfig instance2 = MapRogueConfig.Instance;
		RogueResEventPlot value3 = rogueEventPlotById.Value;
		Nullable eventBgById = instance2.GetEventBgById(value3.BgResource);
		RogueResEventBg value4;
		string text;
		if (PlayerInfoModel.Instance?.GetPlayerGender() != EPlayerGender.Female)
		{
			value4 = eventBgById.Value;
			text = value4.HandBookBgPath;
		}
		else
		{
			value4 = eventBgById.Value;
			text = value4.HandBookBgFemalePath;
		}
		string path = text;
		SetTextureByPath(path, GetTexture(3), null, (bool _) =>
		{
			((UUITextureBase)GetTexture(3)).SetSizeFromTexture();
		});
		if ((int)collectItemState != 0)
		{
			value = config.Value;
			string desc;
			if (!StringUtils.IsBlank(value.Desc))
			{
				value = config.Value;
				desc = value.Desc;
			}
			else
			{
				value2 = config2.Value;
				desc = value2.Desc;
			}
			string text2 = desc;
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(12);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(4), text2 ?? "");
		}
		else
		{
			UUIItem? item3 = GetItem(7);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUIItem? item4 = GetItem(12);
			if (item4 != null)
			{
				item4.SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "RogueRes_CollectionEventLock");
		}
		if ((int)collectItemState == 2)
		{
			UUIItem? item5 = GetItem(8);
			if (item5 != null)
			{
				item5.SetUIActive(false);
			}
			return;
		}
		UUIItem? item6 = GetItem(8);
		if (item6 != null)
		{
			item6.SetUIActive(true);
		}
		value = config.Value;
		RefreshRewardItemGrid(value.Award, (int)collectItemState == 0);
	}

	private bool RefreshRewardItemGrid(int rewardId, bool isLock)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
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
		LguiUtil.Instance.SetLocalTextNew(GetText(9), textStringId);
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!isLock);
		}
		FColor changeColor = ((UUIItem)GetTexture(10)).changeColor;
		UUITexture? texture = GetTexture(10);
		bool flag = !isLock;
		Nullable val = changeColor;
		((UUIItem)texture).SetChangeColor(flag, ref val);
		if (GetUiNiagara(11).GetIsActive() && !isLock)
		{
			GetUiNiagara(11).ActivateSystem(true);
		}
		else
		{
			((UUIItem)GetUiNiagara(11)).SetUIActive(!isLock);
		}
		return true;
	}

	private void RefreshGetAllRewardBtn()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		RogueIllustratedTabData rogueIllustratedTabData = (RogueIllustratedTabData)Params;
		Nullable config = rogueIllustratedTabData.Config;
		RogueResTheme value;
		bool flag;
		if (rogueIllustratedTabData.TabType != ERogueHandbookType.NormalEvent)
		{
			ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
			int seasonId;
			if (!config.HasValue)
			{
				seasonId = 0;
			}
			else
			{
				value = config.Value;
				seasonId = value.Id;
			}
			flag = instance.GetHaveMapAward(seasonId);
		}
		else
		{
			ActivityPermanentRogueModel instance2 = ActivityPermanentRogueModel.Instance;
			int seasonId2;
			if (!config.HasValue)
			{
				seasonId2 = 0;
			}
			else
			{
				value = config.Value;
				seasonId2 = value.Id;
			}
			flag = instance2.GetHaveNormalAward(seasonId2);
		}
		bool uIActive = flag;
		UUIButtonComponent? button = GetButton(13);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
	}

	private void OnGetRewardUpdate()
	{
		RefreshGetAllRewardBtn();
		Nullable config = ((RogueIllustratedTabData)Params).Config;
		ItemViewDataList = GenerateTokenViewData(config);
		ScrollView.UpdateData(ItemViewDataList);
		ScrollView.DeselectCurrentGridProxy();
		ScrollView.SelectGridProxy(ItemViewDataList.IndexOf(SelectedItemViewData.Value));
		RefreshItemTipsComp(SelectedItemViewData.Value);
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhantomBattleFettersViewItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayHideSequence_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomBattleFettersViewItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomBattleFettersViewItem phantomBattleFettersViewItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = phantomBattleFettersViewItem.LevelSequencePlayer.PlaySequenceAsync("Close", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayHideSequence_003Ed__19>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayStartSequence_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomBattleFettersViewItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomBattleFettersViewItem phantomBattleFettersViewItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = phantomBattleFettersViewItem.LevelSequencePlayer.PlaySequenceAsync("Start", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStartSequence_003Ed__18>(ref val2, ref this);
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

	private readonly EFilterSortGroupId UseWayId = EFilterSortGroupId.PhantomFetter;

	private LoopScrollView<PhantomFettersItem, PhantomFetterItemData>? PhantomFettersScrollView;

	private List<PhantomFetterItemData>? PhantomFetterDataList;

	private FilterEntrance<PhantomFetterGroup>? FilterEntrance;

	private SortEntrance<PhantomFetterGroup>? SortEntrance;

	private GenericLayout<VisionFetterDescItem, VisionFetterDescData>? Layout;

	private GenericLayout<VisionFetterMonsterItem, VisionFetterMonsterData>? MonsterLayout;

	private LevelSequencePlayer? LevelSequencePlayer;

	private int CurrentSelectGroupId;

	private int RoleId;

	private List<int> RecommendGroupIds = new List<int>();

	private readonly int OutSizeSelectFetterGroupId;

	private bool ObserverShowState;

	private bool NeedProcessObserver;

	public Action? OnFastFilter;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIVerticalLayout)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIScrollViewWithScrollbarComponent))
		};
		if (OnFastFilter != null)
		{
			BtnBindInfo = new List<(int, Delegate)> { (5, OnFastFilter) };
		}
		else
		{
			BtnBindInfo = new List<(int, Delegate)>();
		}
		BtnBindInfo.Add((12, new Action(OnClickDetect)));
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		PhantomFettersScrollView = new LoopScrollView<PhantomFettersItem, PhantomFetterItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnGridProxyCreate);
		FilterEntrance = new FilterEntrance<PhantomFetterGroup>(GetItem(6), OnFilterRefresh);
		SortEntrance = new SortEntrance<PhantomFetterGroup>(GetItem(7), OnFilterRefresh);
		Layout = new GenericLayout<VisionFetterDescItem, VisionFetterDescData>((UUILayoutBase)(object)GetVerticalLayout(3), InitItem);
		MonsterLayout = new GenericLayout<VisionFetterMonsterItem, VisionFetterMonsterData>((UUILayoutBase)(object)GetVerticalLayout(10), InitMonsterItem);
		FilterEntrance.SetUiActive(!CalabashModel.Instance.OnlyShowBattleFettersTab);
		SortEntrance.SetUiActive(!CalabashModel.Instance.OnlyShowBattleFettersTab);
	}

	private VisionFetterMonsterItem InitMonsterItem()
	{
		return new VisionFetterMonsterItem();
	}

	[AsyncStateMachine(typeof(_003CPlayStartSequence_003Ed__18))]
	public UniTask PlayStartSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayStartSequence_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayStartSequence_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayHideSequence_003Ed__19))]
	public UniTask PlayHideSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayHideSequence_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayHideSequence_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private VisionFetterDescItem InitItem()
	{
		return new VisionFetterDescItem();
	}

	private void OnClickDetect()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(CurrentSelectGroupId);
		SkipTaskManager.RunByConfigId(fetterGroupById.AccessId);
	}

	private PhantomFettersItem OnGridProxyCreate()
	{
		PhantomFettersItem phantomFettersItem = new PhantomFettersItem();
		phantomFettersItem.BindOnItemButtonClickedCallback(OnItemButtonClicked);
		return phantomFettersItem;
	}

	protected override void OnBeforeShow()
	{
		object openParam = OpenParam;
		bool flag = default;
		int num;
		if (openParam is bool)
		{
			flag = (bool)openParam;
			num = 1;
		}
		else
		{
			num = 0;
		}
		NeedProcessObserver = (byte)((uint)num & (flag ? 1u : 0u)) != 0;
		if (UiSceneManager.Instance.HasVisionSkeletalHandle() && NeedProcessObserver)
		{
			UiModelDataComponent uiModelDataComponent = UiSceneManager.Instance.GetVisionSkeletalHandle().Model?.CheckGetComponent<UiModelDataComponent>();
			ObserverShowState = uiModelDataComponent?.GetVisible() ?? false;
			uiModelDataComponent?.SetVisible(visible: false);
		}
		UpdateFliterComponent();
	}

	private void UpdateFliterComponent()
	{
		PhantomFetterGroup[] phantomFetterGroupList = CalabashModel.Instance.GetPhantomFetterGroupList();
		FilterEntrance.UpdateData(UseWayId, new List<PhantomFetterGroup>(phantomFetterGroupList), RoleId);
		int uniqueIdByGroupId = FilterEntrance.GetUniqueIdByGroupId(UseWayId);
		SortEntrance.SetFilterUniqueId(uniqueIdByGroupId);
		SortEntrance.UpdateData(UseWayId, new List<PhantomFetterGroup>(phantomFetterGroupList), RoleId);
		int uniqueIdByGroupId2 = SortEntrance.GetUniqueIdByGroupId(UseWayId);
		FilterEntrance.SetSortUniqueId(uniqueIdByGroupId2);
	}

	private void SortFetterDataListByRecommend()
	{
		if (PhantomFetterDataList == null || PhantomFetterDataList.Count == 0 || RecommendGroupIds.Count == 0)
		{
			return;
		}
		Dictionary<int, int> orderMap = new Dictionary<int, int>();
		for (int i = 0; i < RecommendGroupIds.Count; i++)
		{
			orderMap[RecommendGroupIds[i]] = i;
		}
		PhantomFetterDataList.Sort((PhantomFetterItemData a, PhantomFetterItemData b) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			Dictionary<int, int> dictionary = orderMap;
			PhantomFetterGroup value = a.PhantomFetterGroup.Value;
			int? num = (dictionary.TryGetValue(value.Id, out var value2) ? new int?(value2) : ((int?)null));
			Dictionary<int, int> dictionary2 = orderMap;
			value = b.PhantomFetterGroup.Value;
			int? num2 = (dictionary2.TryGetValue(value.Id, out var value3) ? new int?(value3) : ((int?)null));
			if (num.HasValue && num2.HasValue)
			{
				return num.Value - num2.Value;
			}
			if (num.HasValue)
			{
				return -1;
			}
			return num2.HasValue ? 1 : 0;
		});
	}

	private void OnFilterRefresh(List<PhantomFetterGroup> list, bool isOutSideChange, EFilterSortType operationType)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetterDataList = new List<PhantomFetterItemData>();
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			PhantomFetterItemData phantomFetterItemData = new PhantomFetterItemData();
			phantomFetterItemData.PhantomFetterGroup = list[i];
			phantomFetterItemData.RoleId = RoleId;
			phantomFetterItemData.RecommendGroupIds = RecommendGroupIds;
			PhantomFetterDataList.Add(phantomFetterItemData);
		}
		SortFetterDataListByRecommend();
		RefreshScrollView();
		RefreshRightItem(list);
	}

	private void RefreshRightItem(IList list)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		GetItem(8).SetUIActive(list.Count > 0);
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(list.Count > 0 && OnFastFilter != null);
	}

	private void RefreshMonster(List<int> monsterList)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		int count = monsterList.Count;
		Dictionary<int, List<VisionDetailMonsterItemData>> dictionary = new Dictionary<int, List<VisionDetailMonsterItemData>>();
		for (int i = 0; i < count; i++)
		{
			PhantomItem val = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(monsterList[i])[0];
			int rarity = val.Rarity;
			PhantomRarity value = PhantomBattleConfig.Instance.GetPhantomRareConfig(rarity).Value;
			int cost = value.Cost;
			if (!dictionary.TryGetValue(cost, out var value2))
			{
				value2 = new List<VisionDetailMonsterItemData>();
				dictionary.Add(cost, value2);
			}
			value2.Add(new VisionDetailMonsterItemData(monsterList[i], 0, RoleId));
		}
		int? onlyMonsterCostShowMaxLevel = CalabashModel.Instance.OnlyMonsterCostShowMaxLevel;
		List<VisionFetterMonsterData> list = new List<VisionFetterMonsterData>();
		foreach (KeyValuePair<int, List<VisionDetailMonsterItemData>> item in dictionary)
		{
			int key = item.Key;
			List<VisionDetailMonsterItemData> value3 = item.Value;
			if (!onlyMonsterCostShowMaxLevel.HasValue || !(onlyMonsterCostShowMaxLevel < key))
			{
				VisionFetterMonsterData visionFetterMonsterData = new VisionFetterMonsterData();
				visionFetterMonsterData.Cost = key;
				visionFetterMonsterData.MonsterList = value3;
				list.Add(visionFetterMonsterData);
			}
		}
		list.Sort((VisionFetterMonsterData a, VisionFetterMonsterData b) => b.Cost - a.Cost);
		if (list.Count > 0)
		{
			MonsterLayout.RefreshByData(list);
		}
		int monsterFindCountByMonsterIdArray = PhantomBattleModel.Instance.GetMonsterFindCountByMonsterIdArray(monsterList.ToArray());
		LguiUtil.Instance.SetLocalTextNew(GetText(9), "Illustration_Progress_Iteration", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { monsterFindCountByMonsterIdArray, monsterList.Count }));
	}

	private void RefreshScrollView()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (PhantomFetterDataList == null)
		{
			Log.Instance.Info((ELogModule)61, (ELogAuthor)28, "没有羁绊幻象", default(ReadOnlySpan<(string, object)>));
			return;
		}
		PhantomFettersScrollView.DeselectCurrentGridProxy();
		PhantomFettersScrollView.ReloadData(PhantomFetterDataList);
		if (OutSizeSelectFetterGroupId == 0)
		{
			PhantomFettersScrollView.SelectGridProxy(0);
			PhantomFettersScrollView.RefreshGridProxy(0);
			RefreshRight(PhantomFetterDataList[0].PhantomFetterGroup.Value);
			return;
		}
		int gridIndex = 0;
		int count = PhantomFetterDataList.Count;
		for (int i = 0; i < count; i++)
		{
			PhantomFetterGroup value = PhantomFetterDataList[i].PhantomFetterGroup.Value;
			if (value.Id == OutSizeSelectFetterGroupId)
			{
				gridIndex = i;
				break;
			}
		}
		PhantomFettersScrollView.ScrollToGridIndex(gridIndex);
		PhantomFettersScrollView.SelectGridProxy(gridIndex);
		PhantomFettersScrollView.RefreshGridProxy(gridIndex);
	}

	public void SelectByFetterId(int id)
	{
		int num = PhantomFetterDataList.FindIndex((PhantomFetterItemData data) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			PhantomFetterGroup value = data.PhantomFetterGroup.Value;
			return value.Id == id;
		});
		if (num >= 0)
		{
			PhantomFettersScrollView.ScrollToGridIndex(num);
			PhantomFettersScrollView.SelectGridProxy(num);
		}
	}

	public void SetSelectRoleId(int roleId)
	{
		RoleId = roleId;
	}

	public void SetRecommendGroupIds(List<int> groupIds)
	{
		RecommendGroupIds = groupIds;
	}

	private void RefreshRight(PhantomFetterGroup itemData)
	{
		CurrentSelectGroupId = itemData.Id;
		RefreshName(itemData.FetterGroupName);
		RefreshInfo(itemData.FetterMap());
		RefreshConfigInfo(itemData.FetterGroupDesc);
		List<int> monsterList = new List<int>(PhantomBattleModel.Instance.GetFetterGroupMonsterIdArray(CurrentSelectGroupId));
		RefreshMonster(monsterList);
		((UUIScrollViewComponent)GetScrollViewWithScrollbar(13)).SetScrollProgress(0f);
	}

	private void RefreshName(string name)
	{
		GetText(2).ShowTextNew(name);
	}

	private void RefreshInfo(Dictionary<int, int> data)
	{
		List<VisionFetterDescData> list = new List<VisionFetterDescData>();
		foreach (KeyValuePair<int, int> datum in data)
		{
			int key = datum.Key;
			int value = datum.Value;
			VisionFetterDescData visionFetterDescData = new VisionFetterDescData();
			visionFetterDescData.Key = key;
			visionFetterDescData.Value = value;
			list.Add(visionFetterDescData);
		}
		Layout.RefreshByData(list, null, playGridAnim: true);
		if (LevelSequencePlayer?.GetCurrentSequence() == "Switch")
		{
			LevelSequencePlayer?.ReplaySequenceByKey("Switch");
			return;
		}
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
	}

	private void RefreshConfigInfo(string configInfo)
	{
		GetText(4).ShowTextNew(configInfo);
	}

	private void OnItemButtonClicked(PhantomFetterItemData itemData)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		PhantomFettersScrollView.DeselectCurrentGridProxy();
		int gridIndex = PhantomFetterDataList.IndexOf(itemData);
		if (PhantomFettersScrollView.IsGridDisplaying(gridIndex))
		{
			RefreshRight(itemData.PhantomFetterGroup.Value);
			PhantomFettersScrollView.SelectGridProxy(gridIndex);
			PhantomFettersScrollView.RefreshGridProxy(gridIndex);
		}
	}

	public int GetCurrentSelectGroupId()
	{
		return CurrentSelectGroupId;
	}

	protected override void OnBeforeDestroy()
	{
		PhantomBattleModel.Instance.CurrentSelectedFetter = null;
		if (UiSceneManager.Instance.HasVisionSkeletalHandle() && NeedProcessObserver)
		{
			UiModelBase uiModelBase = UiSceneManager.Instance.GetVisionSkeletalHandle()?.Model;
			if (uiModelBase != null)
			{
				UiModelUtil.Instance.SetVisible(uiModelBase, ObserverShowState);
			}
		}
		if (PhantomFettersScrollView != null)
		{
			PhantomFettersScrollView.ClearGridProxies();
			PhantomFettersScrollView = null;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapQuickNavigate;

public class WorldMapQuickNavigatePanel : WorldMapSecondaryUi
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public object[] parameters;

		public WorldMapQuickNavigatePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapQuickNavigatePanel worldMapQuickNavigatePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				}
				if (parameters.Length != 0 && parameters[0] is List<MarkItem> navigateMarkItems)
				{
					INavigateIconItemData[] navigateIconDataList = worldMapQuickNavigatePanel.GetNavigateIconDataList(navigateMarkItems);
					if (worldMapQuickNavigatePanel.IconLayout != null)
					{
						UniTask val2 = worldMapQuickNavigatePanel.IconLayout.RefreshByDataAsync(navigateIconDataList);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_00aa;
					}
				}
				goto end_IL_000e;
				IL_00aa:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapQuickNavigatePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapQuickNavigatePanel worldMapQuickNavigatePanel = _003C_003E4__this;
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
						goto IL_01d4;
					}
					if (worldMapQuickNavigatePanel.UiBgItem == null)
					{
						goto IL_011d;
					}
					val2 = worldMapQuickNavigatePanel.UiBgItem.CreateByResourceIdAsync("UiView_PopupR1", worldMapQuickNavigatePanel.ParentUiItem, worldMapQuickNavigatePanel.UsePool);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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
				UActorComponent componentByClass = worldMapQuickNavigatePanel.GetOriginalActor().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
				UUIItem item = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
				worldMapQuickNavigatePanel.UiBgItem.AttachItem(item, worldMapQuickNavigatePanel.GetRootItem());
				worldMapQuickNavigatePanel.UiBgItem.SetPopupViewBase();
				worldMapQuickNavigatePanel.UiBgItem.OverrideBackBtnCallBack(worldMapQuickNavigatePanel.Close);
				(worldMapQuickNavigatePanel.UiBgItem as PopupRightItemA).SetTitleLocalTxt("MapQuickChange_Text");
				(worldMapQuickNavigatePanel.UiBgItem as PopupRightItemA).SetTitleIcon("SP_IconMapChange");
				worldMapQuickNavigatePanel.AddChild(worldMapQuickNavigatePanel.UiBgItem);
				goto IL_011d;
				IL_01d4:
				val.GetResult();
				worldMapQuickNavigatePanel.IconLayout = new GenericLayout<NavigateIconItem, INavigateIconItemData>((UUILayoutBase)(object)worldMapQuickNavigatePanel.GetHorizontalLayout(6), () => new NavigateIconItem());
				goto end_IL_000e;
				IL_011d:
				UUILoopScrollViewComponent? loopScrollViewComponent = worldMapQuickNavigatePanel.GetLoopScrollViewComponent(3);
				AActor owner = ((UActorComponent)worldMapQuickNavigatePanel.GetItem(4)).GetOwner();
				worldMapQuickNavigatePanel.AreaLoopScrollView = new LoopScrollView<QuickNavigateLoopScrollAreaGridItem, QuickNavigateLoopScrollAreaGridItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), worldMapQuickNavigatePanel.OnGridProxyCreate);
				worldMapQuickNavigatePanel.DynamicScrollView = new DynamicScrollView<QuickNavigateDynamicScrollItem, QuickNavigateDynamicItem, QuickNavigateDynamicData>(worldMapQuickNavigatePanel.GetUIDynScrollViewComponent(0), worldMapQuickNavigatePanel.GetItem(1), new QuickNavigateDynamicItem(), worldMapQuickNavigatePanel.CreateItemFunc);
				val2 = worldMapQuickNavigatePanel.DynamicScrollView.Init();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_01d4;
				end_IL_000e:;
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

	private ISelectionInfo? SelectionInfo;

	protected UiSequencePlayer? SequencePlayer;

	private DynamicScrollView<QuickNavigateDynamicScrollItem, QuickNavigateDynamicItem, QuickNavigateDynamicData>? DynamicScrollView;

	private LoopScrollView<QuickNavigateLoopScrollAreaGridItem, QuickNavigateLoopScrollAreaGridItemData>? AreaLoopScrollView;

	private GenericLayout<NavigateIconItem, INavigateIconItemData>? IconLayout;

	private TimerHandle? RefreshTimerHandle;

	private bool IsRepeatSelectCountry;

	private WorldMapNavigateBundle NavigateBundle = new WorldMapNavigateBundle();

	public override string GetResourceId()
	{
		return "UiItem_MapChange";
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIDynScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
	}

	protected override PopupTypeRightItem GetPopupRightItem()
	{
		return new PopupRightItemA();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem rootItem = GetRootItem();
		SequencePlayer = new UiSequencePlayer(rootItem);
	}

	protected override void OnBeforeShow()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		EventSystem.Instance.Add(EEventName.WorldMapFirstNavigateSelect, (Delegate)new Action<QuickNavigateDynamicData>(OnFirstNavigateSelect));
		EventSystem.Instance.Add(EEventName.WorldMapSecondNavigateSelect, (Delegate)new Action<int>(OnSecondNavigateSelect));
		EventSystem.Instance.Add(EEventName.WorldMapBeforeChangeMap, (Action)OnBeforeChangeMap);
		EventSystem.Instance.Add(EEventName.WorldMapAfterChangeMap, (Action)OnAfterChangeMap);
		EventSystem.Instance.Add(EEventName.UpdateOnlinePlayersArea, (Action)OnUpdateOnlinePlayersArea);
		EventSystem.Instance.Add(EEventName.PlayerMarkItemChanged, (Action)OnPlayerMarkItemChanged);
		int num = TimeUtil.Instance.InverseMillisecond * 3;
		RefreshTimerHandle = TimerSystem.RealTimeInstance.Forever((TTimerAction)OnTimerRefresh, (float)num, 1f, (Stat)null, (string)null, true);
		OnTimerRefresh(0f);
	}

	protected override void OnAfterHide()
	{
		EventSystem.Instance.Remove(EEventName.WorldMapFirstNavigateSelect, (Delegate)new Action<QuickNavigateDynamicData>(OnFirstNavigateSelect));
		EventSystem.Instance.Remove(EEventName.WorldMapSecondNavigateSelect, (Delegate)new Action<int>(OnSecondNavigateSelect));
		EventSystem.Instance.Remove(EEventName.WorldMapBeforeChangeMap, (Action)OnBeforeChangeMap);
		EventSystem.Instance.Remove(EEventName.WorldMapAfterChangeMap, (Action)OnAfterChangeMap);
		EventSystem.Instance.Remove(EEventName.UpdateOnlinePlayersArea, (Action)OnUpdateOnlinePlayersArea);
		EventSystem.Instance.Remove(EEventName.PlayerMarkItemChanged, (Action)OnPlayerMarkItemChanged);
		ClearTimer();
	}

	private void SetupSelection()
	{
		if (SelectionInfo == null)
		{
			SelectionInfo = new SelectionInfo
			{
				FirstIndex = 0,
				SecondIndex = 0,
				CountryId = 0,
				ExpandCountry = true,
				StateId = 0,
				AreaId = 0
			};
			int worldMapLevelOneAreaId = MapUtil.GetWorldMapLevelOneAreaId();
			IWorldMapNavigate valueOrDefault = NavigateBundle.AreaMap.GetValueOrDefault(worldMapLevelOneAreaId);
			if (valueOrDefault != null)
			{
				SelectionInfo.CountryId = valueOrDefault.CountryId;
				SelectionInfo.StateId = valueOrDefault.StateId.GetValueOrDefault();
				SelectionInfo.AreaId = valueOrDefault.AreaId;
			}
		}
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] parameters)
	{
		if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			NavigateBundle = MapConfig.Instance.BuildRecallFilteredNavigateBundle(RecallQuestModel.Instance.GetCurrentRecallDungeonIdSet());
		}
		else
		{
			NavigateBundle = MapConfig.Instance.GetFullNavigateBundle();
		}
		SetupSelection();
		RefreshNavigateLayout(ERefreshNavigateType.All);
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__17))]
	protected override UniTask OnBeforeShowWorldMapSecondaryUiAsync(params object[] parameters)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parameters = parameters;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnCloseWorldMapSecondaryUi()
	{
		SelectionInfo = null;
	}

	protected override void OnBeforeDestroy()
	{
		AreaLoopScrollView?.ClearGridProxies();
		AreaLoopScrollView = null;
		DynamicScrollView?.ClearChildren();
		DynamicScrollView = null;
		IconLayout = null;
	}

	private QuickNavigateLoopScrollAreaGridItem OnGridProxyCreate()
	{
		return new QuickNavigateLoopScrollAreaGridItem();
	}

	private QuickNavigateDynamicScrollItem CreateItemFunc(QuickNavigateDynamicData data, UUIItem uiItem, int index)
	{
		return new QuickNavigateDynamicScrollItem();
	}

	private void RefreshNavigateLayout(ERefreshNavigateType refreshType)
	{
		if (refreshType == ERefreshNavigateType.All || refreshType == ERefreshNavigateType.StateOnly)
		{
			QuickNavigateDynamicData[] dynamicScrollViewDataList = GetDynamicScrollViewDataList(refreshType);
			DynamicScrollView.RefreshByData(dynamicScrollViewDataList);
		}
		if (refreshType == ERefreshNavigateType.StateAndAreaBoth)
		{
			QuickNavigateDynamicData[] dynamicScrollViewDataList2 = GetDynamicScrollViewDataList(refreshType);
			int num = 0;
			QuickNavigateDynamicScrollItem[] scrollItemItems = DynamicScrollView.GetScrollItemItems();
			for (int i = 0; i < scrollItemItems.Length; i++)
			{
				scrollItemItems[i].Update(dynamicScrollViewDataList2[num], num++);
			}
		}
		if (refreshType != ERefreshNavigateType.All && refreshType != ERefreshNavigateType.AreaOnly && refreshType != ERefreshNavigateType.StateAndAreaBoth)
		{
			return;
		}
		List<QuickNavigateLoopScrollAreaGridItemData> gridItemDataList = GetAreaGridItemDataList(refreshType);
		AreaLoopScrollView.RefreshByData(gridItemDataList, keepContentPosition: false, () =>
		{
			if (refreshType == ERefreshNavigateType.All)
			{
				int gridIndex = gridItemDataList.FindIndex((QuickNavigateLoopScrollAreaGridItemData item) => item.IsSelected);
				AreaLoopScrollView?.ScrollToGridIndex(gridIndex, playGridAnim: false);
			}
			else if (IsRepeatSelectCountry)
			{
				AreaLoopScrollView?.ScrollToGridIndex(0, playGridAnim: false);
				IsRepeatSelectCountry = false;
			}
		});
	}

	private QuickNavigateDynamicData[] GetDynamicScrollViewDataList(ERefreshNavigateType refreshType)
	{
		List<IWorldMapNavigateCountryData> countryList = NavigateBundle.CountryList;
		List<QuickNavigateDynamicData> list = new List<QuickNavigateDynamicData>();
		foreach (IWorldMapNavigateCountryData item in countryList)
		{
			int countryId = item.CountryId;
			IWorldMapNavigateCountry navigateCountry = item.NavigateCountry;
			QuickNavigateDynamicData quickNavigateDynamicData = new QuickNavigateDynamicData();
			quickNavigateDynamicData.ItemType = EQuickNavigateItemType.Country;
			quickNavigateDynamicData.CountryId = countryId;
			quickNavigateDynamicData.Index = list.Count;
			quickNavigateDynamicData.IsSelected = SelectionInfo.CountryId == countryId;
			quickNavigateDynamicData.RefreshType = refreshType;
			quickNavigateDynamicData.HasState = navigateCountry.StateMap != null;
			quickNavigateDynamicData.IsExpand = SelectionInfo.CountryId == countryId && SelectionInfo.ExpandCountry;
			list.Add(quickNavigateDynamicData);
			if (navigateCountry.StateMap != null)
			{
				foreach (IWorldMapNavigateState item2 in NoLinq.OrderByToList<IWorldMapNavigateState, int>((IEnumerable<IWorldMapNavigateState>)navigateCountry.StateMap.Values, (Func<IWorldMapNavigateState, int>)((IWorldMapNavigateState state) => state.SortIndex)))
				{
					if (SelectionInfo.CountryId == 0)
					{
						SelectionInfo.CountryId = countryId;
						SelectionInfo.ExpandCountry = true;
						SelectionInfo.StateId = item2.StateId;
						SelectionInfo.AreaId = item2.AreaNavigateList[0].AreaId;
						quickNavigateDynamicData.IsSelected = SelectionInfo.CountryId == countryId;
						quickNavigateDynamicData.IsExpand = true;
					}
					quickNavigateDynamicData.StateId = item2.StateId;
					bool flag = SelectionInfo.CountryId == countryId;
					bool expandCountry = SelectionInfo.ExpandCountry;
					if (flag & expandCountry)
					{
						SelectionInfo.FirstIndex = list.Count - 1;
						QuickNavigateDynamicData quickNavigateDynamicData2 = new QuickNavigateDynamicData();
						quickNavigateDynamicData2.ItemType = EQuickNavigateItemType.State;
						quickNavigateDynamicData2.CountryId = countryId;
						quickNavigateDynamicData2.StateId = item2.StateId;
						quickNavigateDynamicData2.Index = list.Count;
						quickNavigateDynamicData2.IsSelected = SelectionInfo.StateId == item2.StateId;
						quickNavigateDynamicData2.RefreshType = refreshType;
						list.Add(quickNavigateDynamicData2);
						if (SelectionInfo.StateId == item2.StateId)
						{
							SelectionInfo.FirstIndex = list.Count - 1;
						}
					}
				}
			}
			else if (SelectionInfo.CountryId == 0)
			{
				SelectionInfo.CountryId = countryId;
				SelectionInfo.ExpandCountry = false;
				SelectionInfo.StateId = 0;
				SelectionInfo.AreaId = navigateCountry.AreaNavigateList[0].AreaId;
				quickNavigateDynamicData.IsSelected = SelectionInfo.CountryId == countryId;
			}
		}
		return list.ToArray();
	}

	private List<QuickNavigateLoopScrollAreaGridItemData> GetAreaGridItemDataList(ERefreshNavigateType refreshType)
	{
		List<QuickNavigateLoopScrollAreaGridItemData> list = new List<QuickNavigateLoopScrollAreaGridItemData>();
		int countryId = SelectionInfo.CountryId;
		int stateId = SelectionInfo.StateId;
		IWorldMapNavigateCountry valueOrDefault = NavigateBundle.CountryMap.GetValueOrDefault(countryId);
		if (valueOrDefault == null)
		{
			return list;
		}
		List<IWorldMapNavigate> areaNavigateList = valueOrDefault.AreaNavigateList;
		if (valueOrDefault.StateMap != null)
		{
			areaNavigateList = valueOrDefault.StateMap.GetValueOrDefault(stateId).AreaNavigateList;
		}
		foreach (IWorldMapNavigate item in areaNavigateList)
		{
			QuickNavigateLoopScrollAreaGridItemData quickNavigateLoopScrollAreaGridItemData = new QuickNavigateLoopScrollAreaGridItemData();
			quickNavigateLoopScrollAreaGridItemData.AreaNavigateInfo = item;
			quickNavigateLoopScrollAreaGridItemData.Index = list.Count;
			quickNavigateLoopScrollAreaGridItemData.RefreshType = refreshType;
			list.Add(quickNavigateLoopScrollAreaGridItemData);
			if (SelectionInfo.AreaId == 0)
			{
				SelectionInfo.AreaId = item.AreaId;
			}
			if (SelectionInfo.AreaId == item.AreaId)
			{
				SelectionInfo.FirstIndex = list.Count - 1;
			}
			quickNavigateLoopScrollAreaGridItemData.IsSelected = SelectionInfo.AreaId == item.AreaId;
		}
		return list;
	}

	private void Select(ISelectionInfo selectInfo)
	{
		bool flag = NavigateBundle.CountryMap.GetValueOrDefault(selectInfo.CountryId)?.StateMap != null;
		bool flag2 = selectInfo.StateId != SelectionInfo?.StateId;
		bool flag3 = flag && selectInfo.ExpandCountry != SelectionInfo?.ExpandCountry;
		bool flag4 = selectInfo.CountryId != SelectionInfo?.CountryId;
		bool flag5 = flag3 | flag4;
		SelectionInfo = selectInfo;
		ERefreshNavigateType eRefreshNavigateType = ERefreshNavigateType.None;
		if (!flag2 && !flag5)
		{
			eRefreshNavigateType = ERefreshNavigateType.AreaOnly;
			RefreshNavigateLayout(eRefreshNavigateType);
			ExecuteSelection();
		}
		else if (flag2 && !flag5)
		{
			eRefreshNavigateType = ERefreshNavigateType.StateAndAreaBoth;
			RefreshNavigateLayout(eRefreshNavigateType);
			ExecuteSelection();
		}
		else if (flag4)
		{
			eRefreshNavigateType = ERefreshNavigateType.All;
			RefreshNavigateLayout(eRefreshNavigateType);
			ExecuteSelection();
		}
		else if (flag3)
		{
			eRefreshNavigateType = ERefreshNavigateType.StateOnly;
			RefreshNavigateLayout(eRefreshNavigateType);
		}
	}

	private void SelectCountry(int countryId, int index)
	{
		IWorldMapNavigateCountry valueOrDefault = NavigateBundle.CountryMap.GetValueOrDefault(countryId);
		bool expandCountry = !SelectionInfo.ExpandCountry;
		bool flag = countryId != SelectionInfo.CountryId;
		if (valueOrDefault.StateMap != null)
		{
			if (flag)
			{
				expandCountry = true;
			}
			IWorldMapNavigateState worldMapNavigateState = null;
			foreach (IWorldMapNavigateState value in valueOrDefault.StateMap.Values)
			{
				if (worldMapNavigateState == null || value.SortIndex < worldMapNavigateState.SortIndex)
				{
					worldMapNavigateState = value;
				}
			}
			IWorldMapNavigateState worldMapNavigateState2 = worldMapNavigateState;
			IWorldMapNavigate worldMapNavigate = worldMapNavigateState2.AreaNavigateList[0];
			IsRepeatSelectCountry = countryId == SelectionInfo?.CountryId;
			Select(new SelectionInfo
			{
				FirstIndex = index,
				SecondIndex = 0,
				CountryId = countryId,
				ExpandCountry = expandCountry,
				StateId = (IsRepeatSelectCountry ? SelectionInfo.StateId : worldMapNavigateState2.StateId),
				AreaId = worldMapNavigate.AreaId
			});
		}
		else
		{
			IsRepeatSelectCountry = countryId == SelectionInfo?.CountryId;
			Select(new SelectionInfo
			{
				FirstIndex = index,
				SecondIndex = 0,
				CountryId = countryId,
				ExpandCountry = false,
				StateId = 0,
				AreaId = valueOrDefault.AreaNavigateList[0].AreaId
			});
		}
		if (flag)
		{
			if (SequencePlayer.IsSequenceInPlaying("Switch"))
			{
				SequencePlayer.ReplaySequence("Switch");
			}
			else
			{
				SequencePlayer.PlaySequence("Switch");
			}
		}
	}

	private void SelectState(int stateId, int index)
	{
		bool flag = stateId != SelectionInfo.StateId;
		IWorldMapNavigateState valueOrDefault = NavigateBundle.CountryMap.GetValueOrDefault(SelectionInfo.CountryId).StateMap.GetValueOrDefault(stateId);
		Select(new SelectionInfo
		{
			FirstIndex = index,
			SecondIndex = 0,
			CountryId = SelectionInfo.CountryId,
			ExpandCountry = (SelectionInfo?.ExpandCountry ?? true),
			StateId = stateId,
			AreaId = valueOrDefault.AreaNavigateList[0].AreaId
		});
		if (flag)
		{
			if (SequencePlayer.IsSequenceInPlaying("Switch"))
			{
				SequencePlayer.ReplaySequence("Switch");
			}
			else
			{
				SequencePlayer.PlaySequence("Switch");
			}
		}
	}

	private void SelectArea(int areaId, int index)
	{
		Select(new SelectionInfo
		{
			FirstIndex = SelectionInfo.FirstIndex,
			SecondIndex = index,
			CountryId = SelectionInfo.CountryId,
			ExpandCountry = (SelectionInfo?.ExpandCountry ?? true),
			StateId = SelectionInfo.StateId,
			AreaId = areaId
		});
	}

	private void ExecuteSelection(bool closeView = false)
	{
		if (closeView)
		{
			Close();
		}
		IWorldMapNavigate valueOrDefault = NavigateBundle.AreaMap.GetValueOrDefault(SelectionInfo.AreaId);
		EventSystem.Instance.Emit(EEventName.WorldMapNavigate, new NavigateMark
		{
			MarkId = valueOrDefault.MarkId,
			MarkType = valueOrDefault.MarkType
		});
	}

	private void OnFirstNavigateSelect(QuickNavigateDynamicData navigateDynamicData)
	{
		if (navigateDynamicData.ItemType == EQuickNavigateItemType.Country)
		{
			SelectCountry(navigateDynamicData.CountryId, navigateDynamicData.Index);
		}
		else
		{
			SelectState(navigateDynamicData.StateId, navigateDynamicData.Index);
		}
	}

	private void OnSecondNavigateSelect(int gridIndex)
	{
		IWorldMapNavigate areaNavigateInfo = AreaLoopScrollView.TryGetCachedData(gridIndex).AreaNavigateInfo;
		SelectArea(areaNavigateInfo.AreaId, gridIndex);
	}

	private void OnBeforeChangeMap()
	{
		GetItem(5).SetUIActive(true);
	}

	private void OnAfterChangeMap()
	{
		GetItem(5).SetUIActive(false);
	}

	private void OnFocusPlayerClick(int id, MarkItem? markItem)
	{
		SelectionInfo = null;
		SetupSelection();
		RefreshNavigateLayout(ERefreshNavigateType.All);
		EventSystem.Instance.Emit(EEventName.WorldMapFocusPlayer);
	}

	private INavigateIconItemData[] GetNavigateIconDataList(List<MarkItem> navigateMarkItems)
	{
		ExploreProgressModel.Instance.ClearTrackTaskAreaId();
		List<INavigateIconItemData> list = new List<INavigateIconItemData>();
		foreach (MarkItem navigateMarkItem in navigateMarkItems)
		{
			switch (navigateMarkItem.MarkType)
			{
			case EMarkType.Quest:
				list.Add(new NavigateIconItemData
				{
					Id = 1,
					IconPath = navigateMarkItem.IconPath,
					ClickCallback = OnNavigateIconClick,
					MarkItem = navigateMarkItem
				});
				UpdateTrackTaskArea(navigateMarkItem);
				break;
			case EMarkType.OtherPlayers:
			{
				int num = (navigateMarkItem as PlayerMarkItem).PlayerIndex - 1;
				list.Add(new NavigateIconItemData
				{
					Id = 2 + num,
					IconId = WorldMapDefine.OnlinePlayerIconPathList2[num],
					ClickCallback = OnNavigateIconClick,
					MarkItem = navigateMarkItem
				});
				break;
			}
			}
		}
		list.Sort((INavigateIconItemData a, INavigateIconItemData b) => b.Id - a.Id);
		list.Add(new NavigateIconItemData
		{
			Id = 0,
			IconId = "SP_IconCommonPlayer",
			ClickCallback = OnFocusPlayerClick
		});
		return list.ToArray();
	}

	private void OnNavigateIconClick(int id, MarkItem? markItem = null)
	{
		UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
		EventSystem.Instance.Emit(EEventName.OnWorldMapTrackMarkItem, markItem.MarkType, markItem.MarkId);
	}

	private void UpdateTrackTaskArea(MarkItem markItem)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		TTrackTarget trackTarget = markItem.TrackTarget;
		if (!(trackTarget is TTrackTarget_Int))
		{
			return;
		}
		Nullable entityConfigByMapIdAndEntityId = MapConfig.Instance.GetEntityConfigByMapIdAndEntityId(markItem.MapId, ((TTrackTarget_Int)trackTarget).Value);
		int? num;
		if (!entityConfigByMapIdAndEntityId.HasValue)
		{
			num = null;
		}
		else
		{
			LevelEntityConfig valueOrDefault = entityConfigByMapIdAndEntityId.GetValueOrDefault();
			num = valueOrDefault.AreaId;
		}
		int? num2 = num;
		if (num2.HasValue && num2.Value != 0)
		{
			int levelOneAreaId = AreaConfig.Instance.GetLevelOneAreaId(num2.Value);
			if (levelOneAreaId > 0)
			{
				ExploreProgressModel.Instance.SetTrackTaskAreaId(levelOneAreaId, markItem.IconPath);
			}
		}
	}

	private void OnTimerRefresh(float delta)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (OnlineModel.Instance.GetIsTeamModel())
		{
			UniTaskExtensions.Forget(ExploreProgressController.Instance.QueryOnlinePlayersAreaAsyncRequest());
		}
	}

	private void ClearTimer()
	{
		if (TimerSystem.RealTimeInstance.Has(RefreshTimerHandle))
		{
			TimerSystem.RealTimeInstance.Remove(RefreshTimerHandle);
			RefreshTimerHandle = null;
		}
	}

	private void OnUpdateOnlinePlayersArea()
	{
		ERefreshNavigateType refreshType = ERefreshNavigateType.AreaOnly;
		RefreshNavigateLayout(refreshType);
	}

	private void OnPlayerMarkItemChanged()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		List<MarkItem> navigateMarkList = Map.GetNavigateMarkList();
		UniTaskExtensions.Forget(OnBeforeShowWorldMapSecondaryUiAsync(navigateMarkList));
	}
}

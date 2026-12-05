using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhantomInteractEditView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		ItemPanelVisionList,
		ScrollView,
		ItemPanelEmpty,
		ToggleGroupTopTab,
		ItemSort,
		ItemBtnConfirm,
		BtnSkin,
		ItemCaption,
		ItemVisionEditTip,
		TogTabCostAll,
		TogTabCost1,
		TogTabCost3,
		TogTabCost4,
		ItemTemplateTitle,
		ItemTemplateGrid,
		ItemEquipBtnGroup,
		ItemGridContent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomInteractEditView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomInteractEditView phantomInteractEditView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0151;
				}
				if (phantomInteractEditView.OpenParam is PhantomInteractEditViewParam)
				{
					phantomInteractEditView.VisionList = new PhantomInteractListPanel(useLongPress: false);
					List<UniTask> list = new List<UniTask>();
					UUIItem item = phantomInteractEditView.GetItem(0);
					UniTask item2 = phantomInteractEditView.VisionList.CreateByActorAsync(((UActorComponent)item).GetOwner());
					list.Add(item2);
					phantomInteractEditView.DetailPanelGroup = new PhantomInteractDetailPanelGroup();
					UniTask item3 = phantomInteractEditView.DetailPanelGroup.CreateWithParent(phantomInteractEditView.GetItem(8));
					list.Add(item3);
					phantomInteractEditView.BtnConfirm = new ButtonItem(phantomInteractEditView.GetItem(5));
					phantomInteractEditView.BtnConfirm.SetFunction(phantomInteractEditView.ConfirmEquipHandler);
					phantomInteractEditView.MultiTemplateScrollView = new MultiTemplateScrollView(phantomInteractEditView.GetMultiTemplateScrollViewComponent(1));
					phantomInteractEditView.FilterDropDown = new CommonDropDown<int, EFilterIsSpecialOption>(phantomInteractEditView.GetItem(4), phantomInteractEditView.CreateDropDownItem, phantomInteractEditView.CreateTitleItem);
					list.Add(phantomInteractEditView.FilterDropDown.Init());
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_0151;
				}
				goto end_IL_000e;
				IL_0151:
				val.GetResult();
				phantomInteractEditView.VisionList.OnClickCb = phantomInteractEditView.OnListItemClick;
				phantomInteractEditView.VisionList?.SetUiActive(visibility: true);
				UUIItem? item4 = phantomInteractEditView.GetItem(2);
				if (item4 != null)
				{
					item4.SetUIActive(false);
				}
				UUIItem? item5 = phantomInteractEditView.GetItem(14);
				if (item5 != null)
				{
					item5.SetUIActive(false);
				}
				UUIItem? item6 = phantomInteractEditView.GetItem(13);
				if (item6 != null)
				{
					item6.SetUIActive(false);
				}
				phantomInteractEditView.SeqPlayer = new LevelSequencePlayer(phantomInteractEditView.RootItem);
				List<UUIItem> list2 = new List<UUIItem>();
				ICostToggleInfo[] allCostToggleInfo = phantomInteractEditView.allCostToggleInfo;
				foreach (ICostToggleInfo costToggleInfo in allCostToggleInfo)
				{
					list2.Add(phantomInteractEditView.GetItem(costToggleInfo.Component));
				}
				phantomInteractEditView.CostTabComponent = new StaticTabComponent<CostTabItem>(phantomInteractEditView.TabItemProxyCreate, phantomInteractEditView.ToggleCallBack);
				phantomInteractEditView.CostTabComponent.Init(list2);
				phantomInteractEditView.CostTabComponent.SelectToggleByIndex(0, bIgnored: true);
				phantomInteractEditView.LocalLog("PhantomInteractEditView OnBeforeStartAsync finished", default(ReadOnlySpan<(string, object)>));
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

	private ICostToggleInfo[] allCostToggleInfo = new ICostToggleInfo[4]
	{
		new CostToggleInfo
		{
			Component = 9,
			CostValue = -1
		},
		new CostToggleInfo
		{
			Component = 10,
			CostValue = 1
		},
		new CostToggleInfo
		{
			Component = 11,
			CostValue = 3
		},
		new CostToggleInfo
		{
			Component = 12,
			CostValue = 4
		}
	};

	private EFilterIsSpecialOption[] allFilterOption = new EFilterIsSpecialOption[3]
	{
		EFilterIsSpecialOption.All,
		EFilterIsSpecialOption.Special,
		EFilterIsSpecialOption.NonSpecial
	};

	private const string CAPTION_ICON_ID = "/Game/Aki/UI/UIResources/Common/Atlas/SkillIcon/SkillIconNor/SP_IconT29.SP_IconT29";

	private const string CAPTION_TITLE_ID = "ExploreTools_1007_Name";

	private const int CAPTION_HELP_ID = 473;

	private const int GRID_FOCUS_CLAMP_TO_TITLE_RANGE = 3;

	private PopupCaptionItem? CaptionPanel;

	private PhantomInteractListPanel? VisionList;

	private PhantomInteractDetailPanelGroup? DetailPanelGroup;

	private ButtonItem? BtnConfirm;

	private MultiTemplateScrollView? MultiTemplateScrollView;

	private StaticTabComponent<CostTabItem>? CostTabComponent;

	private List<IMultiTemplateGridData> RightScrollDataList = new List<IMultiTemplateGridData>();

	private CommonDropDown<int, EFilterIsSpecialOption>? FilterDropDown;

	private LevelSequencePlayer? SeqPlayer;

	private int CurrentDetailMonsterId;

	private readonly List<PhantomGridGridTemplateData> GridTemplateDataList = new List<PhantomGridGridTemplateData>();

	private readonly List<PhantomGridRowTitleTemplateData> TitleTemplateDataList = new List<PhantomGridRowTitleTemplateData>();

	private readonly List<int> TitleTemplatePositionList = new List<int>();

	private int CurrentSelectGridId;

	private bool ViewStarted;

	private readonly Dictionary<int, int> DisabledEntityHandles = new Dictionary<int, int>();

	private void LocalLog(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIMultiTemplateScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem))
		};
		ICostToggleInfo[] array = allCostToggleInfo;
		foreach (ICostToggleInfo costToggleInfo in array)
		{
			ComponentRegisterInfos.Add((costToggleInfo.Component, typeof(UUIItem)));
		}
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action(OnMoveNextSkinClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__26))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnDestroy()
	{
		SeqPlayer?.Clear();
		SeqPlayer = null;
	}

	protected override void OnBeforeShow()
	{
		SetOtherTeamEntitiesEnable(isEnable: false);
	}

	protected override void OnAfterHide()
	{
		DetailPanelGroup?.RefreshDetailPanel(isShow: false);
		SetOtherTeamEntitiesEnable(isEnable: true);
	}

	private void InitDropDown()
	{
		FilterDropDown.SetOnSelectCall(OnDropDownSelectCall);
		FilterDropDown.SetShowType(ECommonDropDownShowType.Up);
		FilterDropDown.InitScroll(allFilterOption, GetDropDownTextId);
	}

	private int GetDropDownTextId(EFilterIsSpecialOption data)
	{
		return (int)data;
	}

	private void OnDropDownSelectCall(int index, EFilterIsSpecialOption data)
	{
		PhantomInteractEditViewModel editViewModel = PhantomInteractModel.Instance.EditViewModel;
		RefreshRightScrollViewGrid(-1);
		editViewModel.SetFilterIsSpecial(data);
		if (ViewStarted)
		{
			editViewModel.RefreshFilterGridViewData();
		}
		Refresh();
		RefreshRightScrollData();
		RefreshRightScrollView(null, playAnim: true);
	}

	protected override void OnStart()
	{
		if (OpenParam is PhantomInteractEditViewParam phantomInteractEditViewParam)
		{
			PhantomInteractEditViewModel editViewModel = PhantomInteractModel.Instance.EditViewModel;
			CaptionPanel = new PopupCaptionItem(GetItem(7));
			CaptionPanel.SetCloseCallBack(() =>
			{
				CloseMe();
			});
			CaptionPanel.SetTitleByTextIdAndArgNew("ExploreTools_1007_Name");
			CaptionPanel.SetTitleIcon("/Game/Aki/UI/UIResources/Common/Atlas/SkillIcon/SkillIconNor/SP_IconT29.SP_IconT29");
			CaptionPanel.SetHelpCallBack(() =>
			{
				HelpController.Instance.OpenHelpById(473);
			});
			InitDropDown();
			VisionList?.Refresh(new List<IPhantomInteractItemData>(phantomInteractEditViewParam.InfoData.EquippedVisionData), showIndex: true);
			RefreshRightScrollData();
			int value = editViewModel.FindGridIndexInMultiTemplate(editViewModel.SelectedItemData?.MonsterId ?? 0);
			RefreshRightScrollView(value);
			Refresh();
			if (phantomInteractEditViewParam.FromSummonView)
			{
				SeqPlayer?.PlayLevelSequenceByName("Start01");
			}
			else
			{
				SeqPlayer?.PlayLevelSequenceByName("Start02");
			}
			ViewStarted = true;
		}
	}

	protected override void OnAddEventListener()
	{
		if (!EventSystem.Instance.HasWithTarget<HitInformation, HitContext>(SceneTeam.Local, EEventName.CharBeHitLocal, OnCharBeHit))
		{
			EventSystem.Instance.AddWithTarget(SceneTeam.Local, EEventName.CharBeHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnCharBeHit));
		}
	}

	protected override void OnRemoveEventListener()
	{
		RemoveCharBeHitListener();
	}

	private CostTabItem TabItemProxyCreate(UUIItem uiItem, int index)
	{
		CostTabItem costTabItem = new CostTabItem(uiItem);
		costTabItem.Init();
		return costTabItem;
	}

	private void ToggleCallBack(int index)
	{
		PhantomInteractEditViewModel editViewModel = PhantomInteractModel.Instance.EditViewModel;
		int costValue = allCostToggleInfo[index].CostValue;
		RefreshRightScrollViewGrid(-1);
		editViewModel.SetFilterCost(costValue);
		if (ViewStarted)
		{
			editViewModel.RefreshFilterGridViewData();
		}
		Refresh();
		RefreshRightScrollData();
		RefreshRightScrollView(null, playAnim: true);
	}

	private void ConfirmEquipHandler(int _)
	{
		PhantomInteractEditViewModel editViewModel = PhantomInteractModel.Instance.EditViewModel;
		int num = editViewModel.SelectedItemData?.MonsterId ?? 0;
		editViewModel.ConfirmEquipHandler();
		Refresh();
		int num2 = editViewModel.FindGridIndexInMultiTemplate(editViewModel.SelectedGridData?.MonsterId ?? 0);
		if (num2 >= 0)
		{
			RefreshRightScrollViewGrid(num2);
		}
		if (num > 0)
		{
			int num3 = editViewModel.FindGridIndexInMultiTemplate(num);
			if (num3 >= 0)
			{
				RefreshRightScrollViewGrid(num3);
			}
		}
	}

	private void ReplaceRecommendHandler()
	{
		PhantomInteractEditViewModel viewModel = PhantomInteractModel.Instance.EditViewModel;
		viewModel.SetEquipRecommendCallback(() =>
		{
			Refresh();
			int num = viewModel.GetFilteredRecommendedIdList()?.Count ?? 0;
			for (int i = 0; i < num; i++)
			{
				int gridIndex = i + 1;
				RefreshRightScrollViewGrid(gridIndex);
			}
			RefreshRightScrollView(-1);
		});
		viewModel.EquipRecommendHandler();
	}

	private void OnListItemClick(IPhantomInteractItemData itemData)
	{
		PhantomInteractEditViewModel editViewModel = PhantomInteractModel.Instance.EditViewModel;
		bool flag = itemData.ItemIndex != (editViewModel.SelectedItemData?.ItemIndex ?? (-1));
		int monsterId = itemData.MonsterId;
		if (flag && monsterId > 0)
		{
			int num = editViewModel.FindGridIndexInMultiTemplate(itemData.MonsterId);
			if (num < 0)
			{
				StaticTabComponent<CostTabItem>? costTabComponent = CostTabComponent;
				bool num2 = costTabComponent == null || costTabComponent.GetSelectedIndex() != 0;
				CommonDropDown<int, EFilterIsSpecialOption>? filterDropDown = FilterDropDown;
				bool flag2 = filterDropDown == null || filterDropDown.GetSelectedIndex() != 0;
				if (num2)
				{
					CostTabComponent?.SelectToggleByIndex(0, bIgnored: true);
				}
				if (flag2)
				{
					FilterDropDown?.SetSelectedIndex(0);
				}
				if (num2 | flag2)
				{
					num = editViewModel.FindGridIndexInMultiTemplate(itemData.MonsterId);
				}
			}
			RefreshRightScrollView((num >= 0) ? num : 0, playAnim: true);
		}
		editViewModel.SelectItem(itemData.ItemIndex);
		Refresh();
	}

	private void OnMoveNextSkinClick()
	{
		PhantomInteractEditViewModel editViewModel = PhantomInteractModel.Instance.EditViewModel;
		editViewModel.MoveNextSkinHandler();
		Refresh();
		int num = editViewModel.FindGridIndexInMultiTemplate(editViewModel.SelectedGridData?.MonsterId ?? 0);
		if (num >= 0)
		{
			RefreshRightScrollViewGrid(num);
		}
	}

	public void Refresh()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		PhantomInteractInfoData interactInfoData = PhantomInteractModel.Instance.InteractInfoData;
		PhantomInteractEditViewModel editViewModel = PhantomInteractModel.Instance.EditViewModel;
		ApplyBtnState(editViewModel.BtnState, editViewModel.BtnAvailable);
		VisionList?.Refresh(new List<IPhantomInteractItemData>(interactInfoData.EquippedVisionData), showIndex: true);
		IPhantomInteractItemData selectedItemData = editViewModel.SelectedItemData;
		if (selectedItemData != null)
		{
			VisionList.SetSelectedItem(selectedItemData.ItemIndex);
		}
		PhantomInteractEditGridViewModel? selectedGridData = editViewModel.SelectedGridData;
		bool flag = selectedGridData?.IsUnlocked ?? false;
		bool flag2 = editViewModel.SelectedGridData?.HasSkin ?? false;
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag2 & flag);
		}
		int num = selectedGridData?.MonsterId ?? 0;
		if (CurrentDetailMonsterId != num)
		{
			CurrentDetailMonsterId = num;
		}
		int newId = editViewModel.SelectedGridData?.MonsterId ?? 0;
		RefreshSelectGridId(newId);
		DetailPanelGroup?.RefreshDetailPanel(editViewModel.ShowDetail, editViewModel.DetailViewModel);
	}

	private void RefreshSelectGridId(int newId)
	{
		if (newId != CurrentSelectGridId)
		{
			PhantomInteractEditViewModel editViewModel = PhantomInteractModel.Instance.EditViewModel;
			int gridIndex = editViewModel.FindGridIndexInMultiTemplate(CurrentSelectGridId);
			RefreshRightScrollViewGrid(gridIndex);
			int gridIndex2 = editViewModel.FindGridIndexInMultiTemplate(newId);
			RefreshRightScrollViewGrid(gridIndex2);
			CurrentSelectGridId = newId;
		}
	}

	private void ApplyBtnState(EPhantomInteractEditBtnState state, bool enableClick)
	{
		bool flag = state == EPhantomInteractEditBtnState.Invisible;
		BtnConfirm?.SetUiActive(!flag);
		SetConfirmBtnText(state);
		BtnConfirm?.SetEnableClick(enableClick);
	}

	private void SetConfirmBtnText(EPhantomInteractEditBtnState state)
	{
		string text = null;
		text = state switch
		{
			EPhantomInteractEditBtnState.Equip => "Text_PhantomPutOn_Text", 
			EPhantomInteractEditBtnState.UnEquip => "Text_PhantomTakeOff_Text", 
			EPhantomInteractEditBtnState.Swap => "Text_PhantomReplace_Text", 
			_ => null, 
		};
		if (text != null)
		{
			BtnConfirm?.SetLocalTextNew(text);
		}
	}

	private PhantomInteractDropDownItem CreateDropDownItem(UUIItem uiItem, EFilterIsSpecialOption data)
	{
		return new PhantomInteractDropDownItem(uiItem);
	}

	private PhantomInteractDropDownTitleItem CreateTitleItem(UUIItem uiItem)
	{
		return new PhantomInteractDropDownTitleItem(uiItem);
	}

	private void RefreshRightScrollData()
	{
		RightScrollDataList = new List<IMultiTemplateGridData>();
		TitleTemplatePositionList.Clear();
		int num = 0;
		int num2 = 0;
		PhantomInteractEditViewModel editViewModel = PhantomInteractModel.Instance.EditViewModel;
		foreach (IPhantomGridListData gridsData in editViewModel.GridsDataList)
		{
			if (gridsData.TitleType != EGridTitleType.Hide)
			{
				PhantomGridRowTitleTemplateData titleTemplateData = GetTitleTemplateData(num2++);
				titleTemplateData.Data = (int)gridsData.TitleType;
				titleTemplateData.ClickRecommendBtnCb = ReplaceRecommendHandler;
				TitleTemplatePositionList.Add(RightScrollDataList.Count);
				RightScrollDataList.Add(titleTemplateData);
			}
			foreach (int monsterId in gridsData.MonsterIds)
			{
				PhantomInteractEditGridViewModel phantomInteractEditGridViewModel = null;
				if (editViewModel.GridViewModelMap.TryGetValue(monsterId, out PhantomInteractEditGridViewModel value))
				{
					phantomInteractEditGridViewModel = value;
				}
				if (phantomInteractEditGridViewModel != null)
				{
					PhantomGridGridTemplateData gridTemplateData = GetGridTemplateData(num++);
					gridTemplateData.Data = phantomInteractEditGridViewModel;
					gridTemplateData.OnClickCb = OnClickGridItem;
					phantomInteractEditGridViewModel.GridIndex = RightScrollDataList.Count;
					RightScrollDataList.Add(gridTemplateData);
				}
			}
		}
	}

	private PhantomGridGridTemplateData GetGridTemplateData(int index)
	{
		for (int num = index - GridTemplateDataList.Count; num >= 0; num--)
		{
			PhantomGridGridTemplateData item = new PhantomGridGridTemplateData();
			GridTemplateDataList.Add(item);
		}
		return GridTemplateDataList[index];
	}

	private PhantomGridRowTitleTemplateData GetTitleTemplateData(int index)
	{
		for (int num = index - TitleTemplateDataList.Count; num >= 0; num--)
		{
			PhantomGridRowTitleTemplateData item = new PhantomGridRowTitleTemplateData();
			TitleTemplateDataList.Add(item);
		}
		return TitleTemplateDataList[index];
	}

	private void RefreshRightScrollView(int? focusIndex = null, bool playAnim = false)
	{
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(RightScrollDataList);
		int num = focusIndex.GetValueOrDefault();
		foreach (int titleTemplatePosition in TitleTemplatePositionList)
		{
			if (num > titleTemplatePosition && num <= titleTemplatePosition + 3)
			{
				num = titleTemplatePosition;
				break;
			}
		}
		multiTemplateScrollViewRefreshContext.ScrollToGridIndex = num;
		multiTemplateScrollViewRefreshContext.GridAnimName = "Start";
		multiTemplateScrollViewRefreshContext.PlayGridAnim = playAnim;
		MultiTemplateScrollView?.RefreshByData(multiTemplateScrollViewRefreshContext);
		bool uIActive = RightScrollDataList.Count <= 0;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshRightScrollViewGrid(int gridIndex)
	{
		if (gridIndex >= 0 && gridIndex < RightScrollDataList.Count)
		{
			IMultiTemplateGridData multiTemplateGridData = RightScrollDataList[gridIndex];
			ISyncGridProxy syncGridProxy = MultiTemplateScrollView?.GetProxyByGridIndex(gridIndex);
			if (multiTemplateGridData is PhantomGridGridTemplateData phantomGridGridTemplateData)
			{
				syncGridProxy?.Refresh(phantomGridGridTemplateData.Data);
			}
		}
	}

	private void OnClickGridItem(IPhantomInteractGridViewModel data, int gridIndex)
	{
		PhantomInteractModel.Instance.EditViewModel.SelectGrid(data.MonsterId);
		Refresh();
	}

	private void OnCharBeHit(HitInformation hitData, HitContext hitContext)
	{
		RemoveCharBeHitListener();
		UiManager.Instance.ResetToBattleView();
	}

	private void RemoveCharBeHitListener()
	{
		if (EventSystem.Instance.HasWithTarget<HitInformation, HitContext>(SceneTeam.Local, EEventName.CharBeHitLocal, OnCharBeHit))
		{
			EventSystem.Instance.RemoveWithTarget(SceneTeam.Local, EEventName.CharBeHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnCharBeHit));
		}
	}

	private void SetOtherTeamEntitiesEnable(bool isEnable)
	{
		foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities())
		{
			Entity entity = (Entity)(object)teamEntity.Entity;
			if (!entity || entity.GetComponent<CharacterActorComponent>().IsAutonomousProxy)
			{
				continue;
			}
			if (isEnable)
			{
				if (DisabledEntityHandles.TryGetValue(((ObjectBase)entity).Id, out var value))
				{
					entity.Enable(value, "PhantomInteractEditView_Show");
					DisabledEntityHandles.Remove(((ObjectBase)entity).Id);
				}
			}
			else
			{
				int value2 = entity.Disable("PhantomInteractEditView_Show");
				DisabledEntityHandles[((ObjectBase)entity).Id] = value2;
			}
		}
		if (isEnable)
		{
			DisabledEntityHandles.Clear();
		}
	}
}

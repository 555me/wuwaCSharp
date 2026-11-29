using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Roulette.View.Components;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roulette.View;

public class RouletteAssemblyView : UiTickViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RouletteAssemblyView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_032f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_033c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_0319: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RouletteAssemblyView CS_0024_003C_003E8__locals48 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				List<ERouletteType> typeList;
				int[] array;
				switch (num)
				{
				default:
				{
					CS_0024_003C_003E8__locals48.RouletteUiItem = CS_0024_003C_003E8__locals48.GetItem(1);
					CS_0024_003C_003E8__locals48.ButtonSwitch = new ButtonItem(CS_0024_003C_003E8__locals48.GetItem(7));
					CS_0024_003C_003E8__locals48.ButtonSwitch.SetFunction(CS_0024_003C_003E8__locals48.SelectedItem);
					CS_0024_003C_003E8__locals48.ButtonSwitch.SetActive(visibility: false);
					CS_0024_003C_003E8__locals48.ButtonPhantomEdit = new ButtonItem(CS_0024_003C_003E8__locals48.GetItem(16));
					CS_0024_003C_003E8__locals48.ButtonPhantomEdit.SetFunction(CS_0024_003C_003E8__locals48.OnPhantomEditClicked);
					CS_0024_003C_003E8__locals48.ButtonPhantomEdit.SetActive(visibility: false);
					CS_0024_003C_003E8__locals48.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals48.GetItem(0));
					CS_0024_003C_003E8__locals48.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals48.CloseSelf);
					CS_0024_003C_003E8__locals48.ToggleLeft = CS_0024_003C_003E8__locals48.GetExtendToggle(3);
					CS_0024_003C_003E8__locals48.ToggleLeft.CanExecuteChange.Bind((Func<bool>)(() =>
					{
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						return CS_0024_003C_003E8__locals48.CanTabToggleChanged(CS_0024_003C_003E8__locals48.ToggleLeft.ToggleState, InventoryDefine.EItemType.Common);
					}));
					CS_0024_003C_003E8__locals48.ToggleRight = CS_0024_003C_003E8__locals48.GetExtendToggle(4);
					CS_0024_003C_003E8__locals48.ToggleRight.CanExecuteChange.Bind((Func<bool>)(() =>
					{
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						return CS_0024_003C_003E8__locals48.CanTabToggleChanged(CS_0024_003C_003E8__locals48.ToggleRight.ToggleState, InventoryDefine.EItemType.SpecialItem);
					}));
					CS_0024_003C_003E8__locals48.GetItem(9).SetUIActive(false);
					CS_0024_003C_003E8__locals48.SortEntrance = new SortEntrance<AssemblyGridData>(CS_0024_003C_003E8__locals48.GetItem(10), CS_0024_003C_003E8__locals48.OnItemFilterSortRefresh);
					CS_0024_003C_003E8__locals48.SortEntrance.SetActive(visibility: false);
					CS_0024_003C_003E8__locals48.InitScrollView();
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals48.AssemblyTips = new RouletteAssemblyTips();
					list.Add(CS_0024_003C_003E8__locals48.AssemblyTips.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals48.GetItem(8)).GetOwner()));
					CS_0024_003C_003E8__locals48.TabItem = new RouletteAssemblyTabItem();
					CS_0024_003C_003E8__locals48.TabItem.ToggleCallBack = CS_0024_003C_003E8__locals48.OnRouletteTypeSwitch;
					list.Add(CS_0024_003C_003E8__locals48.TabItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals48.GetItem(15)).GetOwner()));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_021e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_021e;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02ad;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_02ad:
					val.GetResult();
					typeList = CS_0024_003C_003E8__locals48.ViewProxy.TypeList;
					array = new int[typeList.Count];
					for (int num2 = 0; num2 < typeList.Count; num2++)
					{
						array[num2] = (int)typeList[num2];
					}
					val2 = CS_0024_003C_003E8__locals48.TabItem.Refresh(array);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__30>(ref val, ref this);
						return;
					}
					break;
					IL_021e:
					val.GetResult();
					CS_0024_003C_003E8__locals48.AssemblyTips.SetActive(visibility: false);
					CS_0024_003C_003E8__locals48.RootActor.OnSequencePlayEvent.Bind((Action<string, string>)CS_0024_003C_003E8__locals48.OnTipsSequenceEvent);
					val2 = CS_0024_003C_003E8__locals48.ViewProxy.OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_02ad;
				}
				val.GetResult();
				if (CS_0024_003C_003E8__locals48.ViewProxy.CurrentRouletteType == ERouletteType.Mecha)
				{
					CS_0024_003C_003E8__locals48.EquipItemType = InventoryDefine.EItemType.SpecialItem;
				}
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

	private RouletteAssemblyViewProxy ViewProxy;

	private RouletteInputBase? InputManager;

	private LoopScrollView<RouletteAssemblyGridItem, AssemblyGridData>? ItemAssemblyGridScrollView;

	private LoopScrollView<RouletteAssemblyGridItem, AssemblyGridData>? GeneralAssemblyGridScrollView;

	private InventoryDefine.EItemType EquipItemType = InventoryDefine.EItemType.Common;

	protected UUIExtendToggle? ToggleLeft;

	protected UUIExtendToggle? ToggleRight;

	private RouletteData? CurrentSelectOnGridData;

	private AssemblyGridData? CurrentSelectOnAssemblyData;

	private EAssemblyState ViewAssemblyState;

	private ButtonItem? ButtonSwitch;

	private PopupCaptionItem? CaptionItem;

	private RouletteAssemblyTips? AssemblyTips;

	private SortEntrance<AssemblyGridData>? SortEntrance;

	private bool IsFirstShow = true;

	private RouletteAssemblyTabItem? TabItem;

	public UUIItem? RouletteUiItem;

	private ButtonItem? ButtonPhantomEdit;

	private const string RouletteTypeSwitchSequenceName = "Switch01";

	private const string RouletteTypeSwitchEventName = "Sequence_Switch01";

	private const string TipsSwitchSequenceName = "Switch02";

	private const string TipsSwitchEventName = "Sequence_Switch02";

	private bool IsFirstFreshTip = true;

	protected int SelectAssemblyGridIndex;

	protected bool TempKeepSelect;

	private int? TempKeepSelectId;

	private RouletteComponentAssembly RouletteComponent => ViewProxy.GetRouletteComponent();

	private EAssemblyState AssemblyState
	{
		get
		{
			return ViewAssemblyState;
		}
		set
		{
			ViewAssemblyState = value;
			switch (value)
			{
			case EAssemblyState.RouletteGridChoose:
				RouletteComponent.SetTipsActive(bActive: true);
				if (Info.Instance.IsInTouch())
				{
					RouletteComponent.RefreshTipsByText("Text_ExploreToolsChooseMobile_Text");
					RouletteComponent.SetNameVisible(bVisible: false);
					RouletteComponent.SetRingVisible(bVisible: false);
				}
				else if (Info.Instance.IsInGamepad())
				{
					RouletteComponent.RefreshTipsByText("Text_ExploreToolsChoosePC_Text");
					RouletteComponent.SetRingVisible(bVisible: true);
				}
				else if (Info.Instance.IsInKeyBoard())
				{
					RouletteComponent.RefreshTipsByText("Text_ExploreToolsChoosePC_Text");
					RouletteComponent.SetRingVisible(bVisible: false);
				}
				InputManager.ActivateInput(isOn: true);
				break;
			case EAssemblyState.ScrollViewChoose:
				RouletteComponent.SetTipsActive(bActive: false);
				RouletteComponent.SetRingVisible(bVisible: false);
				if (Info.Instance.IsInTouch())
				{
					RouletteComponent.SetNameVisible(bVisible: true);
				}
				InputManager.ActivateInput(isOn: false);
				RefreshTabToggle();
				RefreshScrollView();
				RefreshSwitchButton();
				break;
			}
		}
	}

	public RouletteAssemblyView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		if (OpenParam == null)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)38, "[Roulette] 装配界面打开时未获取到参数", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ViewProxy = (RouletteAssemblyViewProxy)OpenParam;
		}
		ViewProxy.RegisterView(this);
		int num = 20;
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
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(OnToggleLeftClicked));
		num++;
		span2[num] = (4, new Action<EToggleState>(OnToggleRightClicked));
		num++;
		span2[num] = (11, new Action<EToggleState>(OnToggleConfigClicked));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, InputControllerMainTypeChange);
		EventSystem.Instance.Add<RouletteData>(EEventName.OnRouletteItemSelect, OnRouletteButtonClicked);
		EventSystem.Instance.Add(EEventName.OnRouletteSaveDataChange, (Action)OnSaveDataChange);
		EventSystem.Instance.Add(EEventName.OnRouletteItemUnlock, (Action)OnButtonSwitch);
		EventSystem.Instance.Add(EEventName.RouletteNavigationComponentEmit, (Action)OnRouletteNavigationComponentEmit);
		EventSystem.Instance.Add(EEventName.OnRouletteOwnedVehiclesChanged, (Action)OnOwnedVehiclesChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(InputControllerMainTypeChange));
		EventSystem.Instance.Remove(EEventName.OnRouletteItemSelect, (Delegate)new Action<RouletteData>(OnRouletteButtonClicked));
		EventSystem.Instance.Remove(EEventName.OnRouletteSaveDataChange, (Action)OnSaveDataChange);
		EventSystem.Instance.Remove(EEventName.OnRouletteItemUnlock, (Action)OnButtonSwitch);
		EventSystem.Instance.Remove(EEventName.RouletteNavigationComponentEmit, (Action)OnRouletteNavigationComponentEmit);
		EventSystem.Instance.Remove(EEventName.OnRouletteOwnedVehiclesChanged, (Action)OnOwnedVehiclesChanged);
	}

	private void OnOwnedVehiclesChanged()
	{
		ViewProxy.AssemblyGridDataMap = ViewProxy.CurrentRouletteDataList.CreateAssemblyGridData();
		if (CurrentSelectOnGridData != null)
		{
			RefreshScrollView(keepSelect: true);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__30))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitRouletteInputManager();
		ViewProxy.Start();
	}

	protected override void OnBeforeDestroy()
	{
		SetExploreSkill();
		RouletteModel.Instance.SaveNewItemList();
		if (InputManager != null)
		{
			InputManager.Destroy();
			InputManager = null;
		}
		CurrentSelectOnGridData = null;
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		AssemblyTips.Destroy();
		ButtonSwitch.Destroy();
		CaptionItem.Destroy();
		SortEntrance.Destroy();
		ToggleLeft = null;
		ToggleRight = null;
		ViewProxy.Destroy();
	}

	protected override void OnBeforeShow()
	{
		if (IsFirstShow)
		{
			TabItem.SelectTab((int)ViewProxy.CurrentRouletteType);
			IsFirstShow = false;
		}
		else
		{
			ViewProxy.AssemblyGridDataMap = ViewProxy.CurrentRouletteDataList.CreateAssemblyGridData();
			RefreshScrollView(keepSelect: true);
			Log.Instance.Info((ELogModule)61, (ELogAuthor)96, "刷新滑动列表2", new ReadOnlySpan<(string, object)>(("this.ViewProxy.AssemblyGridDataMap", (object)ViewProxy.AssemblyGridDataMap)));
		}
		ViewProxy.BeforeShow();
		AssemblyTips?.RefreshPhantomInteractEquipmentPanel();
		ButtonPhantomEdit?.BindRedDot(ERedDotName.RedDotPhantomInteractEditEntry);
	}

	protected override void OnAfterHide()
	{
		ButtonPhantomEdit?.UnBindGivenUid(0);
		UiViewSequence?.StopSequenceByKey("Switch02", needEvent: false, toLastFrame: true);
		UiViewSequence?.StopSequenceByKey("Switch01", needEvent: false, toLastFrame: true);
	}

	protected override void OnTick(float delta)
	{
		var (newAreaIndex, newAngle) = InputManager.Tick(delta);
		RouletteComponent.Refresh(newAreaIndex, newAngle);
	}

	private void OnRouletteTypeSwitch(int typeId)
	{
		ViewProxy.OnRouletteTypeSwitch((ERouletteType)typeId);
		InputManager.SetRouletteType((ERouletteType)typeId);
		RefreshTypeSwitchWithSequence();
	}

	private void RefreshTypeSwitch()
	{
		CurrentSelectOnGridData = null;
		IsFirstFreshTip = true;
		SetRouletteInputType();
		SetRoulettePlatformType();
		SetRouletteType();
		RouletteComponent.SetAllGridToggleSelfInteractive(bActive: true);
		RouletteComponent.AddAllGridToggleCanExecuteChangeEvent(OnCanRouletteToggleExecuteChange);
		AssemblyState = EAssemblyState.RouletteGridChoose;
		UpdateButtonEnable();
		SelectDefaultRouletteGrid();
		if (ViewProxy.CurrentRouletteType == ERouletteType.Mecha)
		{
			EquipItemType = InventoryDefine.EItemType.SpecialItem;
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length != 1 || !int.TryParse(configParams[0], out var _))
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)54, "聚焦引导extraParam项配置有误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
			return null;
		}
		int num = int.Parse(configParams[0]);
		UUIItem gridAndScrollToByJudge = GetAssemblyGridScrollView(CurrentSelectOnGridData.GridType).GetGridAndScrollToByJudge(num, (object itemIdObj, AssemblyGridData data) => (int)itemIdObj == data.Id);
		if (gridAndScrollToByJudge != null)
		{
			return new UUIItem[2] { gridAndScrollToByJudge, gridAndScrollToByJudge };
		}
		return null;
	}

	private void SetRouletteType()
	{
		RouletteComponent.RefreshRouletteType();
	}

	private void SetRoulettePlatformType()
	{
		RouletteComponent.RefreshRoulettePlatformType();
	}

	private void SetRouletteInputType()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		RouletteComponent.RefreshRouletteInputType();
		bool flag = Info.Instance.IsInGamepad();
		GetItem(12).SetUIActive(flag);
		if (flag)
		{
			EToggleState val = (EToggleState)(RouletteModel.Instance.GetRouletteSelectConfig() == 1);
			GetExtendToggle(11).SetToggleState(val, false, false, false);
			UUIText text = GetText(13);
			LguiUtil.Instance.SetLocalTextNew(text, "Text_ExploreToolsClose_Text");
		}
	}

	private void SwitchInputType()
	{
		SetRouletteInputType();
		InitRouletteInputManager();
		AssemblyState = EAssemblyState.RouletteGridChoose;
		SelectDefaultRouletteGrid();
	}

	private void OnButtonSwitch()
	{
		EAssemblyState assemblyState = ((AssemblyState == EAssemblyState.RouletteGridChoose) ? EAssemblyState.ScrollViewChoose : EAssemblyState.RouletteGridChoose);
		AssemblyState = assemblyState;
	}

	private void InputControllerMainTypeChange(EInputControllerMainType eInputControllerMainType, EInputControllerMainType inputControllerMainType)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "检测到输入设备变化,切换装配界面表现", new ReadOnlySpan<(string, object)>(("新输入类型", (object)Info.Instance.InputControllerType)));
		SwitchInputType();
	}

	private void InitRouletteInputManager()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		InputManager?.Destroy();
		InputManager = null;
		FVector lGUISpaceAbsolutePosition = GetItem(1).GetLGUISpaceAbsolutePosition();
		Vector2D beginPos = AngleCalculator.ConvertLguiPosToScreenPos(lGUISpaceAbsolutePosition.X, lGUISpaceAbsolutePosition.Y);
		float? floatConfig = ConfigCommonParamById.GetFloatConfig("Roulette_Assembly_Gamepad_DeadLimit");
		InputManager = RouletteInputManager.CreateInput(Info.Instance.InputControllerMainType, ViewProxy.CurrentRouletteType, beginPos, ERouletteViewType.Assembly, null, floatConfig);
		InputManager.BindEvent();
		InputManager.OnInit();
		InputManager.SetIsNeedEmpty(canEmpty: true);
	}

	private void SelectDefaultRouletteGrid()
	{
		bool fromEmptyItemConfirm = ViewProxy.OpenParam.FromEmptyItemConfirm;
		ViewProxy.OpenParam.FromEmptyItemConfirm = false;
		RouletteComponent.Reset();
		RouletteGridBase rouletteGridBase = null;
		if (ViewProxy.OpenParam.SelectGridId.HasValue)
		{
			rouletteGridBase = RouletteComponent.GetGridByValidId(ViewProxy.OpenParam.SelectGridId.Value);
		}
		if (rouletteGridBase == null && ViewProxy.OpenParam.LocateEquippableSpecialItem == true)
		{
			rouletteGridBase = RouletteComponent.GetGridByType(ERouletteGridType.EquipItem);
			if (rouletteGridBase != null)
			{
				EquipItemType = InventoryDefine.EItemType.SpecialItem;
			}
		}
		if (rouletteGridBase == null)
		{
			int valueOrDefault = ViewProxy.OpenParam.SelectGridIndex.GetValueOrDefault();
			rouletteGridBase = RouletteComponent.GetGridByIndex(valueOrDefault);
		}
		bool flag = false;
		if (fromEmptyItemConfirm && rouletteGridBase?.Data != null && IsMechaItemGridUnavailable(rouletteGridBase.Data))
		{
			int? lastMechaAssemblyViewedGridIndex = RouletteModel.Instance.LastMechaAssemblyViewedGridIndex;
			RouletteGridBase rouletteGridBase2 = (lastMechaAssemblyViewedGridIndex.HasValue ? RouletteComponent.GetGridByIndex(lastMechaAssemblyViewedGridIndex.Value) : null);
			rouletteGridBase = ((rouletteGridBase2?.Data != null && !IsMechaItemGridUnavailable(rouletteGridBase2.Data)) ? rouletteGridBase2 : RouletteComponent.GetGridByIndex(0));
			ViewProxy.OpenParam.EndSwitchSkillId = null;
			flag = true;
		}
		if (rouletteGridBase != null && rouletteGridBase.Data != null)
		{
			rouletteGridBase.SetGridToggleState(bSelect: true, bFireEvent: false);
			rouletteGridBase.SetGridEquipped(bSelect: true);
			OnRouletteButtonClicked(rouletteGridBase.Data);
			if (Info.Instance.IsInGamepad())
			{
				AssemblyState = EAssemblyState.RouletteGridChoose;
			}
			if (flag)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("WheelMechaTips001");
			}
		}
	}

	private void OnRouletteButtonClicked(RouletteData data)
	{
		int? num = CurrentSelectOnGridData?.GridIndex;
		CurrentSelectOnGridData = data;
		if (num.HasValue && num != CurrentSelectOnGridData.GridIndex)
		{
			RouletteComponent.GetGridByIndex(num.Value)?.SetGridToggleState(bSelect: false);
		}
		RouletteComponent.SetCurrentGridByData(data);
		AssemblyState = EAssemblyState.ScrollViewChoose;
		if (ViewProxy.CurrentRouletteType == ERouletteType.Mecha)
		{
			RouletteModel.Instance.LastMechaAssemblyViewedGridIndex = data.GridIndex;
		}
	}

	private bool IsMechaItemGridUnavailable(RouletteData data)
	{
		if (ViewProxy.CurrentRouletteType == ERouletteType.Mecha && data.GridType == ERouletteGridType.EquipItem && data.GridIndex == 7)
		{
			return !HasAnyMechaEquippableItem();
		}
		return false;
	}

	private bool HasAnyMechaEquippableItem()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		foreach (CommonItemData item in InventoryModel.Instance.GetCommonItemByItemType(InventoryDefine.EItemType.SpecialItem))
		{
			if (item.GetCount() <= 0)
			{
				continue;
			}
			int configId = item.GetConfigId();
			Nullable config = SpecialItemConfig.Instance.GetConfig(configId);
			if (config.HasValue)
			{
				SpecialItem value = config.Value;
				if (value.SpecialItemType == 0 && SpecialItemController.Instance.IsSpecialItemCanShowOrEquipInRoulette(configId, ERouletteType.Mecha))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool OnCanRouletteToggleExecuteChange(RouletteData itemData, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		if ((int)state != 1 && IsMechaItemGridUnavailable(itemData))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("WheelMechaTips001");
			return false;
		}
		if (CurrentSelectOnGridData != null && (int)state == 1)
		{
			bool flag = CurrentSelectOnGridData.GridIndex == itemData.GridIndex;
			if (Info.Instance.IsInGamepad() & flag)
			{
				OnButtonSwitch();
			}
			return !flag;
		}
		return true;
	}

	private void InitScrollView()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		ItemAssemblyGridScrollView = new LoopScrollView<RouletteAssemblyGridItem, AssemblyGridData>(GetLoopScrollViewComponent(5), (AUIBaseActor)((UActorComponent)GetItem(6)).GetOwner(), OnGridProxyCreate);
		GeneralAssemblyGridScrollView = new LoopScrollView<RouletteAssemblyGridItem, AssemblyGridData>(GetLoopScrollViewComponent(17), (AUIBaseActor)((UActorComponent)GetItem(19)).GetOwner(), OnGridProxyCreate);
	}

	private LoopScrollView<RouletteAssemblyGridItem, AssemblyGridData> GetAssemblyGridScrollView(ERouletteGridType gridType)
	{
		if (gridType != ERouletteGridType.EquipItem)
		{
			return GeneralAssemblyGridScrollView;
		}
		return ItemAssemblyGridScrollView;
	}

	private int GetGridRelativeIndex(AssemblyGridData gridData)
	{
		RouletteGridBase gridByValidId = RouletteComponent.GetGridByValidId(gridData.Id);
		if (gridByValidId != null)
		{
			return gridByValidId.Data.GridIndex + 1;
		}
		return 0;
	}

	private void RefreshScrollView(bool keepSelect = false)
	{
		if (CurrentSelectOnGridData == null)
		{
			Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "未收到选中轮盘格子数据,无法刷新", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ERouletteGridType gridType = CurrentSelectOnGridData.GridType;
		List<AssemblyGridData> list = (ViewProxy.AssemblyGridDataMap.TryGetValue(gridType, out List<AssemblyGridData> value) ? value : new List<AssemblyGridData>());
		List<AssemblyGridData> list2 = new List<AssemblyGridData>();
		for (int i = 0; i < list.Count; i++)
		{
			AssemblyGridData assemblyGridData = list[i];
			if (gridType != ERouletteGridType.EquipItem || (list[i] as AssemblyEquipItemGridData).ItemType == EquipItemType)
			{
				assemblyGridData.State = JudgeAssemblyGridState(list[i], CurrentSelectOnGridData);
				assemblyGridData.RelativeIndex = GetGridRelativeIndex(list[i]);
				list2.Add(assemblyGridData);
			}
		}
		TempKeepSelect = keepSelect;
		TempKeepSelectId = ((!keepSelect) ? ((int?)null) : CurrentSelectOnAssemblyData?.Id);
		RefreshItemFilterSort(30, list2);
	}

	private void RefreshScrollViewByData(ERouletteGridType gridType, int selectGridIndex, List<AssemblyGridData> newDataList)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		LoopScrollView<RouletteAssemblyGridItem, AssemblyGridData> assemblyGridScrollView = GetAssemblyGridScrollView(gridType);
		bool flag = gridType == ERouletteGridType.EquipItem;
		CurrentSelectOnAssemblyData = null;
		assemblyGridScrollView.DeselectCurrentGridProxy();
		GetItem(18).SetUIActive(flag);
		((ULGUIBehaviour)GetLoopScrollViewComponent(5)).RootUIComp.Get().SetUIActive(flag && newDataList.Count > 0);
		((ULGUIBehaviour)GetLoopScrollViewComponent(17)).RootUIComp.Get().SetUIActive(!flag && newDataList.Count > 0);
		bool flag2 = newDataList.Count <= 0;
		bool flag3 = ViewProxy.CurrentRouletteType == ERouletteType.Mecha;
		GetItem(9).SetUIActive(flag2);
		if (flag)
		{
			GetItem(2).SetUIActive(!flag3);
			if (flag2 & flag3)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("WheelMechaTips001");
			}
		}
		if (newDataList.Count > 0)
		{
			if (flag)
			{
				GeneralAssemblyGridScrollView.RefreshByData(Array.Empty<AssemblyGridData>());
			}
			else
			{
				ItemAssemblyGridScrollView.RefreshByData(Array.Empty<AssemblyGridData>());
			}
			assemblyGridScrollView.ReloadData(newDataList);
			assemblyGridScrollView.ScrollToGridIndex(selectGridIndex);
			assemblyGridScrollView.SelectGridProxy(selectGridIndex, fireEvent: true);
			SelectAssemblyGridIndex = selectGridIndex;
		}
		else
		{
			SelectAssemblyGridIndex = -1;
			if (Info.Instance.IsInGamepad())
			{
				AssemblyState = EAssemblyState.RouletteGridChoose;
			}
			AssemblyTips.SetActive(visibility: false);
			RefreshSwitchButton();
			ButtonPhantomEdit?.SetUiActive(visibility: false);
		}
	}

	private void OnRouletteNavigationComponentEmit()
	{
		if (AssemblyState != EAssemblyState.ScrollViewChoose || CurrentSelectOnGridData == null)
		{
			return;
		}
		LoopScrollView<RouletteAssemblyGridItem, AssemblyGridData> assemblyGridScrollView = GetAssemblyGridScrollView(CurrentSelectOnGridData.GridType);
		if (assemblyGridScrollView.IsGridDisplaying(SelectAssemblyGridIndex))
		{
			UUIItem val = assemblyGridScrollView.UnsafeGetGridProxy(SelectAssemblyGridIndex)?.GetRootItem();
			if (val != null)
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(val, checkDirty: true, waitListenerActive: true, suppressDefaultFind: true);
			}
		}
	}

	private EAssemblyGridState JudgeAssemblyGridState(AssemblyGridData assemblyData, RouletteData rouletteData)
	{
		EAssemblyGridState result = EAssemblyGridState.UnEquip;
		List<int> list = new List<int>();
		if (rouletteData.GridType == ERouletteGridType.EquipItem)
		{
			list.Add(ViewProxy.CurrentRouletteListSaveData.ExtraItemId);
		}
		else
		{
			list = ViewProxy.CurrentRouletteListSaveData.RouletteIdList;
		}
		if (list.Contains(assemblyData.Id))
		{
			result = EAssemblyGridState.Equipped;
		}
		if (assemblyData.Id == rouletteData.Id)
		{
			result = EAssemblyGridState.CurrentChoose;
		}
		return result;
	}

	private RouletteAssemblyGridItem OnGridProxyCreate()
	{
		RouletteAssemblyGridItem rouletteAssemblyGridItem = new RouletteAssemblyGridItem();
		rouletteAssemblyGridItem.BindOnExtendToggleStateChanged(GridToggleFunction);
		return rouletteAssemblyGridItem;
	}

	private void GridToggleFunction(MediumItemGridExtendCallback callbackParameter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		EToggleState state = callbackParameter.State;
		AssemblyGridData assemblyGridData = (AssemblyGridData)callbackParameter.Data;
		RouletteAssemblyGridItem rouletteAssemblyGridItem = (RouletteAssemblyGridItem)callbackParameter.MediumItemGrid;
		if ((int)state == 1)
		{
			LoopScrollView<RouletteAssemblyGridItem, AssemblyGridData> assemblyGridScrollView = GetAssemblyGridScrollView(assemblyGridData.GridType);
			int selectedGridIndex = assemblyGridScrollView.GetSelectedGridIndex();
			CurrentSelectOnAssemblyData = assemblyGridData;
			assemblyGridScrollView.DeselectCurrentGridProxy();
			assemblyGridScrollView.SelectGridProxy(assemblyGridData.Index);
			assemblyGridScrollView.RefreshGridProxy(selectedGridIndex);
			RefreshSwitchButton();
			RefreshTipsWithSequence();
			if (RouletteModel.Instance.TryRemoveNewItem(CurrentSelectOnAssemblyData.Id))
			{
				assemblyGridScrollView.RefreshGridProxy(rouletteAssemblyGridItem.GridIndex);
			}
		}
	}

	private void RefreshSwitchButton()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		GetItem(14).SetUIActive(false);
		if (CurrentSelectOnAssemblyData == null)
		{
			ButtonSwitch.SetActive(visibility: false);
			ButtonPhantomEdit?.SetUiActive(visibility: false);
			return;
		}
		if (CurrentSelectOnAssemblyData.GridType == ERouletteGridType.Explore)
		{
			Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(CurrentSelectOnAssemblyData.Id);
			if (!exploreConfigById.HasValue)
			{
				return;
			}
			if (RouletteController.Instance.CheckCanExploreSkillEquip(CurrentSelectOnAssemblyData.Id))
			{
				ExploreTools value = exploreConfigById.Value;
				if (value.AssemblyEquipButton)
				{
					goto IL_00a7;
				}
			}
			ButtonSwitch.SetActive(visibility: false);
			GetItem(14).SetUIActive(true);
			return;
		}
		goto IL_00a7;
		IL_00a7:
		string showText = null;
		switch (CurrentSelectOnAssemblyData.State)
		{
		case EAssemblyGridState.CurrentChoose:
			showText = "Text_PhantomTakeOff_Text";
			break;
		case EAssemblyGridState.Equipped:
			showText = "Text_PhantomReplace_Text";
			break;
		case EAssemblyGridState.UnEquip:
			showText = "Text_PhantomPutOn_Text";
			break;
		}
		ButtonSwitch.SetShowText(showText);
		ButtonSwitch.SetActive(visibility: true);
	}

	private void SelectedItem(int _)
	{
		AssemblyGridData currentSelectOnAssemblyData = CurrentSelectOnAssemblyData;
		RouletteData rouletteData = CurrentSelectOnGridData.DeepCopy();
		bool keepSelect = currentSelectOnAssemblyData.State == EAssemblyGridState.CurrentChoose;
		switch (currentSelectOnAssemblyData.State)
		{
		case EAssemblyGridState.CurrentChoose:
			rouletteData.Id = 0;
			rouletteData.Name = null;
			rouletteData.State = EGridBehavior.CanAdd;
			if (currentSelectOnAssemblyData.GridType == ERouletteGridType.Explore)
			{
				RouletteModel.Instance.SendExploreToolEquipLogData(currentSelectOnAssemblyData.Id, 0, (int)ViewProxy.CurrentRouletteType);
			}
			else if (currentSelectOnAssemblyData.GridType == ERouletteGridType.EquipItem)
			{
				RouletteModel.Instance.SendExploreToolEquipLogData(3001, 0, (int)ViewProxy.CurrentRouletteType, currentSelectOnAssemblyData.Id);
			}
			break;
		case EAssemblyGridState.UnEquip:
			rouletteData.Id = currentSelectOnAssemblyData.Id;
			rouletteData.State = EGridBehavior.Normal;
			if (currentSelectOnAssemblyData.GridType == ERouletteGridType.Explore)
			{
				int id = CurrentSelectOnGridData.Id;
				if (id != 0)
				{
					RouletteModel.Instance.SendExploreToolEquipLogData(id, 0, (int)ViewProxy.CurrentRouletteType);
				}
				RouletteModel.Instance.SendExploreToolEquipLogData(currentSelectOnAssemblyData.Id, 1, (int)ViewProxy.CurrentRouletteType);
			}
			else if (currentSelectOnAssemblyData.GridType == ERouletteGridType.EquipItem)
			{
				int id2 = CurrentSelectOnGridData.Id;
				if (id2 != 0)
				{
					RouletteModel.Instance.SendExploreToolEquipLogData(3001, 0, (int)ViewProxy.CurrentRouletteType, id2);
				}
				RouletteModel.Instance.SendExploreToolEquipLogData(3001, 1, (int)ViewProxy.CurrentRouletteType, currentSelectOnAssemblyData.Id);
			}
			break;
		case EAssemblyGridState.Equipped:
		{
			rouletteData.Id = currentSelectOnAssemblyData.Id;
			rouletteData.State = EGridBehavior.Normal;
			RouletteGridBase? gridByValidId = RouletteComponent.GetGridByValidId(currentSelectOnAssemblyData.Id);
			RouletteData data = gridByValidId.Data;
			data.Id = CurrentSelectOnGridData.Id;
			if (CurrentSelectOnGridData.Id == 0)
			{
				data.State = EGridBehavior.CanAdd;
				data.Name = null;
			}
			else
			{
				data.State = EGridBehavior.Normal;
			}
			gridByValidId.RefreshGrid(data);
			int dataIndex = data.DataIndex;
			SaveTempDataMap(dataIndex, data);
			break;
		}
		}
		RouletteComponent.RefreshCurrentGridData(rouletteData);
		int dataIndex2 = CurrentSelectOnGridData.DataIndex;
		SaveTempDataMap(dataIndex2, rouletteData);
		CurrentSelectOnGridData = rouletteData;
		RefreshScrollView(keepSelect);
		RefreshSwitchButton();
		SaveTempData();
	}

	private void SaveTempDataMap(int dataIndex, RouletteData newData)
	{
		if (newData.GridType == ERouletteGridType.EquipItem)
		{
			ViewProxy.CurrentRouletteListSaveData.ExtraItemId = newData.Id;
			return;
		}
		List<int> rouletteIdList = ViewProxy.CurrentRouletteListSaveData.RouletteIdList;
		if (0 <= dataIndex && dataIndex < rouletteIdList.Count)
		{
			rouletteIdList[dataIndex] = newData.Id;
		}
	}

	protected void RefreshItemFilterSort(int useWayId, List<AssemblyGridData> itemDataList)
	{
		SortEntrance.UpdateData((EFilterSortGroupId)useWayId, itemDataList);
		SortEntrance.SetActive(visibility: false);
	}

	private void OnItemFilterSortRefresh(List<AssemblyGridData> list, bool isOutSideChange, EFilterSortType sortType)
	{
		ERouletteGridType gridType = CurrentSelectOnGridData.GridType;
		int num = ((TempKeepSelect && TempKeepSelectId.HasValue) ? list.FindIndex((AssemblyGridData item) => item.Id == TempKeepSelectId.Value) : (-1));
		TempKeepSelect = false;
		TempKeepSelectId = null;
		if (num < 0)
		{
			num = 0;
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				if (list[num2].State == EAssemblyGridState.CurrentChoose)
				{
					num = num2;
				}
			}
		}
		int? openParamSelectId = ViewProxy.OpenParam.SelectGridId;
		if (openParamSelectId.HasValue)
		{
			int num3 = list.FindIndex((AssemblyGridData item) => item.Id == openParamSelectId.Value);
			if (num3 != -1)
			{
				num = num3;
			}
		}
		RefreshScrollViewByData(gridType, num, list);
	}

	public void RefreshTips()
	{
		IsFirstFreshTip = false;
		ERouletteGridType gridType = CurrentSelectOnAssemblyData.GridType;
		AssemblyTipsData assemblyTipsData = null;
		switch (gridType)
		{
		case ERouletteGridType.Function:
		case ERouletteGridType.DarkTide:
			AssemblyTips.SetActive(visibility: false);
			ButtonPhantomEdit?.SetUiActive(visibility: false);
			return;
		case ERouletteGridType.Explore:
			AssemblyTips.SetActive(visibility: true);
			assemblyTipsData = CreateExploreSkillTipsData(CurrentSelectOnAssemblyData);
			break;
		case ERouletteGridType.EquipItem:
			AssemblyTips.SetActive(visibility: true);
			assemblyTipsData = CreateEquipItemTipsData(CurrentSelectOnAssemblyData);
			break;
		}
		AssemblyTips.Refresh(assemblyTipsData);
		ButtonPhantomEdit?.SetUiActive(assemblyTipsData.ShowPhantomInteractEquipment);
	}

	private AssemblyTipsData CreateExploreSkillTipsData(AssemblyGridData gridData)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		AssemblyTipsData assemblyTipsData = new AssemblyTipsData();
		ExploreTools value = RouletteConfig.Instance.GetExploreConfigById(gridData.Id).Value;
		assemblyTipsData.GridType = ERouletteGridType.Explore;
		assemblyTipsData.GridId = gridData.Id;
		assemblyTipsData.TextMain = value.CurrentSkillInfo;
		assemblyTipsData.IsIconTexture = false;
		assemblyTipsData.IconPath = value.BackGround;
		assemblyTipsData.HelpId = value.HelpId;
		assemblyTipsData.Title = gridData.Name;
		assemblyTipsData.CanSetItemNum = RouletteModel.Instance.GetExploreSkillShowSetNumById((ERouletteExploreId)gridData.Id);
		assemblyTipsData.NeedItemMap = value.Cost();
		assemblyTipsData.ShowPhantomInteractEquipment = PhantomInteractModel.Instance.CheckIsPhantomInteractExploreTool(gridData.Id);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, int> item in value.Authorization())
		{
			hashSet.Add(item.Value);
		}
		assemblyTipsData.Authorization = new List<int>(hashSet);
		return assemblyTipsData;
	}

	private AssemblyTipsData CreateEquipItemTipsData(AssemblyGridData gridData)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		AssemblyTipsData assemblyTipsData = new AssemblyTipsData();
		ItemInfo value = InventoryConfig.Instance.GetItemConfig(gridData.Id).Value;
		assemblyTipsData.GridType = ERouletteGridType.EquipItem;
		assemblyTipsData.GridId = gridData.Id;
		assemblyTipsData.BgQuality = (InventoryDefine.EQuality)value.QualityId;
		assemblyTipsData.Title = gridData.Name;
		assemblyTipsData.TextMain = value.AttributesDescription;
		assemblyTipsData.TextSub = value.BgDescription;
		if (value.ItemAccessLength > 0)
		{
			int[] itemAccessArray = value.GetItemAccessArray();
			foreach (int getWayId in itemAccessArray)
			{
				Nullable configById = GetWayConfig.Instance.GetConfigById(getWayId);
				if (configById.HasValue)
				{
					int id = getWayId;
					AccessPath value2 = configById.Value;
					int type = value2.Type;
					value2 = configById.Value;
					string description = value2.Description;
					value2 = configById.Value;
					GetWayItemData item = new GetWayItemData(id, (EGetWayItemType)type, description, value2.SortIndex, () =>
					{
						SkipTaskManager.RunByConfigId(getWayId, gridData.Id);
					});
					assemblyTipsData.GetWayData.Add(item);
				}
			}
		}
		return assemblyTipsData;
	}

	private void RefreshTabToggle()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectOnGridData == null)
		{
			Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "未收到选中轮盘格子数据,无法刷新", default(ReadOnlySpan<(string, object)>));
			return;
		}
		bool flag = CurrentSelectOnGridData.GridType == ERouletteGridType.EquipItem;
		GetItem(18).SetUIActive(flag);
		((ULGUIBehaviour)GetLoopScrollViewComponent(17)).RootUIComp.Get().SetUIActive(!flag);
		if (flag)
		{
			InventoryDefine.EItemType eItemType = EquipItemType;
			int id = CurrentSelectOnGridData.Id;
			if (id != 0)
			{
				eItemType = (EquipItemType = ((!SpecialItemController.Instance.IsSpecialItem(id)) ? InventoryDefine.EItemType.Common : InventoryDefine.EItemType.SpecialItem));
			}
			if (eItemType == InventoryDefine.EItemType.Common)
			{
				ToggleLeft.SetToggleState((EToggleState)1, false, false, false);
			}
			else
			{
				ToggleRight.SetToggleState((EToggleState)1, false, false, false);
			}
		}
	}

	private bool CanTabToggleChanged(EToggleState state, InventoryDefine.EItemType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 0)
		{
			return EquipItemType != type;
		}
		return true;
	}

	private void OnToggleLeftClicked(EToggleState state)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		OnToggleClicked(InventoryDefine.EItemType.Common, state);
	}

	private void OnToggleRightClicked(EToggleState state)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		OnToggleClicked(InventoryDefine.EItemType.SpecialItem, state);
	}

	private void OnToggleClicked(InventoryDefine.EItemType newItemType, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1 && EquipItemType != newItemType)
		{
			EquipItemType = newItemType;
			((EquipItemType == InventoryDefine.EItemType.Common) ? ToggleRight : ToggleLeft).SetToggleState((EToggleState)0, false, false, false);
			RefreshScrollView();
		}
	}

	private void OnSaveDataChange()
	{
		UpdateButtonEnable();
	}

	private void UpdateButtonEnable()
	{
		RefreshSwitchButton();
	}

	private void SetExploreSkill()
	{
		ERouletteExploreId? endSwitchSkillId = ViewProxy.OpenParam.EndSwitchSkillId;
		if (endSwitchSkillId.HasValue)
		{
			CharacterExploreModel.Instance.SetExploreSkillId((int)endSwitchSkillId.Value, EExploreSkillLayer.Roulette, "RouletteAssemblyView.SetExploreSkill");
			RouletteController.Instance.ExploreSkillSetRequest((int)endSwitchSkillId.Value);
		}
	}

	private void SaveTempData()
	{
		Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "保存当前轮盘数据", new ReadOnlySpan<(string, object)>(("Type", (object)ViewProxy.CurrentRouletteType)));
		RouletteController.Instance.SaveRouletteDataRequest(ViewProxy.CurrentRouletteListSaveData, (bool success) =>
		{
			if (!success)
			{
				OnRouletteTypeSwitch((int)ViewProxy.CurrentRouletteType);
			}
		});
	}

	private void OnToggleConfigClicked(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		int config = (((int)state == 1) ? 1 : 0);
		RouletteModel.Instance.SaveRouletteSelectConfig(config);
	}

	private void OnPhantomEditClicked(int _)
	{
		PhantomInteractController.Instance.OpenPhantomVisionEditView();
	}

	private void OnTipsSequenceEvent(string sequenceName, string eventName)
	{
		if (eventName == "Sequence_Switch02")
		{
			if (CurrentSelectOnAssemblyData != null)
			{
				RefreshTips();
			}
		}
		else if (eventName == "Sequence_Switch01")
		{
			RefreshTypeSwitch();
		}
	}

	private void RefreshTipsWithSequence()
	{
		ERouletteGridType gridType = CurrentSelectOnAssemblyData.GridType;
		if ((gridType != ERouletteGridType.Explore && gridType != ERouletteGridType.EquipItem) || !AssemblyTips.GetActive() || UiViewSequence == null || IsFirstFreshTip)
		{
			UiViewSequence?.StopSequenceByKey("Switch02", needEvent: false, toLastFrame: true);
			RefreshTips();
		}
		else
		{
			UiViewSequence.PlaySequence("Switch02");
		}
	}

	private void RefreshTypeSwitchWithSequence()
	{
		if (UiViewSequence == null || IsFirstShow)
		{
			RefreshTypeSwitch();
		}
		else
		{
			UiViewSequence.PlaySequence("Switch01");
		}
	}
}

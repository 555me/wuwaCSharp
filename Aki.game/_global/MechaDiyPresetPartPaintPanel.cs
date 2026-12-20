using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.MechaSystem.View;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MechaDiyPresetPartPaintPanel : UiPanelBase
{
	private enum EComponent
	{
		FilterSortItem,
		PartTypeLayout,
		PartTypeItem,
		PaintFuncItem1,
		PaintFuncItem2,
		PaintSingleFuncItem,
		DyeZoneScrollView,
		DyeZoneItem,
		ChromaScrollView,
		ChromaItem,
		ObtainButton,
		BlurRoot,
		SavePresetBtn
	}

	private sealed class MultiDyeColorGroup
	{
		public string Key = string.Empty;

		public string ColorValue = string.Empty;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaDiyPresetPartPaintPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaDiyPresetPartPaintPanel mechaDiyPresetPartPaintPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					UUIItem? item = mechaDiyPresetPartPaintPanel.GetItem(0);
					AActor actor = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					mechaDiyPresetPartPaintPanel.Filter = new MechaPartPaintFilter();
					val2 = mechaDiyPresetPartPaintPanel.Filter.CreateThenShowByActorAsync(actor);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014e;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f1;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0282;
					}
					IL_0282:
					val.GetResult();
					mechaDiyPresetPartPaintPanel.ChromaFuncItem.SetFuncClickCallback(mechaDiyPresetPartPaintPanel.OnClickPaintFunc);
					break;
					IL_014e:
					val.GetResult();
					mechaDiyPresetPartPaintPanel.SingleDyeFuncItem.SetFuncClickCallback(mechaDiyPresetPartPaintPanel.OnClickPaintFunc);
					if (!MechaSystemConfig.Instance.PaintChromaEnabled)
					{
						break;
					}
					mechaDiyPresetPartPaintPanel.DyeFuncItem = new MechaPartPaintFuncItem();
					val2 = mechaDiyPresetPartPaintPanel.DyeFuncItem.CreateThenShowByActorAsync(((UActorComponent)mechaDiyPresetPartPaintPanel.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_01f1;
					IL_00a3:
					val.GetResult();
					mechaDiyPresetPartPaintPanel.Filter.SetSelectionChangeCallback(mechaDiyPresetPartPaintPanel.OnFilterSelectionChange);
					mechaDiyPresetPartPaintPanel.Filter.SetUnsupportedCallback(mechaDiyPresetPartPaintPanel.ShowUnsupportedPaintTips);
					mechaDiyPresetPartPaintPanel.SingleDyeFuncItem = new MechaPartPaintFuncItem();
					val2 = mechaDiyPresetPartPaintPanel.SingleDyeFuncItem.CreateThenShowByActorAsync(((UActorComponent)mechaDiyPresetPartPaintPanel.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_014e;
					IL_01f1:
					val.GetResult();
					mechaDiyPresetPartPaintPanel.DyeFuncItem.SetFuncClickCallback(mechaDiyPresetPartPaintPanel.OnClickPaintFunc);
					mechaDiyPresetPartPaintPanel.ChromaFuncItem = new MechaPartPaintFuncItem();
					val2 = mechaDiyPresetPartPaintPanel.ChromaFuncItem.CreateThenShowByActorAsync(((UActorComponent)mechaDiyPresetPartPaintPanel.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_0282;
				}
				mechaDiyPresetPartPaintPanel.RefreshPaintFuncLayout(chromaSupported: false);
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

	private MechaDiyPresetEditViewModel? ViewModel;

	private EMechaPartType CurPartType = EMechaPartType.Head;

	private readonly HashSet<int> MultiSelectedTypes = new HashSet<int>();

	private MechaPartPaintFilter? Filter;

	private MechaPartPaintFuncItem? DyeFuncItem;

	private MechaPartPaintFuncItem? ChromaFuncItem;

	private MechaPartPaintFuncItem? SingleDyeFuncItem;

	private GenericLayout<MechaPartPaintTypeItem, MechaPartPaintTypeItemData>? PartTypeLayout;

	private GenericScrollViewNew<MechaPartPaintDyeZoneItem, MechaPartPaintDyeZoneItemData>? DyeZoneScrollView;

	private GenericScrollViewNew<MechaPartPaintChromaItem, MechaPartPaintChromaItemData>? ChromaScrollView;

	private UUIInturnAnimController? DyeZoneAnimController;

	private UUIInturnAnimController? ChromaAnimController;

	private readonly List<MechaPartPaintTypeItemData> PartTypeDataList = new List<MechaPartPaintTypeItemData>();

	private readonly List<MechaPartPaintDyeZoneItemData> DyeZoneDataList = new List<MechaPartPaintDyeZoneItemData>();

	private readonly List<MechaPartPaintChromaItemData> ChromaDataList = new List<MechaPartPaintChromaItemData>();

	private Action<EMechaPartType>? PartTypeChangeCallback;

	private Action<bool>? MultiSelectCallback;

	private Action? EditStateChangeCallback;

	private Action? SaveCallback;

	private EMechaPaintFunc CurPaintFunc = EMechaPaintFunc.Dye;

	private MechaDiyPanelSequence? PanelSequence;

	private int HighlightZoneId;

	private bool IsMultiSelect => MultiSelectedTypes.Count > 1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIScrollViewWithScrollbarComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIScrollViewWithScrollbarComponent)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (12, new Action(OnClickSavePreset)) };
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

	protected override void OnStart()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(1);
		Func<MechaPartPaintTypeItem> gridProxyCreateFunction = CreatePartTypeItem;
		UUIItem? item = GetItem(2);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		PartTypeLayout = new GenericLayout<MechaPartPaintTypeItem, MechaPartPaintTypeItemData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(6);
		Func<MechaPartPaintDyeZoneItem> gridProxyCreateFunction2 = CreateDyeZoneItem;
		UUIItem? item2 = GetItem(7);
		AActor obj2 = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
		DyeZoneScrollView = new GenericScrollViewNew<MechaPartPaintDyeZoneItem, MechaPartPaintDyeZoneItemData>(scrollViewWithScrollbar, gridProxyCreateFunction2, (AUIBaseActor?)(object)((obj2 is AUIBaseActor) ? obj2 : null));
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = GetScrollViewWithScrollbar(8);
		Func<MechaPartPaintChromaItem> gridProxyCreateFunction3 = CreateChromaItem;
		UUIItem? item3 = GetItem(9);
		AActor obj3 = ((item3 != null) ? ((UActorComponent)item3).GetOwner() : null);
		ChromaScrollView = new GenericScrollViewNew<MechaPartPaintChromaItem, MechaPartPaintChromaItemData>(scrollViewWithScrollbar2, gridProxyCreateFunction3, (AUIBaseActor?)(object)((obj3 is AUIBaseActor) ? obj3 : null));
		AUIBaseActor val = ((UUIScrollViewComponent)GetScrollViewWithScrollbar(6)).Content.Get();
		UActorComponent obj4 = ((val != null) ? ((AActor)val).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		DyeZoneAnimController = (UUIInturnAnimController?)(object)((obj4 is UUIInturnAnimController) ? obj4 : null);
		AUIBaseActor val2 = ((UUIScrollViewComponent)GetScrollViewWithScrollbar(8)).Content.Get();
		UActorComponent obj5 = ((val2 != null) ? ((AActor)val2).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		ChromaAnimController = (UUIInturnAnimController?)(object)((obj5 is UUIInturnAnimController) ? obj5 : null);
		UUIButtonComponent? button = GetButton(10);
		if (button != null)
		{
			UUIItem val3 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(false);
			}
		}
		UUIButtonComponent? button2 = GetButton(12);
		if (button2 != null)
		{
			UUIItem val4 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val4 != null)
			{
				val4.SetUIActive(true);
			}
		}
		PanelSequence = new MechaDiyPanelSequence(GetRootItem());
		EventSystem.Instance.Add(EEventName.UpdateNavigationListener, (Action)OnNavigationFocusChange);
	}

	protected override void OnBeforeShow()
	{
		PlayStartSequence();
	}

	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		StopZoneHighlight();
		Filter?.SetOptionListExpanded(isExpanded: false);
		return PlayCloseSequenceAsync();
	}

	protected override void OnBeforeHide()
	{
		StopZoneHighlight();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.UpdateNavigationListener, (Action)OnNavigationFocusChange);
		PanelSequence?.Clear();
		PanelSequence = null;
		PartTypeLayout = null;
		DyeZoneScrollView = null;
		ChromaScrollView = null;
		DyeZoneAnimController = null;
		ChromaAnimController = null;
		Filter?.Destroy();
		Filter = null;
		DyeFuncItem = null;
		ChromaFuncItem = null;
		SingleDyeFuncItem = null;
		PartTypeDataList.Clear();
		DyeZoneDataList.Clear();
		ChromaDataList.Clear();
		MultiSelectedTypes.Clear();
		ViewModel = null;
		PartTypeChangeCallback = null;
		MultiSelectCallback = null;
		EditStateChangeCallback = null;
		SaveCallback = null;
	}

	public void SetPartTypeChangeCallback(Action<EMechaPartType> callback)
	{
		PartTypeChangeCallback = callback;
	}

	public void SetMultiSelectCallback(Action<bool> callback)
	{
		MultiSelectCallback = callback;
	}

	public void SetEditStateChangeCallback(Action callback)
	{
		EditStateChangeCallback = callback;
	}

	public void SetSaveCallback(Action callback)
	{
		SaveCallback = callback;
	}

	public UUIItem? GetBlurRoot()
	{
		return GetItem(11);
	}

	public void PlayStartSequence()
	{
		PanelSequence?.PlayStart();
		PlayPaintListAnim();
	}

	public UniTask PlayCloseSequenceAsync()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return PanelSequence?.PlayCloseAsync() ?? UniTask.CompletedTask;
	}

	public bool IsMultiSelecting()
	{
		return IsMultiSelect;
	}

	public EMechaPaintFunc GetCurPaintFunc()
	{
		return CurPaintFunc;
	}

	public void RefreshSaveButton(bool canSave)
	{
		UUIButtonComponent? button = GetButton(12);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(canSave);
		}
	}

	public void RefreshEditTagState()
	{
		RefreshPartTypeList();
	}

	public void RefreshByData(MechaDiyPresetEditViewModel viewModel)
	{
		ViewModel = viewModel;
		CurPartType = viewModel.PartType;
		MultiSelectedTypes.Clear();
		int partId = viewModel.GetSuitData().GetPartId((int)CurPartType);
		CurPaintFunc = ((!IsChromaSupported() || GetCurrentChroma(partId) == 0) ? EMechaPaintFunc.Dye : EMechaPaintFunc.Chroma);
		RefreshPaintFuncItems();
		Filter?.RefreshByData(viewModel.CanPaintPartType, (int)CurPartType);
		RefreshPaintLists(rebuild: true);
	}

	public void ResetAllPartPaint(bool toDefault)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		int modelId = ViewModel.ModelId;
		MechaSuitData suitData = ViewModel.GetSuitData();
		for (int i = 1; i <= 5; i++)
		{
			EMechaPartType partType = (EMechaPartType)i;
			if (!ViewModel.CanPaintPartType(partType))
			{
				continue;
			}
			int partId = suitData.GetPartId(i);
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
			if (partConfig.HasValue && TryBuildResetPaint(modelId, partType, partId, partConfig.Value, toDefault, out int chromaId, out int[] zoneColors))
			{
				if (chromaId != 0)
				{
					RecordDyeBeforeChroma(partId);
				}
				MechaPartPaintData orCreatePartPaint = suitData.GetOrCreatePartPaint(partId);
				orCreatePartPaint.SetChromaId(chromaId);
				if (chromaId == 0)
				{
					orCreatePartPaint.SetZoneColors(zoneColors);
				}
				ViewModel.ApplyPartToModel(partType);
			}
		}
		RefreshPaintLists();
	}

	private bool TryBuildResetPaint(int modelId, EMechaPartType partType, int partId, MechaPart partConfig, bool toDefault, out int chromaId, out int[]? zoneColors)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		chromaId = 0;
		zoneColors = null;
		if (!toDefault)
		{
			MechaPartPaintSnapshot mechaPartPaintSnapshot = ViewModel?.GetSavedPaint(partType);
			if (mechaPartPaintSnapshot == null)
			{
				return false;
			}
			if (mechaPartPaintSnapshot.ChromaId != 0)
			{
				if (!MechaSystemUtil.CanChromaPart(modelId, partConfig))
				{
					return false;
				}
				chromaId = mechaPartPaintSnapshot.ChromaId;
				return true;
			}
			if (!MechaSystemUtil.CanDyePart(modelId, partConfig))
			{
				return false;
			}
			zoneColors = mechaPartPaintSnapshot.ZoneColors;
			return true;
		}
		if (CurPaintFunc == EMechaPaintFunc.Chroma)
		{
			if (!MechaSystemUtil.CanChromaPart(modelId, partConfig))
			{
				return false;
			}
			zoneColors = GetCurrentZoneColors(partId);
			return true;
		}
		if (!MechaSystemUtil.CanDyePart(modelId, partConfig))
		{
			return false;
		}
		int dyeZoneCount = MechaSystemUtil.GetDyeZoneCount();
		zoneColors = new int[dyeZoneCount];
		for (int i = 0; i < dyeZoneCount; i++)
		{
			zoneColors[i] = MechaSystemUtil.GetDefaultZoneColorId(partConfig, i + 1);
		}
		return true;
	}

	private void OnClickPaintFunc(EMechaPaintFunc func)
	{
		if (CurPaintFunc != func)
		{
			CurPaintFunc = func;
			StopZoneHighlight();
			RefreshPaintFuncItems();
			RefreshPaintLists(rebuild: true);
			PlayPaintListAnim();
		}
	}

	private void PlayPaintListAnim()
	{
		UUIInturnAnimController? val = ((CurPaintFunc == EMechaPaintFunc.Chroma) ? ChromaAnimController : DyeZoneAnimController);
		if (val != null)
		{
			val.Play("", -1, false);
		}
	}

	private void RefreshPaintFuncItems()
	{
		DyeFuncItem?.Refresh(EMechaPaintFunc.Dye, CurPaintFunc == EMechaPaintFunc.Dye);
		ChromaFuncItem?.Refresh(EMechaPaintFunc.Chroma, CurPaintFunc == EMechaPaintFunc.Chroma);
		SingleDyeFuncItem?.Refresh(EMechaPaintFunc.Dye, isSelected: true);
	}

	private void RefreshPaintFuncLayout(bool chromaSupported)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(chromaSupported);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(chromaSupported);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(!chromaSupported);
		}
		if (!chromaSupported && CurPaintFunc == EMechaPaintFunc.Chroma)
		{
			CurPaintFunc = EMechaPaintFunc.Dye;
		}
		bool flag = CurPaintFunc == EMechaPaintFunc.Chroma;
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(6);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!flag);
			}
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = GetScrollViewWithScrollbar(8);
		if (scrollViewWithScrollbar2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)scrollViewWithScrollbar2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(flag);
			}
		}
		RefreshPaintFuncItems();
	}

	private bool IsChromaSupported()
	{
		if (ViewModel == null)
		{
			return false;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		if (!IsMultiSelect)
		{
			return MechaSystemUtil.CanChromaPart(ViewModel.ModelId, MechaSystemConfig.Instance.GetPartConfig(suitData.GetPartId((int)CurPartType)));
		}
		foreach (int multiSelectedType in MultiSelectedTypes)
		{
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(suitData.GetPartId(multiSelectedType));
			if (!MechaSystemUtil.CanChromaPart(ViewModel.ModelId, partConfig))
			{
				return false;
			}
		}
		return true;
	}

	private void RefreshPartTypeList(bool rebuild = false)
	{
		if (ViewModel == null)
		{
			return;
		}
		List<MechaPartPaintTypeItemData> list = new List<MechaPartPaintTypeItemData>();
		for (int i = 1; i <= 5; i++)
		{
			if (MechaSystemConfig.Instance.GetPartTypeConfig(i).HasValue)
			{
				list.Add(new MechaPartPaintTypeItemData
				{
					PartType = (EMechaPartType)i,
					SupportPaint = ViewModel.CanPaintPartType((EMechaPartType)i),
					IsSelected = (IsMultiSelect ? MultiSelectedTypes.Contains(i) : (i == (int)CurPartType)),
					IsInteractive = !IsMultiSelect,
					EditTagState = ViewModel.GetPartTypePaintEditTagState((EMechaPartType)i),
					HasRedDot = false
				});
			}
		}
		if (list.Count > 0)
		{
			list[list.Count - 1].IsLast = true;
		}
		MechaSystemUtil.RefreshLayoutData(PartTypeLayout, PartTypeDataList, list, rebuild, (MechaPartPaintTypeItemData left, MechaPartPaintTypeItemData right) => left.IsSameItem(right), (MechaPartPaintTypeItemData left, MechaPartPaintTypeItemData right) =>
		{
			left.CopyFrom(right);
		});
	}

	private void OnClickPartType(EMechaPartType partType)
	{
		if (ViewModel != null && !IsMultiSelect && partType != CurPartType)
		{
			ApplySinglePartType(partType);
			Filter?.SetSingleSelectType((int)partType);
			RefreshPaintLists(rebuild: true);
			PartTypeChangeCallback?.Invoke(partType);
		}
	}

	private void ApplySinglePartType(EMechaPartType partType)
	{
		if (partType != CurPartType)
		{
			StopZoneHighlight();
		}
		CurPartType = partType;
		if (ViewModel != null)
		{
			ViewModel.PartType = partType;
		}
	}

	private void ShowUnsupportedPaintTips()
	{
		ScrollingTipsController.Instance.ShowTipsByTextId("MechaDiy_PaintUnsupportedTips");
	}

	private void RefreshPaintLists(bool rebuild = false)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(suitData.GetPartId(GetColorPartTypeId()));
		bool supportDye = MechaSystemUtil.CanDyePart(ViewModel.ModelId, partConfig);
		List<MechaPartPaintDyeZoneItemData> list = new List<MechaPartPaintDyeZoneItemData>();
		IReadOnlyList<MechaDyeZone> dyeZoneConfigList = MechaSystemConfig.Instance.GetDyeZoneConfigList();
		if (dyeZoneConfigList != null)
		{
			List<MechaDyeZone> list2 = new List<MechaDyeZone>(dyeZoneConfigList);
			list2.Sort((MechaDyeZone left, MechaDyeZone right) => left.Id.CompareTo(right.Id));
			for (int num = 0; num < list2.Count; num++)
			{
				MechaDyeZone val = list2[num];
				int id = val.Id;
				list.Add(new MechaPartPaintDyeZoneItemData
				{
					ZoneId = id,
					SupportDye = supportDye,
					Colors = BuildDyeColorList(id, partConfig)
				});
			}
		}
		MechaSystemUtil.RefreshLayoutData(DyeZoneScrollView?.GetGenericLayout(), DyeZoneDataList, list, rebuild, (MechaPartPaintDyeZoneItemData left, MechaPartPaintDyeZoneItemData right) => left.IsSameItem(right), (MechaPartPaintDyeZoneItemData left, MechaPartPaintDyeZoneItemData right) =>
		{
			left.CopyFrom(right);
		});
		RefreshPaintFuncLayout(IsChromaSupported());
		RefreshChromaList(rebuild);
		RefreshPartTypeList(rebuild);
		EditStateChangeCallback?.Invoke();
	}

	private void RefreshChromaList(bool rebuild)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null || !IsChromaSupported())
		{
			return;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		int? num = (IsMultiSelect ? GetMultiCommonChromaId() : new int?(GetCurrentChroma(suitData.GetPartId(GetColorPartTypeId()))));
		List<MechaPartPaintChromaItemData> list = new List<MechaPartPaintChromaItemData>();
		list.Add(new MechaPartPaintChromaItemData
		{
			ChromaId = 0,
			IsReset = true,
			IsSelected = IsResetPaintDisplayed(),
			IsOwned = true,
			IsBanned = false
		});
		IReadOnlyList<MechaChroma> chromaConfigList = MechaSystemConfig.Instance.GetChromaConfigList();
		if (chromaConfigList != null)
		{
			for (int i = 0; i < chromaConfigList.Count; i++)
			{
				MechaChroma val = chromaConfigList[i];
				int id = val.Id;
				if (MechaSystemUtil.IsChromaOwned(id) && IsChromaVisible(id))
				{
					list.Add(new MechaPartPaintChromaItemData
					{
						ChromaId = id,
						IsSelected = (num == id),
						IsOwned = true,
						IsBanned = !IsChromaSelectable(id)
					});
				}
			}
		}
		MechaSystemUtil.RefreshLayoutData(ChromaScrollView?.GetGenericLayout(), ChromaDataList, list, rebuild, (MechaPartPaintChromaItemData left, MechaPartPaintChromaItemData right) => left.IsSameItem(right), (MechaPartPaintChromaItemData left, MechaPartPaintChromaItemData right) =>
		{
			left.CopyFrom(right);
		});
	}

	private int? GetMultiCommonChromaId()
	{
		if (ViewModel == null)
		{
			return null;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		int? num = null;
		foreach (int multiSelectedType in MultiSelectedTypes)
		{
			int currentChroma = GetCurrentChroma(suitData.GetPartId(multiSelectedType));
			if (!num.HasValue)
			{
				num = currentChroma;
			}
			else if (num != currentChroma)
			{
				return null;
			}
		}
		return num;
	}

	private int GetCurrentChroma(int partId)
	{
		return (ViewModel?.GetSuitData().GetPartPaint(partId)?.GetChromaId()).GetValueOrDefault();
	}

	private List<int> GetPaintTargetPartTypeIds()
	{
		if (!IsMultiSelect)
		{
			return new List<int> { (int)CurPartType };
		}
		return new List<int>(MultiSelectedTypes);
	}

	private void RecordDyeBeforeChroma(int partId)
	{
		MechaPartPaintData mechaPartPaintData = ViewModel?.GetSuitData().GetPartPaint(partId);
		if (mechaPartPaintData != null && mechaPartPaintData.GetChromaId() == 0)
		{
			ViewModel.RecordAppliedDye(partId, mechaPartPaintData.GetZoneColors());
		}
	}

	private int[] GetResetZoneColors(int partId, MechaPart partConfig)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		int dyeZoneCount = MechaSystemUtil.GetDyeZoneCount();
		int[] array = new int[dyeZoneCount];
		MechaPartPaintData mechaPartPaintData = ViewModel?.GetSuitData().GetPartPaint(partId);
		int[] array2 = ((mechaPartPaintData != null && mechaPartPaintData.GetChromaId() == 0) ? mechaPartPaintData.GetZoneColors() : ViewModel?.GetLastAppliedDye(partId));
		if (array2 != null)
		{
			Array.Copy(array2, array, Math.Min(array2.Length, dyeZoneCount));
			return array;
		}
		for (int i = 0; i < dyeZoneCount; i++)
		{
			array[i] = MechaSystemUtil.GetDefaultZoneColorId(partConfig, i + 1);
		}
		return array;
	}

	private bool IsResetPaintDisplayed()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return false;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		foreach (int paintTargetPartTypeId in GetPaintTargetPartTypeIds())
		{
			int partId = suitData.GetPartId(paintTargetPartTypeId);
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
			if (!partConfig.HasValue || GetCurrentChroma(partId) != 0)
			{
				return false;
			}
			int[] resetZoneColors = GetResetZoneColors(partId, partConfig.Value);
			for (int i = 0; i < resetZoneColors.Length; i++)
			{
				int zoneId = i + 1;
				int num = ((resetZoneColors[i] != 0) ? resetZoneColors[i] : MechaSystemUtil.GetDefaultZoneColorId(partConfig.Value, zoneId));
				if (GetCurrentZoneColor(partId, zoneId) != num)
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool IsChromaVisible(int chromaId)
	{
		if (ViewModel == null)
		{
			return false;
		}
		int modelId = ViewModel.ModelId;
		MechaSuitData suitData = ViewModel.GetSuitData();
		if (!IsMultiSelect)
		{
			return IsChromaVisibleForPart(modelId, suitData, (int)CurPartType, chromaId);
		}
		foreach (int multiSelectedType in MultiSelectedTypes)
		{
			if (!IsChromaVisibleForPart(modelId, suitData, multiSelectedType, chromaId))
			{
				return false;
			}
		}
		return true;
	}

	private bool IsChromaVisibleForPart(int modelId, MechaSuitData suitData, int partTypeId, int chromaId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(suitData.GetPartId(partTypeId));
		if (MechaSystemUtil.CanChromaPart(modelId, partConfig))
		{
			return MechaSystemUtil.IsChromaAvailable(modelId, partConfig.Value, chromaId);
		}
		return true;
	}

	private bool IsChromaSelectable(int chromaId)
	{
		if (ViewModel == null)
		{
			return false;
		}
		int modelId = ViewModel.ModelId;
		MechaSuitData suitData = ViewModel.GetSuitData();
		if (!IsMultiSelect)
		{
			return IsChromaSelectableForPart(modelId, suitData, (int)CurPartType, chromaId);
		}
		foreach (int multiSelectedType in MultiSelectedTypes)
		{
			if (!IsChromaSelectableForPart(modelId, suitData, multiSelectedType, chromaId))
			{
				return false;
			}
		}
		return MultiSelectedTypes.Count > 0;
	}

	private bool IsChromaSelectableForPart(int modelId, MechaSuitData suitData, int partTypeId, int chromaId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(suitData.GetPartId(partTypeId));
		if (partConfig.HasValue && MechaSystemUtil.CanChromaPart(modelId, partConfig))
		{
			return MechaSystemUtil.IsChromaAvailable(modelId, partConfig.Value, chromaId);
		}
		return false;
	}

	private int GetColorPartTypeId()
	{
		if (!IsMultiSelect)
		{
			return (int)CurPartType;
		}
		int num = 0;
		foreach (int multiSelectedType in MultiSelectedTypes)
		{
			if (num == 0 || multiSelectedType < num)
			{
				num = multiSelectedType;
			}
		}
		if (num == 0)
		{
			return (int)CurPartType;
		}
		return num;
	}

	private bool IsDyeColorUsable(int partTypeId, MechaPart partConfig, int zoneId, int dyeColorId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel != null && MechaSystemModel.Instance.GetDiyData().IsDyeColorOwned(dyeColorId))
		{
			return MechaSystemUtil.IsDyeColorAvailable(ViewModel.ModelId, partConfig, zoneId, dyeColorId);
		}
		return false;
	}

	private List<MechaPartPaintDyeColorItemData> BuildDyeColorList(int zoneId, Nullable colorPartConfig)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		List<MechaPartPaintDyeColorItemData> list = new List<MechaPartPaintDyeColorItemData>();
		if (ViewModel == null)
		{
			return list;
		}
		if (IsMultiSelect)
		{
			return BuildMultiDyeColorList(zoneId);
		}
		if (!colorPartConfig.HasValue)
		{
			return list;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		int partId = suitData.GetPartId((int)CurPartType);
		int currentZoneColor = GetCurrentZoneColor(partId, zoneId);
		int defaultZoneColorId = MechaSystemUtil.GetDefaultZoneColorId(colorPartConfig.Value, zoneId);
		list.Add(new MechaPartPaintDyeColorItemData
		{
			ZoneId = zoneId,
			DyeColorId = 0,
			ColorValue = "585858",
			IsSelected = (currentZoneColor != 0 && currentZoneColor == defaultZoneColorId),
			IsDefault = true,
			IsOwned = true,
			IsBanned = false
		});
		MechaSystemConfig instance = MechaSystemConfig.Instance;
		MechaPart value = colorPartConfig.Value;
		IReadOnlyList<MechaDyeColor> dyeColorConfigList = instance.GetDyeColorConfigList(value.PartTypeId, zoneId);
		if (dyeColorConfigList == null)
		{
			return list;
		}
		List<MechaPartPaintDyeColorItemData> list2 = new List<MechaPartPaintDyeColorItemData>();
		List<MechaPartPaintDyeColorItemData> list3 = new List<MechaPartPaintDyeColorItemData>();
		HashSet<int> hashSet = new HashSet<int> { defaultZoneColorId };
		value = colorPartConfig.Value;
		HashSet<int> otherPartDefaultDyeColorIds = MechaSystemUtil.GetOtherPartDefaultDyeColorIds(value.Id);
		for (int i = 0; i < dyeColorConfigList.Count; i++)
		{
			MechaDyeColor val = dyeColorConfigList[i];
			if (!otherPartDefaultDyeColorIds.Contains(val.Id) && IsDyeColorUsable((int)CurPartType, colorPartConfig.Value, zoneId, val.Id) && hashSet.Add(val.Id))
			{
				bool flag = MechaSystemUtil.GetDyeConflictZoneId(suitData, partId, zoneId, val.Id) != 0;
				MechaPartPaintDyeColorItemData item = new MechaPartPaintDyeColorItemData
				{
					ZoneId = zoneId,
					DyeColorId = val.Id,
					ColorValue = (val.ColorValue ?? string.Empty),
					IsSelected = (currentZoneColor == val.Id),
					IsDefault = false,
					IsOwned = true,
					IsBanned = flag
				};
				if (flag)
				{
					list3.Add(item);
				}
				else
				{
					list2.Add(item);
				}
			}
		}
		list.AddRange(list2);
		list.AddRange(list3);
		return list;
	}

	private List<MechaPartPaintDyeColorItemData> BuildMultiDyeColorList(int zoneId)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		List<MechaPartPaintDyeColorItemData> list = new List<MechaPartPaintDyeColorItemData>();
		if (ViewModel == null)
		{
			return list;
		}
		bool flag = IsMultiDefaultZoneColorSelected(zoneId);
		list.Add(new MechaPartPaintDyeColorItemData
		{
			ZoneId = zoneId,
			DyeColorId = 0,
			ColorValue = "585858",
			IsSelected = flag,
			IsDefault = true,
			IsOwned = true,
			IsBanned = false
		});
		List<int> list2 = new List<int>(MultiSelectedTypes);
		list2.Sort();
		MechaSuitData suitData = ViewModel.GetSuitData();
		List<Dictionary<string, int>> list3 = new List<Dictionary<string, int>>(list2.Count);
		List<MultiDyeColorGroup> list4 = new List<MultiDyeColorGroup>();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int i = 0; i < list2.Count; i++)
		{
			Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
			list3.Add(dictionary2);
			int partId = suitData.GetPartId(list2[i]);
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
			IReadOnlyList<MechaDyeColor> dyeColorConfigList = MechaSystemConfig.Instance.GetDyeColorConfigList(list2[i], zoneId);
			if (!partConfig.HasValue || dyeColorConfigList == null)
			{
				continue;
			}
			HashSet<int> otherPartDefaultDyeColorIds = MechaSystemUtil.GetOtherPartDefaultDyeColorIds(partId);
			string partDefaultColorKey = GetPartDefaultColorKey(partConfig.Value, zoneId);
			for (int j = 0; j < dyeColorConfigList.Count; j++)
			{
				MechaDyeColor val = dyeColorConfigList[j];
				if (otherPartDefaultDyeColorIds.Contains(val.Id) || !IsDyeColorUsable(list2[i], partConfig.Value, zoneId, val.Id))
				{
					continue;
				}
				string dyeColorKey = GetDyeColorKey(val.Id, val.ColorValue);
				if (!dictionary2.ContainsKey(dyeColorKey))
				{
					dictionary2[dyeColorKey] = val.Id;
					if ((partDefaultColorKey.Length <= 0 || !(dyeColorKey == partDefaultColorKey)) && !dictionary.ContainsKey(dyeColorKey))
					{
						dictionary[dyeColorKey] = list4.Count;
						list4.Add(new MultiDyeColorGroup
						{
							Key = dyeColorKey,
							ColorValue = (val.ColorValue ?? string.Empty)
						});
					}
				}
			}
		}
		List<MechaPartPaintDyeColorItemData> list5 = new List<MechaPartPaintDyeColorItemData>();
		List<MechaPartPaintDyeColorItemData> list6 = new List<MechaPartPaintDyeColorItemData>();
		for (int k = 0; k < list4.Count; k++)
		{
			MultiDyeColorGroup multiDyeColorGroup = list4[k];
			int num = 0;
			bool flag2 = true;
			bool flag3 = true;
			bool flag4 = true;
			for (int l = 0; l < list2.Count; l++)
			{
				if (!list3[l].TryGetValue(multiDyeColorGroup.Key, out var value))
				{
					flag2 = false;
					continue;
				}
				if (num == 0)
				{
					num = value;
				}
				int partId2 = suitData.GetPartId(list2[l]);
				flag3 &= MechaSystemUtil.GetDyeConflictZoneId(suitData, partId2, zoneId, value) == 0;
				flag4 &= GetCurrentDyeColorKey(partId2, zoneId) == multiDyeColorGroup.Key;
			}
			MechaPartPaintDyeColorItemData mechaPartPaintDyeColorItemData = new MechaPartPaintDyeColorItemData
			{
				ZoneId = zoneId,
				DyeColorId = num,
				ColorValue = multiDyeColorGroup.ColorValue,
				IsSelected = ((flag2 & flag4) && !flag),
				IsDefault = false,
				IsOwned = true,
				IsBanned = (!flag2 || !flag3)
			};
			if (mechaPartPaintDyeColorItemData.IsBanned)
			{
				list6.Add(mechaPartPaintDyeColorItemData);
			}
			else
			{
				list5.Add(mechaPartPaintDyeColorItemData);
			}
		}
		list.AddRange(list5);
		list.AddRange(list6);
		return list;
	}

	private bool IsMultiDefaultZoneColorSelected(int zoneId)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return false;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		foreach (int multiSelectedType in MultiSelectedTypes)
		{
			int partId = suitData.GetPartId(multiSelectedType);
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
			if (!partConfig.HasValue)
			{
				return false;
			}
			int currentZoneColor = GetCurrentZoneColor(partId, zoneId);
			if (currentZoneColor == 0 || currentZoneColor != MechaSystemUtil.GetDefaultZoneColorId(partConfig.Value, zoneId))
			{
				return false;
			}
		}
		return MultiSelectedTypes.Count > 0;
	}

	private static string GetPartDefaultColorKey(MechaPart partConfig, int zoneId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		int defaultZoneColorId = MechaSystemUtil.GetDefaultZoneColorId(partConfig, zoneId);
		if (defaultZoneColorId == 0)
		{
			return string.Empty;
		}
		Nullable dyeColorConfig = MechaSystemConfig.Instance.GetDyeColorConfig(defaultZoneColorId);
		object colorValue;
		if (!dyeColorConfig.HasValue)
		{
			colorValue = null;
		}
		else
		{
			MechaDyeColor valueOrDefault = dyeColorConfig.GetValueOrDefault();
			colorValue = valueOrDefault.ColorValue;
		}
		return GetDyeColorKey(defaultZoneColorId, (string?)colorValue);
	}

	private string GetCurrentDyeColorKey(int partId, int zoneId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		int currentZoneColor = GetCurrentZoneColor(partId, zoneId);
		if (currentZoneColor == 0)
		{
			return string.Empty;
		}
		Nullable dyeColorConfig = MechaSystemConfig.Instance.GetDyeColorConfig(currentZoneColor);
		object colorValue;
		if (!dyeColorConfig.HasValue)
		{
			colorValue = null;
		}
		else
		{
			MechaDyeColor valueOrDefault = dyeColorConfig.GetValueOrDefault();
			colorValue = valueOrDefault.ColorValue;
		}
		return GetDyeColorKey(currentZoneColor, (string?)colorValue);
	}

	private int FindDyeColorIdByValue(int partTypeId, MechaPart partConfig, int zoneId, string colorValue)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MechaDyeColor> dyeColorConfigList = MechaSystemConfig.Instance.GetDyeColorConfigList(partTypeId, zoneId);
		if (dyeColorConfigList == null || ViewModel == null)
		{
			return 0;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		string dyeColorKey = GetDyeColorKey(0, colorValue);
		HashSet<int> otherPartDefaultDyeColorIds = MechaSystemUtil.GetOtherPartDefaultDyeColorIds(partConfig.Id);
		for (int i = 0; i < dyeColorConfigList.Count; i++)
		{
			MechaDyeColor val = dyeColorConfigList[i];
			if (!otherPartDefaultDyeColorIds.Contains(val.Id) && !(GetDyeColorKey(val.Id, val.ColorValue) != dyeColorKey) && IsDyeColorUsable(partTypeId, partConfig, zoneId, val.Id) && MechaSystemUtil.GetDyeConflictZoneId(suitData, partConfig.Id, zoneId, val.Id) == 0)
			{
				return val.Id;
			}
		}
		return 0;
	}

	private static string GetDyeColorKey(int dyeColorId, string? colorValue)
	{
		string text = NormalizeDyeColorValue(colorValue);
		if (text.Length > 0)
		{
			return text;
		}
		if (dyeColorId == 0)
		{
			return string.Empty;
		}
		return "#" + dyeColorId;
	}

	private static string NormalizeDyeColorValue(string? colorValue)
	{
		if (string.IsNullOrWhiteSpace(colorValue))
		{
			return string.Empty;
		}
		string text = colorValue.Trim();
		return ((text[0] == '#') ? text.Substring(1) : text).ToUpperInvariant();
	}

	private int GetCurrentZoneColor(int partId, int zoneId)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		MechaPartPaintData mechaPartPaintData = ViewModel?.GetSuitData().GetPartPaint(partId);
		if (mechaPartPaintData != null && mechaPartPaintData.GetChromaId() != 0)
		{
			return 0;
		}
		int num = mechaPartPaintData?.GetZoneColor(zoneId) ?? 0;
		if (num != 0)
		{
			return num;
		}
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (!partConfig.HasValue)
		{
			return 0;
		}
		return MechaSystemUtil.GetDefaultZoneColorId(partConfig.Value, zoneId);
	}

	private int[] GetCurrentZoneColors(int partId)
	{
		int[] array = new int[MechaSystemUtil.GetDyeZoneCount()];
		int[] array2 = ViewModel?.GetSuitData().GetPartPaint(partId)?.GetZoneColors();
		if (array2 != null)
		{
			Array.Copy(array2, array, Math.Min(array2.Length, array.Length));
		}
		return array;
	}

	private void OnClickDyeColor(MechaPartPaintDyeColorItemData data)
	{
		if (IsMultiSelect)
		{
			ApplyDyeMulti(data);
		}
		else
		{
			ApplyDyeSingle(data);
		}
	}

	private void OnClickUnavailableDyeColor(MechaPartPaintDyeColorItemData data)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		if (IsMultiSelect)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MechaDiy_DyeMultiUnusableTips");
			return;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		int dyeConflictZoneId = MechaSystemUtil.GetDyeConflictZoneId(suitData, suitData.GetPartId((int)CurPartType), data.ZoneId, data.DyeColorId);
		if (dyeConflictZoneId == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MechaDiy_DyeUnusableTips");
			return;
		}
		ScrollingTipsController instance = ScrollingTipsController.Instance;
		object[] array = new object[2];
		Nullable dyeZoneConfig = MechaSystemConfig.Instance.GetDyeZoneConfig(data.ZoneId);
		object textKey;
		MechaDyeZone valueOrDefault;
		if (!dyeZoneConfig.HasValue)
		{
			textKey = null;
		}
		else
		{
			valueOrDefault = dyeZoneConfig.GetValueOrDefault();
			textKey = valueOrDefault.Name;
		}
		array[0] = new TableTextArgNew((string?)textKey);
		dyeZoneConfig = MechaSystemConfig.Instance.GetDyeZoneConfig(dyeConflictZoneId);
		object textKey2;
		if (!dyeZoneConfig.HasValue)
		{
			textKey2 = null;
		}
		else
		{
			valueOrDefault = dyeZoneConfig.GetValueOrDefault();
			textKey2 = valueOrDefault.Name;
		}
		array[1] = new TableTextArgNew((string?)textKey2);
		instance.ShowTipsByTextId("MechaDiy_DyeConflictZoneTips", array);
	}

	private void ApplyDyeSingle(MechaPartPaintDyeColorItemData data)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		int zoneId = data.ZoneId;
		MechaSuitData suitData = ViewModel.GetSuitData();
		int partId = suitData.GetPartId((int)CurPartType);
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (!partConfig.HasValue)
		{
			return;
		}
		if (data.IsDefault)
		{
			if (!MechaSystemUtil.CanDyePart(ViewModel.ModelId, partConfig))
			{
				return;
			}
		}
		else if (!IsDyeColorUsable((int)CurPartType, partConfig.Value, zoneId, data.DyeColorId))
		{
			return;
		}
		int num = (data.IsDefault ? MechaSystemUtil.GetDefaultZoneColorId(partConfig.Value, zoneId) : data.DyeColorId);
		if (GetCurrentZoneColor(partId, zoneId) != num)
		{
			suitData.GetOrCreatePartPaint(partId).SetZoneColor(zoneId, num);
			ViewModel.ApplyPartToModel(CurPartType);
			RefreshPaintLists();
		}
	}

	private void ApplyDyeMulti(MechaPartPaintDyeColorItemData data)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		int zoneId = data.ZoneId;
		int modelId = ViewModel.ModelId;
		MechaSuitData suitData = ViewModel.GetSuitData();
		foreach (int multiSelectedType in MultiSelectedTypes)
		{
			int partId = suitData.GetPartId(multiSelectedType);
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
			if (!partConfig.HasValue)
			{
				continue;
			}
			int num;
			if (data.IsDefault)
			{
				if (!MechaSystemUtil.CanDyePart(modelId, partConfig))
				{
					continue;
				}
				num = MechaSystemUtil.GetDefaultZoneColorId(partConfig.Value, zoneId);
			}
			else
			{
				num = FindDyeColorIdByValue(multiSelectedType, partConfig.Value, zoneId, data.ColorValue);
				if (num == 0)
				{
					continue;
				}
			}
			if (GetCurrentZoneColor(partId, zoneId) != num)
			{
				suitData.GetOrCreatePartPaint(partId).SetZoneColor(zoneId, num);
				ViewModel.ApplyPartToModel((EMechaPartType)multiSelectedType);
			}
		}
		RefreshPaintLists();
	}

	private void OnClickChroma(int chromaId)
	{
		if (chromaId == 0)
		{
			ApplyChromaReset();
		}
		else
		{
			if (ViewModel == null || !MechaSystemUtil.IsChromaOwned(chromaId))
			{
				return;
			}
			int modelId = ViewModel.ModelId;
			MechaSuitData suitData = ViewModel.GetSuitData();
			foreach (int paintTargetPartTypeId in GetPaintTargetPartTypeIds())
			{
				if (IsChromaSelectableForPart(modelId, suitData, paintTargetPartTypeId, chromaId))
				{
					int partId = suitData.GetPartId(paintTargetPartTypeId);
					if (GetCurrentChroma(partId) != chromaId)
					{
						RecordDyeBeforeChroma(partId);
						suitData.GetOrCreatePartPaint(partId).SetChromaId(chromaId);
						ViewModel.ApplyPartToModel((EMechaPartType)paintTargetPartTypeId);
					}
				}
			}
			RefreshPaintLists();
		}
	}

	private void ApplyChromaReset()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		foreach (int paintTargetPartTypeId in GetPaintTargetPartTypeIds())
		{
			int partId = suitData.GetPartId(paintTargetPartTypeId);
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
			if (partConfig.HasValue)
			{
				int[] resetZoneColors = GetResetZoneColors(partId, partConfig.Value);
				MechaPartPaintData orCreatePartPaint = suitData.GetOrCreatePartPaint(partId);
				orCreatePartPaint.SetChromaId(0);
				orCreatePartPaint.SetZoneColors(resetZoneColors);
				ViewModel.ApplyPartToModel((EMechaPartType)paintTargetPartTypeId);
			}
		}
		RefreshPaintLists();
	}

	private void OnFilterSelectionChange(List<EMechaPartType> selectedTypes)
	{
		StopZoneHighlight();
		MultiSelectedTypes.Clear();
		for (int i = 0; i < selectedTypes.Count; i++)
		{
			MultiSelectedTypes.Add((int)selectedTypes[i]);
		}
		if (!IsMultiSelect && MultiSelectedTypes.Count == 1)
		{
			foreach (int multiSelectedType in MultiSelectedTypes)
			{
				ApplySinglePartType((EMechaPartType)multiSelectedType);
			}
		}
		RefreshPaintLists(rebuild: true);
		if (!IsMultiSelect)
		{
			PartTypeChangeCallback?.Invoke(CurPartType);
		}
		MultiSelectCallback?.Invoke(IsMultiSelect);
	}

	private void OnClickSavePreset()
	{
		SaveCallback?.Invoke();
	}

	private MechaPartPaintTypeItem CreatePartTypeItem()
	{
		MechaPartPaintTypeItem mechaPartPaintTypeItem = new MechaPartPaintTypeItem();
		mechaPartPaintTypeItem.SetClickCallback(OnClickPartType);
		mechaPartPaintTypeItem.SetUnsupportedCallback(ShowUnsupportedPaintTips);
		return mechaPartPaintTypeItem;
	}

	private MechaPartPaintDyeZoneItem CreateDyeZoneItem()
	{
		MechaPartPaintDyeZoneItem mechaPartPaintDyeZoneItem = new MechaPartPaintDyeZoneItem();
		mechaPartPaintDyeZoneItem.SetDyeColorClickCallback(OnClickDyeColor);
		mechaPartPaintDyeZoneItem.SetBannedClickCallback(OnClickUnavailableDyeColor);
		mechaPartPaintDyeZoneItem.SetZoneHoverCallback(OnDyeZoneHover, OnDyeZoneUnhover);
		return mechaPartPaintDyeZoneItem;
	}

	private void OnDyeZoneHover(int zoneId)
	{
		if (zoneId != HighlightZoneId)
		{
			HighlightZoneId = zoneId;
			MechaSystemUtil.PlayPartZoneHighlight(ViewModel?.UiModelHandle, GetPaintTargetPartTypeIds(), zoneId);
		}
	}

	private void OnDyeZoneUnhover(int zoneId)
	{
		if (zoneId == HighlightZoneId)
		{
			StopZoneHighlight();
		}
	}

	private void OnNavigationFocusChange()
	{
		TsUiNavigationBehaviorListener currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener == null || DyeZoneScrollView == null)
		{
			return;
		}
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = UiNavigationLogic.FindUpNavigationListener(((UActorComponent)currentNavigationFocusListener).GetOwner());
		if (tsUiNavigationBehaviorListener == null)
		{
			return;
		}
		List<MechaPartPaintDyeZoneItem> scrollItemList = DyeZoneScrollView.GetScrollItemList();
		for (int i = 0; i < scrollItemList.Count; i++)
		{
			if (scrollItemList[i].GetNavigationListener() == tsUiNavigationBehaviorListener)
			{
				NavigationGroup navigationGroup = tsUiNavigationBehaviorListener.GetNavigationGroup();
				if (navigationGroup != null && navigationGroup.SelectableMemory)
				{
					navigationGroup.LastSelectListener = tsUiNavigationBehaviorListener;
				}
				break;
			}
		}
	}

	private void StopZoneHighlight()
	{
		if (HighlightZoneId != 0)
		{
			HighlightZoneId = 0;
			MechaSystemUtil.StopPartZoneHighlight(ViewModel?.UiModelHandle);
		}
	}

	private MechaPartPaintChromaItem CreateChromaItem()
	{
		MechaPartPaintChromaItem mechaPartPaintChromaItem = new MechaPartPaintChromaItem();
		mechaPartPaintChromaItem.SetClickCallback(OnClickChroma);
		return mechaPartPaintChromaItem;
	}
}

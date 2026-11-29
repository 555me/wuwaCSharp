using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.MechaSystem.View;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MechaPartPaintPanel : UiPanelBase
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
		BlurRoot
	}

	private sealed class MultiDyeColorGroup
	{
		public string Key = string.Empty;

		public string ColorValue = string.Empty;
	}

	private class PartPaintSnapshot
	{
		public EMechaPartType PartType;

		public int PartId;

		public int ChromaId;

		public int[] ZoneColors;

		public int[]? PreviewZoneColors;

		public PartPaintSnapshot(EMechaPartType partType, int partId)
		{
			PartType = partType;
			PartId = partId;
			ZoneColors = new int[MechaSystemUtil.GetDyeZoneCount()];
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaPartPaintPanel _003C_003E4__this;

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
			MechaPartPaintPanel mechaPartPaintPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					UUIItem? item = mechaPartPaintPanel.GetItem(0);
					AActor actor = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					mechaPartPaintPanel.Filter = new MechaPartPaintFilter();
					val2 = mechaPartPaintPanel.Filter.CreateThenShowByActorAsync(actor);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val, ref this);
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
					mechaPartPaintPanel.ChromaFuncItem.SetFuncClickCallback(mechaPartPaintPanel.OnClickPaintFunc);
					break;
					IL_014e:
					val.GetResult();
					mechaPartPaintPanel.SingleDyeFuncItem.SetFuncClickCallback(mechaPartPaintPanel.OnClickPaintFunc);
					if (!MechaSystemConfig.Instance.PaintChromaEnabled)
					{
						break;
					}
					mechaPartPaintPanel.DyeFuncItem = new MechaPartPaintFuncItem();
					val2 = mechaPartPaintPanel.DyeFuncItem.CreateThenShowByActorAsync(((UActorComponent)mechaPartPaintPanel.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_01f1;
					IL_00a3:
					val.GetResult();
					mechaPartPaintPanel.Filter.SetSelectionChangeCallback(mechaPartPaintPanel.OnFilterSelectionChange);
					mechaPartPaintPanel.Filter.SetUnsupportedCallback(mechaPartPaintPanel.ShowUnsupportedPaintTips);
					mechaPartPaintPanel.SingleDyeFuncItem = new MechaPartPaintFuncItem();
					val2 = mechaPartPaintPanel.SingleDyeFuncItem.CreateThenShowByActorAsync(((UActorComponent)mechaPartPaintPanel.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_014e;
					IL_01f1:
					val.GetResult();
					mechaPartPaintPanel.DyeFuncItem.SetFuncClickCallback(mechaPartPaintPanel.OnClickPaintFunc);
					mechaPartPaintPanel.ChromaFuncItem = new MechaPartPaintFuncItem();
					val2 = mechaPartPaintPanel.ChromaFuncItem.CreateThenShowByActorAsync(((UActorComponent)mechaPartPaintPanel.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_0282;
				}
				mechaPartPaintPanel.RefreshPaintFuncLayout(chromaSupported: false);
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
	private struct _003CPlayObtainButtonOutAsync_003Ed__105 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaPartPaintPanel _003C_003E4__this;

		public int animVersion;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaPartPaintPanel mechaPartPaintPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mechaPartPaintPanel.PanelSequence.PlaySequenceAsync("Shop_Out");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayObtainButtonOutAsync_003Ed__105>(ref val2, ref this);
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
				if (!mechaPartPaintPanel.IsDestroyOrDestroying && animVersion == mechaPartPaintPanel.ObtainButtonAnimVersion)
				{
					UUIButtonComponent? button = mechaPartPaintPanel.GetButton(10);
					if (button != null)
					{
						UUIItem val3 = ((ULGUIBehaviour)button).RootUIComp.Get();
						if (val3 != null)
						{
							val3.SetUIActive(false);
						}
					}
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

	private MechaPartRootViewModel? ViewModel;

	private EMechaPartType CurPartType = EMechaPartType.Head;

	private readonly HashSet<int> MultiSelectedTypes = new HashSet<int>();

	private readonly Dictionary<int, int[]> PreviewZoneColors = new Dictionary<int, int[]>();

	private readonly Dictionary<int, int> PreviewChromaIds = new Dictionary<int, int>();

	private int CurSelectedDyeColorId;

	private int CurSelectedChromaId;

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

	private Action? CloseCallback;

	private Action<EMechaPartType>? PartTypeChangeCallback;

	private Action<bool>? MultiSelectCallback;

	private Action? PreviewStateChangeCallback;

	private Action? ObtainAction;

	private EMechaPaintFunc CurPaintFunc = EMechaPaintFunc.Dye;

	private MechaDiyPanelSequence? PanelSequence;

	private bool? IsObtainButtonShown;

	private int ObtainButtonAnimVersion;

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
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (10, new Action(OnClickObtain)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__33))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__33>(ref obj);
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
		RefreshObtainButton();
		PanelSequence = new MechaDiyPanelSequence(GetRootItem());
	}

	protected override void OnBeforeShow()
	{
		PlayStartSequence();
	}

	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return PlayCloseSequenceAsync();
	}

	protected override void OnBeforeHide()
	{
		StopZoneHighlight();
		RestoreAllPreviewPaint();
	}

	protected override void OnBeforeDestroy()
	{
		PanelSequence?.Clear();
		PanelSequence = null;
		PartTypeLayout = null;
		DyeZoneScrollView = null;
		ChromaScrollView = null;
		DyeZoneAnimController = null;
		ChromaAnimController = null;
		Filter = null;
		DyeFuncItem = null;
		ChromaFuncItem = null;
		SingleDyeFuncItem = null;
		PartTypeDataList.Clear();
		DyeZoneDataList.Clear();
		ChromaDataList.Clear();
		PreviewZoneColors.Clear();
		PreviewChromaIds.Clear();
		MultiSelectedTypes.Clear();
		CurSelectedDyeColorId = 0;
		CurSelectedChromaId = 0;
		ViewModel = null;
		CloseCallback = null;
		PartTypeChangeCallback = null;
		MultiSelectCallback = null;
		PreviewStateChangeCallback = null;
		ObtainAction = null;
	}

	public void SetCloseCallback(Action callback)
	{
		CloseCallback = callback;
	}

	public void SetPartTypeChangeCallback(Action<EMechaPartType> callback)
	{
		PartTypeChangeCallback = callback;
	}

	public void SetMultiSelectCallback(Action<bool> callback)
	{
		MultiSelectCallback = callback;
	}

	public void SetPreviewStateChangeCallback(Action callback)
	{
		PreviewStateChangeCallback = callback;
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

	public void Close()
	{
		CloseCallback?.Invoke();
	}

	public void RefreshByData(MechaPartRootViewModel viewModel)
	{
		ViewModel = viewModel;
		CurPartType = viewModel.PartType;
		MechaSystemModel.Instance.MarkPartTypePaintRedDotViewed(viewModel.MechaId, (int)CurPartType);
		MultiSelectedTypes.Clear();
		PreviewZoneColors.Clear();
		PreviewChromaIds.Clear();
		CurSelectedDyeColorId = 0;
		CurSelectedChromaId = 0;
		int partId = viewModel.GetSuitData().GetPartId((int)CurPartType);
		CurPaintFunc = ((!IsChromaSupported() || GetDisplayedChroma((int)CurPartType, partId) == 0) ? EMechaPaintFunc.Dye : EMechaPaintFunc.Chroma);
		RefreshPaintFuncItems();
		Filter?.RefreshByData(viewModel, (int)CurPartType);
		RefreshPaintLists();
	}

	public EMechaPaintFunc GetCurPaintFunc()
	{
		return CurPaintFunc;
	}

	public bool HasPreviewedPaint()
	{
		if (PreviewZoneColors.Count <= 0)
		{
			return PreviewChromaIds.Count > 0;
		}
		return true;
	}

	public void ResetAllPartPaint(bool toDefault)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		int mechaId = ViewModel.MechaId;
		MechaSuitData suitData = ViewModel.GetSuitData();
		List<(int, IReadOnlyList<int>, int)> list = new List<(int, IReadOnlyList<int>, int)>();
		List<PartPaintSnapshot> snapshots = new List<PartPaintSnapshot>();
		for (int i = 1; i <= 5; i++)
		{
			EMechaPartType partType = (EMechaPartType)i;
			if (ViewModel.GetPreviewedPartId(partType) != 0)
			{
				continue;
			}
			int partId = suitData.GetPartId(i);
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
			if (!partConfig.HasValue || !TryBuildResetPaint(mechaId, partType, partId, partConfig.Value, toDefault, out int chromaId, out int[] zoneColors))
			{
				continue;
			}
			if (IsPartPaintApplied(partId, chromaId, zoneColors))
			{
				PreviewZoneColors.Remove(i);
				PreviewChromaIds.Remove(i);
				ViewModel.ApplyPartToModel(partType, partId);
				continue;
			}
			snapshots.Add(SnapshotPartPaint(partType, partId));
			list.Add((partId, BuildRequestZoneColors(zoneColors), chromaId));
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
			PreviewZoneColors.Remove(i);
			PreviewChromaIds.Remove(i);
			ViewModel.ApplyPartToModel(partType, partId);
		}
		CurSelectedDyeColorId = 0;
		CurSelectedChromaId = 0;
		RefreshPaintLists();
		if (list.Count > 0)
		{
			MechaSystemController.Instance.RequestPaintParts(mechaId, list, (bool isSuccess) =>
			{
				OnPaintFinish(isSuccess, snapshots);
			});
		}
	}

	private bool TryBuildResetPaint(int modelId, EMechaPartType partType, int partId, MechaPart partConfig, bool toDefault, out int chromaId, out int[]? zoneColors)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		chromaId = 0;
		zoneColors = null;
		if (!toDefault)
		{
			MechaPartPaintSnapshot mechaPartPaintSnapshot = ViewModel?.GetInitialPaint(partType);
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
			zoneColors = GetDisplayedZoneColors((int)partType, partId);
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
			RefreshPaintLists();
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
			return MechaSystemUtil.CanChromaPart(ViewModel.MechaId, MechaSystemConfig.Instance.GetPartConfig(suitData.GetPartId((int)CurPartType)));
		}
		foreach (int multiSelectedType in MultiSelectedTypes)
		{
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(suitData.GetPartId(multiSelectedType));
			if (!MechaSystemUtil.CanChromaPart(ViewModel.MechaId, partConfig))
			{
				return false;
			}
		}
		return true;
	}

	private void RefreshPartTypeList()
	{
		if (ViewModel == null)
		{
			return;
		}
		PartTypeDataList.Clear();
		for (int i = 1; i <= 5; i++)
		{
			if (MechaSystemConfig.Instance.GetPartTypeConfig(i).HasValue)
			{
				PartTypeDataList.Add(new MechaPartPaintTypeItemData
				{
					PartType = (EMechaPartType)i,
					SupportPaint = ViewModel.CanPaintPartType((EMechaPartType)i),
					IsSelected = (IsMultiSelect ? MultiSelectedTypes.Contains(i) : (i == (int)CurPartType)),
					IsInteractive = !IsMultiSelect,
					EditTagState = ViewModel.GetPartTypePaintEditTagState((EMechaPartType)i, PreviewZoneColors.GetValueOrDefault(i), PreviewChromaIds.TryGetValue(i, out var value) ? new int?(value) : ((int?)null)),
					HasRedDot = MechaSystemModel.Instance.HasPartTypePaintRedDot(ViewModel.MechaId, i)
				});
			}
		}
		if (PartTypeDataList.Count > 0)
		{
			List<MechaPartPaintTypeItemData> partTypeDataList = PartTypeDataList;
			partTypeDataList[partTypeDataList.Count - 1].IsLast = true;
		}
		PartTypeLayout?.RefreshByData(PartTypeDataList);
	}

	public void RefreshRedDot()
	{
		RefreshPartTypeList();
	}

	private void OnClickPartType(EMechaPartType partType)
	{
		if (ViewModel != null && !IsMultiSelect && partType != CurPartType)
		{
			ApplySinglePartType(partType);
			Filter?.SetSingleSelectType((int)partType);
			RefreshPaintLists();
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
			MechaSystemModel.Instance.MarkPartTypePaintRedDotViewed(ViewModel.MechaId, (int)partType);
		}
		CurSelectedDyeColorId = 0;
		CurSelectedChromaId = 0;
	}

	private void ShowUnsupportedPaintTips()
	{
		ScrollingTipsController.Instance.ShowTipsByTextId("MechaDiy_PaintUnsupportedTips");
	}

	private void RefreshPaintLists()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(suitData.GetPartId(GetColorPartTypeId()));
		bool supportDye = MechaSystemUtil.CanDyePart(ViewModel.MechaId, partConfig);
		DyeZoneDataList.Clear();
		IReadOnlyList<MechaDyeZone> dyeZoneConfigList = MechaSystemConfig.Instance.GetDyeZoneConfigList();
		if (dyeZoneConfigList != null)
		{
			List<MechaDyeZone> list = new List<MechaDyeZone>(dyeZoneConfigList);
			list.Sort((MechaDyeZone left, MechaDyeZone right) => left.Id.CompareTo(right.Id));
			for (int num = 0; num < list.Count; num++)
			{
				MechaDyeZone val = list[num];
				int id = val.Id;
				DyeZoneDataList.Add(new MechaPartPaintDyeZoneItemData
				{
					ZoneId = id,
					SupportDye = supportDye,
					Colors = BuildDyeColorList(id, partConfig)
				});
			}
		}
		DyeZoneScrollView?.RefreshByData(DyeZoneDataList);
		RefreshPaintFuncLayout(IsChromaSupported());
		RefreshChromaList();
		RefreshObtainButton();
		RefreshPartTypeList();
		PreviewStateChangeCallback?.Invoke();
	}

	private void RefreshChromaList()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		int colorPartTypeId = GetColorPartTypeId();
		int partId = suitData.GetPartId(colorPartTypeId);
		int? num = (IsMultiSelect ? GetMultiCommonChromaId() : new int?(GetDisplayedChroma(colorPartTypeId, partId)));
		ChromaDataList.Clear();
		ChromaDataList.Add(new MechaPartPaintChromaItemData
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
				if (IsChromaVisible(id))
				{
					ChromaDataList.Add(new MechaPartPaintChromaItemData
					{
						ChromaId = id,
						IsSelected = (num == id),
						IsOwned = MechaSystemUtil.IsChromaOwned(id),
						IsBanned = !IsChromaSelectable(id)
					});
				}
			}
		}
		ChromaScrollView?.RefreshByData(ChromaDataList);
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
			int displayedChroma = GetDisplayedChroma(multiSelectedType, suitData.GetPartId(multiSelectedType));
			if (!num.HasValue)
			{
				num = displayedChroma;
			}
			else if (num != displayedChroma)
			{
				return null;
			}
		}
		return num;
	}

	private int GetDisplayedChroma(int partTypeId, int partId)
	{
		if (PreviewChromaIds.TryGetValue(partTypeId, out var value))
		{
			return value;
		}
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
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return false;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		foreach (int paintTargetPartTypeId in GetPaintTargetPartTypeIds())
		{
			int partId = suitData.GetPartId(paintTargetPartTypeId);
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
			if (!partConfig.HasValue || GetDisplayedChroma(paintTargetPartTypeId, partId) != 0)
			{
				return false;
			}
			int[] resetZoneColors = GetResetZoneColors(partId, partConfig.Value);
			for (int i = 0; i < resetZoneColors.Length; i++)
			{
				if (GetDisplayedZoneColor(paintTargetPartTypeId, partId, i + 1) != resetZoneColors[i])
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
		int mechaId = ViewModel.MechaId;
		MechaSuitData suitData = ViewModel.GetSuitData();
		if (!IsMultiSelect)
		{
			return IsChromaVisibleForPart(mechaId, suitData, (int)CurPartType, chromaId);
		}
		foreach (int multiSelectedType in MultiSelectedTypes)
		{
			if (!IsChromaVisibleForPart(mechaId, suitData, multiSelectedType, chromaId))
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
		int mechaId = ViewModel.MechaId;
		MechaSuitData suitData = ViewModel.GetSuitData();
		if (!IsMultiSelect)
		{
			return IsChromaSelectableForPart(mechaId, suitData, (int)CurPartType, chromaId);
		}
		foreach (int multiSelectedType in MultiSelectedTypes)
		{
			if (!IsChromaSelectableForPart(mechaId, suitData, multiSelectedType, chromaId))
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

	private List<MechaPartPaintDyeColorItemData> BuildDyeColorList(int zoneId, Nullable colorPartConfig)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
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
		int partId = ViewModel.GetSuitData().GetPartId((int)CurPartType);
		int displayedZoneColor = GetDisplayedZoneColor((int)CurPartType, partId, zoneId);
		int defaultZoneColorId = MechaSystemUtil.GetDefaultZoneColorId(colorPartConfig.Value, zoneId);
		list.Add(new MechaPartPaintDyeColorItemData
		{
			ZoneId = zoneId,
			DyeColorId = 0,
			ColorValue = "585858",
			IsSelected = (displayedZoneColor == defaultZoneColorId),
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
		MechaDiyData diyData = MechaSystemModel.Instance.GetDiyData();
		List<MechaPartPaintDyeColorItemData> list2 = new List<MechaPartPaintDyeColorItemData>();
		List<MechaPartPaintDyeColorItemData> list3 = new List<MechaPartPaintDyeColorItemData>();
		List<MechaPartPaintDyeColorItemData> list4 = new List<MechaPartPaintDyeColorItemData>();
		HashSet<int> hashSet = new HashSet<int> { defaultZoneColorId };
		value = colorPartConfig.Value;
		HashSet<int> otherPartDefaultDyeColorIds = MechaSystemUtil.GetOtherPartDefaultDyeColorIds(value.Id);
		for (int i = 0; i < dyeColorConfigList.Count; i++)
		{
			MechaDyeColor val = dyeColorConfigList[i];
			if (!otherPartDefaultDyeColorIds.Contains(val.Id) && hashSet.Add(val.Id))
			{
				bool flag = diyData.IsDyeColorOwned(val.Id);
				bool flag2 = !IsDyeColorSelectable(zoneId, val.Id);
				MechaPartPaintDyeColorItemData item = new MechaPartPaintDyeColorItemData
				{
					ZoneId = zoneId,
					DyeColorId = val.Id,
					ColorValue = (val.ColorValue ?? string.Empty),
					IsSelected = (displayedZoneColor == val.Id),
					IsDefault = false,
					IsOwned = flag,
					IsBanned = flag2
				};
				if (flag2)
				{
					list4.Add(item);
				}
				else if (flag)
				{
					list2.Add(item);
				}
				else
				{
					list3.Add(item);
				}
			}
		}
		list.AddRange(list2);
		list.AddRange(list3);
		list.AddRange(list4);
		return list;
	}

	private List<MechaPartPaintDyeColorItemData> BuildMultiDyeColorList(int zoneId)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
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
		string multiSharedDefaultColorKey = GetMultiSharedDefaultColorKey(suitData, list2, zoneId);
		List<Dictionary<string, int>> list3 = new List<Dictionary<string, int>>(list2.Count);
		List<MultiDyeColorGroup> list4 = new List<MultiDyeColorGroup>();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int i = 0; i < list2.Count; i++)
		{
			Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
			list3.Add(dictionary2);
			IReadOnlyList<MechaDyeColor> dyeColorConfigList = MechaSystemConfig.Instance.GetDyeColorConfigList(list2[i], zoneId);
			if (dyeColorConfigList == null)
			{
				continue;
			}
			HashSet<int> otherPartDefaultDyeColorIds = MechaSystemUtil.GetOtherPartDefaultDyeColorIds(suitData.GetPartId(list2[i]));
			for (int j = 0; j < dyeColorConfigList.Count; j++)
			{
				MechaDyeColor val = dyeColorConfigList[j];
				if (otherPartDefaultDyeColorIds.Contains(val.Id))
				{
					continue;
				}
				string dyeColorKey = GetDyeColorKey(val.Id, val.ColorValue);
				if (!dictionary2.ContainsKey(dyeColorKey))
				{
					dictionary2[dyeColorKey] = val.Id;
					if ((multiSharedDefaultColorKey.Length <= 0 || !(dyeColorKey == multiSharedDefaultColorKey)) && !dictionary.ContainsKey(dyeColorKey))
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
		MechaDiyData diyData = MechaSystemModel.Instance.GetDiyData();
		List<MechaPartPaintDyeColorItemData> list5 = new List<MechaPartPaintDyeColorItemData>();
		List<MechaPartPaintDyeColorItemData> list6 = new List<MechaPartPaintDyeColorItemData>();
		List<MechaPartPaintDyeColorItemData> list7 = new List<MechaPartPaintDyeColorItemData>();
		for (int k = 0; k < list4.Count; k++)
		{
			MultiDyeColorGroup multiDyeColorGroup = list4[k];
			int num = 0;
			bool flag2 = true;
			bool flag3 = true;
			bool flag4 = true;
			bool flag5 = true;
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
				flag3 &= diyData.IsDyeColorOwned(value);
				flag4 &= IsDyeColorSelectableForPart(zoneId, list2[l], value);
				flag5 &= GetDisplayedDyeColorKey(list2[l], zoneId) == multiDyeColorGroup.Key;
			}
			MechaPartPaintDyeColorItemData mechaPartPaintDyeColorItemData = new MechaPartPaintDyeColorItemData
			{
				ZoneId = zoneId,
				DyeColorId = num,
				ColorValue = multiDyeColorGroup.ColorValue,
				IsSelected = ((flag2 & flag5) && !flag),
				IsDefault = false,
				IsOwned = (flag2 & flag3),
				IsBanned = (!flag2 || !flag4)
			};
			if (mechaPartPaintDyeColorItemData.IsBanned)
			{
				list7.Add(mechaPartPaintDyeColorItemData);
			}
			else if (mechaPartPaintDyeColorItemData.IsOwned)
			{
				list5.Add(mechaPartPaintDyeColorItemData);
			}
			else
			{
				list6.Add(mechaPartPaintDyeColorItemData);
			}
		}
		list.AddRange(list5);
		list.AddRange(list6);
		list.AddRange(list7);
		return list;
	}

	private bool IsMultiDefaultZoneColorSelected(int zoneId)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return false;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		foreach (int multiSelectedType in MultiSelectedTypes)
		{
			int partId = suitData.GetPartId(multiSelectedType);
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
			if (!partConfig.HasValue || GetDisplayedZoneColor(multiSelectedType, partId, zoneId) != MechaSystemUtil.GetDefaultZoneColorId(partConfig.Value, zoneId))
			{
				return false;
			}
		}
		return MultiSelectedTypes.Count > 0;
	}

	private static string GetMultiSharedDefaultColorKey(MechaSuitData suitData, List<int> partTypeIds, int zoneId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		for (int i = 0; i < partTypeIds.Count; i++)
		{
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(suitData.GetPartId(partTypeIds[i]));
			if (!partConfig.HasValue)
			{
				return string.Empty;
			}
			int defaultZoneColorId = MechaSystemUtil.GetDefaultZoneColorId(partConfig.Value, zoneId);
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
			string dyeColorKey = GetDyeColorKey(defaultZoneColorId, (string?)colorValue);
			if (dyeColorKey.Length == 0)
			{
				return string.Empty;
			}
			if (i == 0)
			{
				text = dyeColorKey;
			}
			else if (text != dyeColorKey)
			{
				return string.Empty;
			}
		}
		return text;
	}

	private string GetDisplayedDyeColorKey(int partTypeId, int zoneId)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return string.Empty;
		}
		int partId = ViewModel.GetSuitData().GetPartId(partTypeId);
		int displayedZoneColor = GetDisplayedZoneColor(partTypeId, partId, zoneId);
		if (displayedZoneColor == 0)
		{
			return string.Empty;
		}
		Nullable dyeColorConfig = MechaSystemConfig.Instance.GetDyeColorConfig(displayedZoneColor);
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
		return GetDyeColorKey(displayedZoneColor, (string?)colorValue);
	}

	private int FindDyeColorIdByValue(int partTypeId, int zoneId, string colorValue)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MechaDyeColor> dyeColorConfigList = MechaSystemConfig.Instance.GetDyeColorConfigList(partTypeId, zoneId);
		if (dyeColorConfigList == null)
		{
			return 0;
		}
		string dyeColorKey = GetDyeColorKey(0, colorValue);
		HashSet<int> otherPartDefaultDyeColorIds = MechaSystemUtil.GetOtherPartDefaultDyeColorIds(ViewModel?.GetSuitData().GetPartId(partTypeId) ?? 0);
		int num = 0;
		for (int i = 0; i < dyeColorConfigList.Count; i++)
		{
			MechaDyeColor val = dyeColorConfigList[i];
			if (!otherPartDefaultDyeColorIds.Contains(val.Id) && !(GetDyeColorKey(val.Id, val.ColorValue) != dyeColorKey))
			{
				if (IsDyeColorSelectableForPart(zoneId, partTypeId, val.Id))
				{
					return val.Id;
				}
				if (num == 0)
				{
					num = val.Id;
				}
			}
		}
		return num;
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

	private bool IsDyeColorSelectable(int zoneId, int dyeColorId)
	{
		return IsDyeColorSelectableForPart(zoneId, (int)CurPartType, dyeColorId);
	}

	private bool IsDyeColorSelectableForPart(int zoneId, int partTypeId, int dyeColorId)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return false;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		int partId = suitData.GetPartId(partTypeId);
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (partConfig.HasValue && MechaSystemUtil.IsDyeColorAvailable(ViewModel.MechaId, partConfig.Value, zoneId, dyeColorId))
		{
			return MechaSystemUtil.GetDyeConflictZoneId(suitData, partId, zoneId, dyeColorId) == 0;
		}
		return false;
	}

	private int[]? SyncPreviewZoneColor(int partTypeId, int zoneId, int appliedColorId)
	{
		if (!PreviewZoneColors.TryGetValue(partTypeId, out int[] value))
		{
			return null;
		}
		int num = zoneId - 1;
		if (num < 0 || num >= value.Length)
		{
			return null;
		}
		value[num] = appliedColorId;
		return value;
	}

	private bool IsZoneColorApplied(int partId, int zoneId, int colorId)
	{
		return (ViewModel?.GetSuitData().GetPartPaint(partId)?.GetZoneColor(zoneId)).GetValueOrDefault() == colorId;
	}

	private bool IsPartPaintApplied(int partId, int chromaId, IReadOnlyList<int>? zoneColors)
	{
		if (chromaId != 0)
		{
			return (ViewModel?.GetSuitData().GetPartPaint(partId)?.GetChromaId()).GetValueOrDefault() == chromaId;
		}
		int dyeZoneCount = MechaSystemUtil.GetDyeZoneCount();
		for (int i = 1; i <= dyeZoneCount; i++)
		{
			int colorId = ((zoneColors != null && i <= zoneColors.Count) ? zoneColors[i - 1] : 0);
			if (!IsZoneColorApplied(partId, i, colorId))
			{
				return false;
			}
		}
		return true;
	}

	private int[]? ClearAppliedPreview(int partTypeId, int partId, int[]? previewZoneColors)
	{
		if (previewZoneColors == null)
		{
			return null;
		}
		for (int i = 0; i < previewZoneColors.Length; i++)
		{
			if (!IsZoneColorApplied(partId, i + 1, previewZoneColors[i]))
			{
				return previewZoneColors;
			}
		}
		PreviewZoneColors.Remove(partTypeId);
		return null;
	}

	private void ApplyPartPaintToModel(EMechaPartType partType, int partId, int[]? previewZoneColors)
	{
		if (ViewModel != null)
		{
			if (previewZoneColors != null)
			{
				ViewModel.PreviewPartPaint(partType, partId, previewZoneColors);
			}
			else
			{
				ViewModel.ApplyPartToModel(partType, partId);
			}
		}
	}

	private int GetDisplayedZoneColor(int partTypeId, int partId, int zoneId)
	{
		if (PreviewZoneColors.TryGetValue(partTypeId, out int[] value))
		{
			int num = zoneId - 1;
			if (num < 0 || num >= value.Length)
			{
				return 0;
			}
			return value[num];
		}
		return (ViewModel?.GetSuitData().GetPartPaint(partId)?.GetZoneColor(zoneId)).GetValueOrDefault();
	}

	private int[] GetDisplayedZoneColors(int partTypeId, int partId)
	{
		int[] array = new int[MechaSystemUtil.GetDyeZoneCount()];
		if (PreviewZoneColors.TryGetValue(partTypeId, out int[] value))
		{
			Array.Copy(value, array, Math.Min(value.Length, array.Length));
			return array;
		}
		int[] array2 = ViewModel?.GetSuitData().GetPartPaint(partId)?.GetZoneColors();
		if (array2 != null)
		{
			Array.Copy(array2, array, Math.Min(array2.Length, array.Length));
		}
		return array;
	}

	private static int[]? BuildRequestZoneColors(IReadOnlyList<int>? zoneColors)
	{
		if (zoneColors == null)
		{
			return null;
		}
		int dyeZoneCount = MechaSystemUtil.GetDyeZoneCount();
		int[] array = new int[dyeZoneCount];
		int num = Math.Min(zoneColors.Count, dyeZoneCount);
		for (int i = 0; i < num; i++)
		{
			array[i] = zoneColors[i];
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
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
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
			if (!MechaSystemUtil.CanDyePart(ViewModel.MechaId, partConfig))
			{
				return;
			}
		}
		else if (!MechaSystemUtil.IsDyeColorAvailable(ViewModel.MechaId, partConfig.Value, zoneId, data.DyeColorId))
		{
			return;
		}
		int num = (data.IsDefault ? MechaSystemUtil.GetDefaultZoneColorId(partConfig.Value, zoneId) : data.DyeColorId);
		CurSelectedDyeColorId = ((!data.IsDefault) ? data.DyeColorId : 0);
		CurSelectedChromaId = 0;
		if (data.IsDefault || MechaSystemModel.Instance.GetDiyData().IsDyeColorOwned(data.DyeColorId))
		{
			if (IsZoneColorApplied(partId, zoneId, num))
			{
				int[] previewZoneColors = SyncPreviewZoneColor((int)CurPartType, zoneId, num);
				PreviewChromaIds.Remove((int)CurPartType);
				ApplyPartPaintToModel(CurPartType, partId, ClearAppliedPreview((int)CurPartType, partId, previewZoneColors));
				RefreshPaintLists();
				return;
			}
			PartPaintSnapshot snapshot = SnapshotPartPaint(CurPartType, partId);
			MechaPartPaintData orCreatePartPaint = suitData.GetOrCreatePartPaint(partId);
			orCreatePartPaint.SetZoneColor(zoneId, num);
			int[] previewZoneColors2 = SyncPreviewZoneColor((int)CurPartType, zoneId, num);
			PreviewChromaIds.Remove((int)CurPartType);
			ApplyPartPaintToModel(CurPartType, partId, ClearAppliedPreview((int)CurPartType, partId, previewZoneColors2));
			MechaSystemController.Instance.RequestPaintPart(ViewModel.MechaId, partId, BuildRequestZoneColors(orCreatePartPaint.GetZoneColors()), 0, (bool isSuccess) =>
			{
				OnPaintFinish(isSuccess, new List<PartPaintSnapshot> { snapshot });
			});
		}
		else
		{
			int[] displayedZoneColors = GetDisplayedZoneColors((int)CurPartType, partId);
			displayedZoneColors[zoneId - 1] = data.DyeColorId;
			PreviewZoneColors[(int)CurPartType] = displayedZoneColors;
			PreviewChromaIds.Remove((int)CurPartType);
			ViewModel.PreviewPartPaint(CurPartType, partId, displayedZoneColors);
		}
		RefreshPaintLists();
	}

	private void ApplyDyeMulti(MechaPartPaintDyeColorItemData data)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		int zoneId = data.ZoneId;
		int mechaId = ViewModel.MechaId;
		MechaSuitData suitData = ViewModel.GetSuitData();
		MechaDiyData diyData = MechaSystemModel.Instance.GetDiyData();
		List<PartPaintSnapshot> snapshots = new List<PartPaintSnapshot>();
		List<(int, int)> list = new List<(int, int)>();
		foreach (int multiSelectedType in MultiSelectedTypes)
		{
			int partId = suitData.GetPartId(multiSelectedType);
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
			if (!partConfig.HasValue)
			{
				continue;
			}
			int num;
			bool flag;
			if (data.IsDefault)
			{
				if (!MechaSystemUtil.CanDyePart(mechaId, partConfig))
				{
					continue;
				}
				num = MechaSystemUtil.GetDefaultZoneColorId(partConfig.Value, zoneId);
				flag = true;
			}
			else
			{
				num = FindDyeColorIdByValue(multiSelectedType, zoneId, data.ColorValue);
				if (num == 0 || !MechaSystemUtil.IsDyeColorAvailable(mechaId, partConfig.Value, zoneId, num))
				{
					continue;
				}
				flag = diyData.IsDyeColorOwned(num);
			}
			if (flag)
			{
				if (IsZoneColorApplied(partId, zoneId, num))
				{
					int[] previewZoneColors = SyncPreviewZoneColor(multiSelectedType, zoneId, num);
					PreviewChromaIds.Remove(multiSelectedType);
					ApplyPartPaintToModel((EMechaPartType)multiSelectedType, partId, ClearAppliedPreview(multiSelectedType, partId, previewZoneColors));
					continue;
				}
				snapshots.Add(SnapshotPartPaint((EMechaPartType)multiSelectedType, partId));
				suitData.GetOrCreatePartPaint(partId).SetZoneColor(zoneId, num);
				int[] previewZoneColors2 = SyncPreviewZoneColor(multiSelectedType, zoneId, num);
				PreviewChromaIds.Remove(multiSelectedType);
				ApplyPartPaintToModel((EMechaPartType)multiSelectedType, partId, ClearAppliedPreview(multiSelectedType, partId, previewZoneColors2));
				list.Add((partId, num));
			}
			else
			{
				int[] displayedZoneColors = GetDisplayedZoneColors(multiSelectedType, partId);
				displayedZoneColors[zoneId - 1] = num;
				PreviewZoneColors[multiSelectedType] = displayedZoneColors;
				PreviewChromaIds.Remove(multiSelectedType);
				ViewModel.PreviewPartPaint((EMechaPartType)multiSelectedType, partId, displayedZoneColors);
			}
		}
		if (list.Count > 0)
		{
			MechaSystemController.Instance.RequestPaintZoneMulti(ViewModel.MechaId, zoneId, list, (bool isSuccess) =>
			{
				OnPaintFinish(isSuccess, snapshots);
			});
		}
		RefreshPaintLists();
	}

	private void OnClickChroma(int chromaId)
	{
		if (chromaId == 0)
		{
			ApplyChromaReset();
		}
		else if (IsMultiSelect)
		{
			ApplyChromaMulti(chromaId);
		}
		else
		{
			ApplyChromaSingle(chromaId);
		}
	}

	private void ApplyChromaSingle(int chromaId)
	{
		if (ViewModel == null)
		{
			return;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		int partId = suitData.GetPartId((int)CurPartType);
		if (!MechaSystemConfig.Instance.GetPartConfig(partId).HasValue || !IsChromaSelectableForPart(ViewModel.MechaId, suitData, (int)CurPartType, chromaId))
		{
			return;
		}
		CurSelectedChromaId = chromaId;
		CurSelectedDyeColorId = 0;
		if (MechaSystemUtil.IsChromaOwned(chromaId))
		{
			if (IsPartPaintApplied(partId, chromaId, null))
			{
				PreviewChromaIds.Remove((int)CurPartType);
				PreviewZoneColors.Remove((int)CurPartType);
				ViewModel.ApplyPartToModel(CurPartType, partId);
				RefreshPaintLists();
				return;
			}
			PartPaintSnapshot snapshot = SnapshotPartPaint(CurPartType, partId);
			RecordDyeBeforeChroma(partId);
			suitData.GetOrCreatePartPaint(partId).SetChromaId(chromaId);
			PreviewChromaIds.Remove((int)CurPartType);
			PreviewZoneColors.Remove((int)CurPartType);
			ViewModel.ApplyPartToModel(CurPartType, partId);
			MechaSystemController.Instance.RequestPaintPart(ViewModel.MechaId, partId, null, chromaId, (bool isSuccess) =>
			{
				OnPaintFinish(isSuccess, new List<PartPaintSnapshot> { snapshot });
			});
		}
		else
		{
			PreviewChromaIds[(int)CurPartType] = chromaId;
			PreviewZoneColors.Remove((int)CurPartType);
			ViewModel.PreviewPartChroma(CurPartType, partId, chromaId);
		}
		RefreshPaintLists();
	}

	private void ApplyChromaMulti(int chromaId)
	{
		if (ViewModel == null)
		{
			return;
		}
		int mechaId = ViewModel.MechaId;
		MechaSuitData suitData = ViewModel.GetSuitData();
		bool flag = MechaSystemUtil.IsChromaOwned(chromaId);
		List<(int, IReadOnlyList<int>, int)> list = new List<(int, IReadOnlyList<int>, int)>();
		List<PartPaintSnapshot> snapshots = new List<PartPaintSnapshot>();
		foreach (int multiSelectedType in MultiSelectedTypes)
		{
			if (!IsChromaSelectableForPart(mechaId, suitData, multiSelectedType, chromaId))
			{
				continue;
			}
			int partId = suitData.GetPartId(multiSelectedType);
			if (MechaSystemConfig.Instance.GetPartConfig(partId).HasValue)
			{
				if (IsPartPaintApplied(partId, chromaId, null))
				{
					PreviewChromaIds.Remove(multiSelectedType);
					PreviewZoneColors.Remove(multiSelectedType);
					ViewModel.ApplyPartToModel((EMechaPartType)multiSelectedType, partId);
					continue;
				}
				if (!flag)
				{
					PreviewChromaIds[multiSelectedType] = chromaId;
					PreviewZoneColors.Remove(multiSelectedType);
					ViewModel.PreviewPartChroma((EMechaPartType)multiSelectedType, partId, chromaId);
					continue;
				}
				snapshots.Add(SnapshotPartPaint((EMechaPartType)multiSelectedType, partId));
				list.Add((partId, null, chromaId));
				RecordDyeBeforeChroma(partId);
				suitData.GetOrCreatePartPaint(partId).SetChromaId(chromaId);
				PreviewChromaIds.Remove(multiSelectedType);
				PreviewZoneColors.Remove(multiSelectedType);
				ViewModel.ApplyPartToModel((EMechaPartType)multiSelectedType, partId);
			}
		}
		RefreshPaintLists();
		if (list.Count > 0)
		{
			MechaSystemController.Instance.RequestPaintParts(mechaId, list, (bool isSuccess) =>
			{
				OnPaintFinish(isSuccess, snapshots);
			});
		}
	}

	private void ApplyChromaReset()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		int mechaId = ViewModel.MechaId;
		MechaSuitData suitData = ViewModel.GetSuitData();
		List<(int, IReadOnlyList<int>, int)> list = new List<(int, IReadOnlyList<int>, int)>();
		List<PartPaintSnapshot> snapshots = new List<PartPaintSnapshot>();
		foreach (int paintTargetPartTypeId in GetPaintTargetPartTypeIds())
		{
			EMechaPartType partType = (EMechaPartType)paintTargetPartTypeId;
			int partId = suitData.GetPartId(paintTargetPartTypeId);
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
			if (partConfig.HasValue)
			{
				bool num = PreviewChromaIds.ContainsKey(paintTargetPartTypeId) || PreviewZoneColors.ContainsKey(paintTargetPartTypeId);
				int[] resetZoneColors = GetResetZoneColors(partId, partConfig.Value);
				bool flag = (suitData.GetPartPaint(partId)?.GetChromaId() ?? 0) == 0;
				if (num || (flag && IsPartPaintApplied(partId, 0, resetZoneColors)))
				{
					PreviewZoneColors.Remove(paintTargetPartTypeId);
					PreviewChromaIds.Remove(paintTargetPartTypeId);
					ViewModel.ApplyPartToModel(partType, partId);
					continue;
				}
				snapshots.Add(SnapshotPartPaint(partType, partId));
				list.Add((partId, BuildRequestZoneColors(resetZoneColors), 0));
				MechaPartPaintData orCreatePartPaint = suitData.GetOrCreatePartPaint(partId);
				orCreatePartPaint.SetChromaId(0);
				orCreatePartPaint.SetZoneColors(resetZoneColors);
				PreviewZoneColors.Remove(paintTargetPartTypeId);
				PreviewChromaIds.Remove(paintTargetPartTypeId);
				ViewModel.ApplyPartToModel(partType, partId);
			}
		}
		CurSelectedDyeColorId = 0;
		CurSelectedChromaId = 0;
		RefreshPaintLists();
		if (list.Count > 0)
		{
			MechaSystemController.Instance.RequestPaintParts(mechaId, list, (bool isSuccess) =>
			{
				OnPaintFinish(isSuccess, snapshots);
			});
		}
	}

	private void RefreshObtainButton()
	{
		ObtainAction = null;
		int unobtainedSelectedPaintId = GetUnobtainedSelectedPaintId();
		if (ViewModel != null && unobtainedSelectedPaintId != 0)
		{
			List<IGetWayItemData> getWayDataList = InventoryModel.Instance.GetGetWayDataList(unobtainedSelectedPaintId);
			object obtainAction;
			if (getWayDataList != null)
			{
				List<IGetWayItemData> list = getWayDataList;
				obtainAction = NoLinq.FirstOrDefault<IGetWayItemData>((IEnumerable<IGetWayItemData>)list, (Func<IGetWayItemData, bool>)((IGetWayItemData data) => data.Type == EGetWayItemType.CanJump))?.Function;
			}
			else
			{
				obtainAction = null;
			}
			ObtainAction = (Action?)obtainAction;
		}
		RefreshObtainButtonVisible(ObtainAction != null);
	}

	private void RefreshObtainButtonVisible(bool isVisible)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		if (IsObtainButtonShown == isVisible)
		{
			return;
		}
		bool num = IsObtainButtonShown.HasValue && IsShowOrShowing && PanelSequence != null;
		IsObtainButtonShown = isVisible;
		ObtainButtonAnimVersion++;
		UUIButtonComponent? button = GetButton(10);
		UUIItem val = ((button != null) ? ((ULGUIBehaviour)button).RootUIComp.Get() : null);
		if (!num)
		{
			if (val != null)
			{
				val.SetUIActive(isVisible);
			}
		}
		else if (isVisible)
		{
			PanelSequence.StopSequence("Shop_Out");
			if (val != null)
			{
				val.SetUIActive(true);
			}
			PanelSequence.PlaySequence("Shop_In");
		}
		else
		{
			PanelSequence.StopSequence("Shop_In");
			UniTaskExtensions.Forget(PlayObtainButtonOutAsync(ObtainButtonAnimVersion));
		}
	}

	[AsyncStateMachine(typeof(_003CPlayObtainButtonOutAsync_003Ed__105))]
	private UniTask PlayObtainButtonOutAsync(int animVersion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayObtainButtonOutAsync_003Ed__105 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.animVersion = animVersion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayObtainButtonOutAsync_003Ed__105>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int GetUnobtainedSelectedPaintId()
	{
		if (IsMultiSelect)
		{
			return 0;
		}
		if (CurSelectedDyeColorId != 0 && !MechaSystemModel.Instance.GetDiyData().IsDyeColorOwned(CurSelectedDyeColorId))
		{
			return CurSelectedDyeColorId;
		}
		if (CurSelectedChromaId != 0 && !MechaSystemUtil.IsChromaOwned(CurSelectedChromaId))
		{
			return CurSelectedChromaId;
		}
		return 0;
	}

	private void OnClickObtain()
	{
		ObtainAction?.Invoke();
	}

	private PartPaintSnapshot SnapshotPartPaint(EMechaPartType partType, int partId)
	{
		PartPaintSnapshot partPaintSnapshot = new PartPaintSnapshot(partType, partId);
		if (PreviewZoneColors.TryGetValue((int)partType, out int[] value))
		{
			partPaintSnapshot.PreviewZoneColors = (int[])value.Clone();
		}
		MechaPartPaintData mechaPartPaintData = ViewModel?.GetSuitData().GetPartPaint(partId);
		if (mechaPartPaintData == null)
		{
			return partPaintSnapshot;
		}
		int[] zoneColors = mechaPartPaintData.GetZoneColors();
		partPaintSnapshot.ChromaId = mechaPartPaintData.GetChromaId();
		Array.Copy(zoneColors, partPaintSnapshot.ZoneColors, Math.Min(zoneColors.Length, partPaintSnapshot.ZoneColors.Length));
		return partPaintSnapshot;
	}

	private void OnPaintFinish(bool isSuccess, List<PartPaintSnapshot> snapshots)
	{
		if (isSuccess || ViewModel == null)
		{
			return;
		}
		Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲涂装请求失败，回滚本地涂装", new ReadOnlySpan<(string, object)>(("机体Id", (object)ViewModel.MechaId)));
		MechaSuitData suitData = ViewModel.GetSuitData();
		foreach (PartPaintSnapshot snapshot in snapshots)
		{
			MechaPartPaintData orCreatePartPaint = suitData.GetOrCreatePartPaint(snapshot.PartId);
			if (snapshot.ChromaId != 0)
			{
				orCreatePartPaint.SetChromaId(snapshot.ChromaId);
			}
			else
			{
				orCreatePartPaint.SetChromaId(0);
				orCreatePartPaint.SetZoneColors(snapshot.ZoneColors);
			}
			RestorePreviewZoneColor(snapshot);
			int[] previewZoneColors = (PreviewZoneColors.TryGetValue((int)snapshot.PartType, out int[] value) ? value : null);
			ApplyPartPaintToModel(snapshot.PartType, snapshot.PartId, previewZoneColors);
		}
		RefreshPaintLists();
	}

	private void RestorePreviewZoneColor(PartPaintSnapshot snapshot)
	{
		if (snapshot.PreviewZoneColors == null)
		{
			PreviewZoneColors.Remove((int)snapshot.PartType);
		}
		else
		{
			PreviewZoneColors[(int)snapshot.PartType] = snapshot.PreviewZoneColors;
		}
	}

	private void RestoreAllPreviewPaint()
	{
		List<int> list = new List<int>();
		list.AddRange(PreviewZoneColors.Keys);
		list.AddRange(PreviewChromaIds.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			RestorePartPreview((EMechaPartType)list[i]);
		}
	}

	private void RestorePartPreview(EMechaPartType partType)
	{
		if ((PreviewZoneColors.Remove((int)partType) | PreviewChromaIds.Remove((int)partType)) && ViewModel != null)
		{
			ViewModel.ApplyPartToModel(partType, ViewModel.GetSuitData().GetPartId((int)partType));
		}
	}

	private void OnFilterSelectionChange(List<EMechaPartType> selectedTypes)
	{
		StopZoneHighlight();
		MultiSelectedTypes.Clear();
		for (int i = 0; i < selectedTypes.Count; i++)
		{
			MultiSelectedTypes.Add((int)selectedTypes[i]);
		}
		CurSelectedDyeColorId = 0;
		CurSelectedChromaId = 0;
		if (!IsMultiSelect && MultiSelectedTypes.Count == 1)
		{
			foreach (int multiSelectedType in MultiSelectedTypes)
			{
				ApplySinglePartType((EMechaPartType)multiSelectedType);
			}
		}
		RefreshPaintLists();
		if (!IsMultiSelect)
		{
			PartTypeChangeCallback?.Invoke(CurPartType);
		}
		MultiSelectCallback?.Invoke(IsMultiSelect);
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
		if (!Info.Instance.IsMobileInputModel())
		{
			HighlightZoneId = zoneId;
			MechaSystemUtil.PlayPartZoneHighlight(GetPaintTargetPartTypeIds(), zoneId);
		}
	}

	private void OnDyeZoneUnhover(int zoneId)
	{
		if (zoneId == HighlightZoneId)
		{
			StopZoneHighlight();
		}
	}

	private void StopZoneHighlight()
	{
		if (HighlightZoneId != 0)
		{
			HighlightZoneId = 0;
			MechaSystemUtil.StopPartZoneHighlight();
		}
	}

	private MechaPartPaintChromaItem CreateChromaItem()
	{
		MechaPartPaintChromaItem mechaPartPaintChromaItem = new MechaPartPaintChromaItem();
		mechaPartPaintChromaItem.SetClickCallback(OnClickChroma);
		return mechaPartPaintChromaItem;
	}
}

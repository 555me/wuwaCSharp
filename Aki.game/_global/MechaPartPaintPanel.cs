using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.MechaSystem.View;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.UiNavigation;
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
		BlurRoot,
		SavePresetBtn,
		ObtainText
	}

	private sealed class MultiDyeColorGroup
	{
		public string Key = string.Empty;

		public string ColorValue = string.Empty;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__34 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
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
	private struct _003CPlayObtainButtonOutAsync_003Ed__108 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayObtainButtonOutAsync_003Ed__108>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshObtainButton_003Ed__106 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaPartPaintPanel _003C_003E4__this;

		private List<IGetWayItemData> _003CgetWayDataList_003E5__2;

		private bool _003ChasAny_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaPartPaintPanel mechaPartPaintPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaPartPaintPanel.ObtainAction = null;
					int unobtainedSelectedPaintId = mechaPartPaintPanel.GetUnobtainedSelectedPaintId();
					_003CgetWayDataList_003E5__2 = ((mechaPartPaintPanel.ViewModel != null && unobtainedSelectedPaintId != 0) ? InventoryModel.Instance.GetGetWayDataList(unobtainedSelectedPaintId) : null);
					_003ChasAny_003E5__3 = _003CgetWayDataList_003E5__2 != null && _003CgetWayDataList_003E5__2.Count > 0;
					if (!_003ChasAny_003E5__3)
					{
						goto IL_011d;
					}
					List<int> list = new List<int>();
					List<IGetWayItemData>.Enumerator enumerator = _003CgetWayDataList_003E5__2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							IGetWayItemData current = enumerator.Current;
							list.Add(current.Id);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = SkipInterfaceModel.Instance.PreloadResolvedAccessPathIds(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshObtainButton_003Ed__106>(ref val2, ref this);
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
				goto IL_011d;
				IL_011d:
				mechaPartPaintPanel.RefreshObtainButtonVisible(_003ChasAny_003E5__3);
				IGetWayItemData getWayItemData = null;
				if (_003ChasAny_003E5__3)
				{
					List<IGetWayItemData>.Enumerator enumerator = _003CgetWayDataList_003E5__2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							IGetWayItemData current2 = enumerator.Current;
							int? resolvedAccessPathId = SkipInterfaceModel.Instance.GetResolvedAccessPathId(current2.Id);
							Nullable configById = GetWayConfig.Instance.GetConfigById(resolvedAccessPathId ?? current2.Id);
							int num2;
							if (configById.HasValue)
							{
								AccessPath value = configById.Value;
								num2 = ((value.Type == 2) ? 1 : 0);
							}
							else
							{
								num2 = 0;
							}
							if (getWayItemData == null)
							{
								getWayItemData = current2;
							}
							if (num2 != 0)
							{
								getWayItemData = current2;
								mechaPartPaintPanel.ObtainAction = current2.Function;
								break;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UUIButtonComponent? button = mechaPartPaintPanel.GetButton(10);
					if (button != null)
					{
						((UUISelectableComponent)button).SetSelfInteractive(mechaPartPaintPanel.ObtainAction != null);
					}
				}
				UUIText text = mechaPartPaintPanel.GetText(13);
				bool flag = !string.IsNullOrEmpty(getWayItemData?.Text);
				if (text != null)
				{
					((UUIItem)text).SetUIActive(flag);
				}
				if (flag)
				{
					LguiUtil.Instance.SetLocalTextNew(text, getWayItemData.Text);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgetWayDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgetWayDataList_003E5__2 = null;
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

	private int CurSelectedDyeColorId;

	private int CurSelectedChromaId;

	private readonly HashSet<int> NewUnlockPaintIds = new HashSet<int>();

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

	private Action? SaveCallback;

	private Action<Action>? JumpCallback;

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
			(11, typeof(UUIItem)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(10, new Action(OnClickObtain)),
			(12, new Action(OnClickSave))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__34))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__34>(ref obj);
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
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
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
		UniTaskExtensions.Forget(RefreshObtainButton());
		UUIButtonComponent? button = GetButton(12);
		if (button != null)
		{
			UUIItem val3 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(true);
			}
		}
		if (button != null)
		{
			((UUISelectableComponent)button).SetCanClickWhenDisable(true);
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
		NewUnlockPaintIds.Clear();
		CurSelectedDyeColorId = 0;
		CurSelectedChromaId = 0;
		ViewModel = null;
		CloseCallback = null;
		PartTypeChangeCallback = null;
		MultiSelectCallback = null;
		PreviewStateChangeCallback = null;
		SaveCallback = null;
		JumpCallback = null;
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

	public void SetSaveCallback(Action callback)
	{
		SaveCallback = callback;
	}

	public void SetJumpCallback(Action<Action> callback)
	{
		JumpCallback = callback;
	}

	public void RefreshSaveButton(bool canSave)
	{
		UUIButtonComponent? button = GetButton(12);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(canSave);
		}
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
		int partId = viewModel.GetSuitData().GetPartId((int)CurPartType);
		if (viewModel.CanPaintPartType(CurPartType))
		{
			NewUnlockPaintIds.UnionWith(MechaSystemModel.Instance.MarkPartTypePaintRedDotViewed(viewModel.MechaId, (int)CurPartType, partId));
		}
		MultiSelectedTypes.Clear();
		CurSelectedDyeColorId = 0;
		CurSelectedChromaId = 0;
		CurPaintFunc = ((!IsChromaSupported() || GetDisplayedChroma((int)CurPartType, partId) == 0) ? EMechaPaintFunc.Dye : EMechaPaintFunc.Chroma);
		RefreshPaintFuncItems();
		Filter?.RefreshByData(viewModel, (int)CurPartType);
		RefreshPaintLists(rebuild: true);
	}

	public EMechaPaintFunc GetCurPaintFunc()
	{
		return CurPaintFunc;
	}

	public void RefreshEditTagState()
	{
		RefreshPartTypeList();
	}

	public void RefreshFromDraft()
	{
		CurSelectedDyeColorId = 0;
		CurSelectedChromaId = 0;
		if (ViewModel != null)
		{
			Filter?.RefreshSelectable(ViewModel);
		}
		RefreshPaintLists();
	}

	public void RefreshOnShow()
	{
		if (ViewModel == null)
		{
			return;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		if (IsMultiSelect)
		{
			foreach (int multiSelectedType in MultiSelectedTypes)
			{
				if (ViewModel.CanPaintPartType((EMechaPartType)multiSelectedType))
				{
					MechaSystemModel.Instance.MarkPartTypePaintRedDotViewed(ViewModel.MechaId, multiSelectedType, suitData.GetPartId(multiSelectedType));
				}
			}
		}
		else if (ViewModel.CanPaintPartType(CurPartType))
		{
			NewUnlockPaintIds.UnionWith(MechaSystemModel.Instance.MarkPartTypePaintRedDotViewed(ViewModel.MechaId, (int)CurPartType, suitData.GetPartId((int)CurPartType)));
		}
		if (CurSelectedDyeColorId != 0 && MechaSystemModel.Instance.GetDiyData().IsDyeColorOwned(CurSelectedDyeColorId))
		{
			CurSelectedDyeColorId = 0;
		}
		if (CurSelectedChromaId != 0 && MechaSystemUtil.IsChromaOwned(CurSelectedChromaId))
		{
			CurSelectedChromaId = 0;
		}
		Filter?.RefreshSelectable(ViewModel);
		RefreshPaintLists();
	}

	public void ResetAllPartPaint(bool toDefault)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		int mechaId = ViewModel.MechaId;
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
			if (partConfig.HasValue && TryBuildResetPaint(mechaId, partType, partId, partConfig.Value, toDefault, out int chromaId, out int[] zoneColors) && !IsPartPaintApplied(partId, chromaId, zoneColors))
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
				ViewModel.ApplyPartToModel(partType, partId);
			}
		}
		CurSelectedDyeColorId = 0;
		CurSelectedChromaId = 0;
		RefreshPaintLists();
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
				bool flag = ViewModel.CanPaintPartType((EMechaPartType)i);
				list.Add(new MechaPartPaintTypeItemData
				{
					PartType = (EMechaPartType)i,
					SupportPaint = flag,
					IsSelected = (IsMultiSelect ? MultiSelectedTypes.Contains(i) : (i == (int)CurPartType)),
					IsInteractive = !IsMultiSelect,
					EditTagState = ViewModel.GetPartTypePaintEditTagState((EMechaPartType)i),
					HasRedDot = (flag && MechaSystemModel.Instance.HasPartTypePaintRedDot(ViewModel.MechaId, i, ViewModel.GetSuitData().GetPartId(i)))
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
			if (ViewModel.CanPaintPartType(partType))
			{
				NewUnlockPaintIds.UnionWith(MechaSystemModel.Instance.MarkPartTypePaintRedDotViewed(ViewModel.MechaId, (int)partType, ViewModel.GetSuitData().GetPartId((int)partType)));
			}
		}
		CurSelectedDyeColorId = 0;
		CurSelectedChromaId = 0;
	}

	private void ShowUnsupportedPaintTips()
	{
		ScrollingTipsController.Instance.ShowTipsByTextId("MechaDiy_PaintUnsupportedTips");
	}

	private void RefreshPaintLists(bool rebuild = false)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(suitData.GetPartId(GetColorPartTypeId()));
		bool supportDye = MechaSystemUtil.CanDyePart(ViewModel.MechaId, partConfig);
		RefreshPaintFuncLayout(IsChromaSupported());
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
		RefreshChromaList(rebuild);
		UniTaskExtensions.Forget(RefreshObtainButton());
		RefreshPartTypeList(rebuild);
		PreviewStateChangeCallback?.Invoke();
	}

	private void RefreshChromaList(bool rebuild)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null || !IsChromaSupported())
		{
			return;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		int colorPartTypeId = GetColorPartTypeId();
		int partId = suitData.GetPartId(colorPartTypeId);
		int? num = (IsMultiSelect ? GetMultiCommonChromaId() : new int?(GetDisplayedChroma(colorPartTypeId, partId)));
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
				if (IsChromaVisible(id))
				{
					bool flag = MechaSystemUtil.IsChromaOwned(id);
					bool flag2 = !IsChromaSelectable(id);
					list.Add(new MechaPartPaintChromaItemData
					{
						ChromaId = id,
						IsSelected = (num == id),
						IsOwned = flag,
						IsBanned = flag2,
						IsNewUnlock = ConsumeNewUnlock(id, flag && !flag2, EMechaPaintFunc.Chroma)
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

	private bool ConsumeNewUnlock(int paintId, bool isUnlocked, EMechaPaintFunc paintFunc)
	{
		if (!isUnlocked || paintFunc != CurPaintFunc || IsMultiSelect)
		{
			return false;
		}
		return NewUnlockPaintIds.Remove(paintId);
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
					IsBanned = flag2,
					IsNewUnlock = ConsumeNewUnlock(val.Id, flag && !flag2, EMechaPaintFunc.Dye)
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
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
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
			IReadOnlyList<MechaDyeColor> dyeColorConfigList = MechaSystemConfig.Instance.GetDyeColorConfigList(list2[i], zoneId);
			if (dyeColorConfigList == null)
			{
				continue;
			}
			int partId = suitData.GetPartId(list2[i]);
			HashSet<int> otherPartDefaultDyeColorIds = MechaSystemUtil.GetOtherPartDefaultDyeColorIds(partId);
			string partDefaultColorKey = GetPartDefaultColorKey(partId, zoneId);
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
			mechaPartPaintDyeColorItemData.IsNewUnlock = ConsumeNewUnlock(num, mechaPartPaintDyeColorItemData.IsOwned && !mechaPartPaintDyeColorItemData.IsBanned, EMechaPaintFunc.Dye);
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

	private static string GetPartDefaultColorKey(int partId, int zoneId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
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
		return GetDyeColorKey(defaultZoneColorId, (string?)colorValue);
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

	private int GetDisplayedZoneColor(int partTypeId, int partId, int zoneId)
	{
		return (ViewModel?.GetSuitData().GetPartPaint(partId)?.GetZoneColor(zoneId)).GetValueOrDefault();
	}

	private int[] GetDisplayedZoneColors(int partTypeId, int partId)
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
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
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
		int dyeColorId = (data.IsDefault ? MechaSystemUtil.GetDefaultZoneColorId(partConfig.Value, zoneId) : data.DyeColorId);
		CurSelectedDyeColorId = ((!data.IsDefault) ? data.DyeColorId : 0);
		CurSelectedChromaId = 0;
		suitData.GetOrCreatePartPaint(partId).SetZoneColor(zoneId, dyeColorId);
		ViewModel.ApplyPartToModel(CurPartType, partId);
		RefreshPaintLists();
	}

	private void ApplyDyeMulti(MechaPartPaintDyeColorItemData data)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		int zoneId = data.ZoneId;
		int mechaId = ViewModel.MechaId;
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
				if (!MechaSystemUtil.CanDyePart(mechaId, partConfig))
				{
					continue;
				}
				num = MechaSystemUtil.GetDefaultZoneColorId(partConfig.Value, zoneId);
			}
			else
			{
				num = FindDyeColorIdByValue(multiSelectedType, zoneId, data.ColorValue);
				if (num == 0 || !MechaSystemUtil.IsDyeColorAvailable(mechaId, partConfig.Value, zoneId, num))
				{
					continue;
				}
			}
			suitData.GetOrCreatePartPaint(partId).SetZoneColor(zoneId, num);
			ViewModel.ApplyPartToModel((EMechaPartType)multiSelectedType, partId);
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
		if (MechaSystemConfig.Instance.GetPartConfig(partId).HasValue && IsChromaSelectableForPart(ViewModel.MechaId, suitData, (int)CurPartType, chromaId))
		{
			CurSelectedChromaId = chromaId;
			CurSelectedDyeColorId = 0;
			if (!IsPartPaintApplied(partId, chromaId, null))
			{
				RecordDyeBeforeChroma(partId);
				suitData.GetOrCreatePartPaint(partId).SetChromaId(chromaId);
				ViewModel.ApplyPartToModel(CurPartType, partId);
			}
			RefreshPaintLists();
		}
	}

	private void ApplyChromaMulti(int chromaId)
	{
		if (ViewModel == null)
		{
			return;
		}
		int mechaId = ViewModel.MechaId;
		MechaSuitData suitData = ViewModel.GetSuitData();
		foreach (int multiSelectedType in MultiSelectedTypes)
		{
			if (IsChromaSelectableForPart(mechaId, suitData, multiSelectedType, chromaId))
			{
				int partId = suitData.GetPartId(multiSelectedType);
				if (MechaSystemConfig.Instance.GetPartConfig(partId).HasValue && !IsPartPaintApplied(partId, chromaId, null))
				{
					RecordDyeBeforeChroma(partId);
					suitData.GetOrCreatePartPaint(partId).SetChromaId(chromaId);
					ViewModel.ApplyPartToModel((EMechaPartType)multiSelectedType, partId);
				}
			}
		}
		RefreshPaintLists();
	}

	private void ApplyChromaReset()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		MechaSuitData suitData = ViewModel.GetSuitData();
		foreach (int paintTargetPartTypeId in GetPaintTargetPartTypeIds())
		{
			EMechaPartType partType = (EMechaPartType)paintTargetPartTypeId;
			int partId = suitData.GetPartId(paintTargetPartTypeId);
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
			if (!partConfig.HasValue)
			{
				continue;
			}
			int[] resetZoneColors = GetResetZoneColors(partId, partConfig.Value);
			if (IsPartPaintApplied(partId, 0, resetZoneColors))
			{
				MechaPartPaintData? partPaint = suitData.GetPartPaint(partId);
				if (partPaint == null || partPaint.GetChromaId() == 0)
				{
					continue;
				}
			}
			MechaPartPaintData orCreatePartPaint = suitData.GetOrCreatePartPaint(partId);
			orCreatePartPaint.SetChromaId(0);
			orCreatePartPaint.SetZoneColors(resetZoneColors);
			ViewModel.ApplyPartToModel(partType, partId);
		}
		CurSelectedDyeColorId = 0;
		CurSelectedChromaId = 0;
		RefreshPaintLists();
	}

	[AsyncStateMachine(typeof(_003CRefreshObtainButton_003Ed__106))]
	private UniTask RefreshObtainButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshObtainButton_003Ed__106 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshObtainButton_003Ed__106>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	[AsyncStateMachine(typeof(_003CPlayObtainButtonOutAsync_003Ed__108))]
	private UniTask PlayObtainButtonOutAsync(int animVersion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayObtainButtonOutAsync_003Ed__108 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.animVersion = animVersion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayObtainButtonOutAsync_003Ed__108>(ref obj);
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
		if (ObtainAction != null)
		{
			if (JumpCallback != null)
			{
				JumpCallback(ObtainAction);
			}
			else
			{
				ObtainAction();
			}
		}
	}

	private void OnClickSave()
	{
		SaveCallback?.Invoke();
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
		if (IsMultiSelect && ViewModel != null)
		{
			foreach (int multiSelectedType2 in MultiSelectedTypes)
			{
				if (ViewModel.CanPaintPartType((EMechaPartType)multiSelectedType2))
				{
					MechaSystemModel.Instance.MarkPartTypePaintRedDotViewed(ViewModel.MechaId, multiSelectedType2, ViewModel.GetSuitData().GetPartId(multiSelectedType2));
				}
			}
		}
		RefreshPaintLists(rebuild: true);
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

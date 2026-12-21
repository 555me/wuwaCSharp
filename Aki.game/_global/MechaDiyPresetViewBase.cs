using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.UiNavigation.Struct;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.InputView.Model;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public abstract class MechaDiyPresetViewBase : UiPanelBase
{
	protected enum EComponents
	{
		CustomPresetToggle,
		RecommendedPresetToggle,
		SingleTabToggle,
		CustomPresetTemplateItem,
		PresetCountTxt,
		PresetTabScroll,
		EmptyPnl,
		SubTitleTxt,
		EditPresetNameBtn,
		PartPaintMultScroll,
		FullPresetItem,
		ActionButtonItem,
		DeletePresetBtn,
		CustomPnl,
		RecommendPnl,
		ArrowRightBtn,
		ArrowLeftBtn,
		DragPnl,
		RecommendedPresetTemplateItem,
		RecommendBtn,
		MechaAvatarItem,
		SimplePresetItem,
		QuestBtn,
		LeftContentItem,
		RightContentItem,
		CreatePresetBtn,
		EditPresetBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreatePresetTabAsync_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MechaDiyPresetTabItem> _003C_003Et__builder;

		public MechaDiyPresetViewBase _003C_003E4__this;

		public EComponents component;

		private MechaDiyPresetTabItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaDiyPresetViewBase mechaDiyPresetViewBase = _003C_003E4__this;
			MechaDiyPresetTabItem result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Citem_003E5__2 = new MechaDiyPresetTabItem();
					mechaDiyPresetViewBase.AddChild(_003Citem_003E5__2);
					UniTask val = _003Citem_003E5__2.OnlyCreateByActorAsync(((UActorComponent)mechaDiyPresetViewBase.GetItem((int)component)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreatePresetTabAsync_003Ed__62>(ref val2, ref this);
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
				_003Citem_003E5__2.SetFuncClickCallback(mechaDiyPresetViewBase.OnPresetTabClicked);
				result = _003Citem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CInitPartPaintViewAsync_003Ed__94 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaDiyPresetViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaDiyPresetViewBase mechaDiyPresetViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaDiyPresetViewBase.PartPaintList = new MultiTemplateScrollView(mechaDiyPresetViewBase.GetMultiTemplateScrollViewComponent(9));
					mechaDiyPresetViewBase.MechaAvatarItem = new MechaDiyPresetMechaAvatarItem();
					UniTask val = mechaDiyPresetViewBase.MechaAvatarItem.CreateThenShowByActorAsync(((UActorComponent)mechaDiyPresetViewBase.GetItem(20)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPartPaintViewAsync_003Ed__94>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaDiyPresetViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<MechaDiyPresetTabItem> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaDiyPresetViewBase mechaDiyPresetViewBase = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<MechaDiyPresetTabItem> val2;
				MechaDiyPresetTabItem result;
				switch (num)
				{
				default:
					mechaDiyPresetViewBase.ActionButton = new MechaDiyPresetApplyButton();
					mechaDiyPresetViewBase.AddChild(mechaDiyPresetViewBase.ActionButton);
					val3 = mechaDiyPresetViewBase.ActionButton.OnlyCreateByActorAsync(((UActorComponent)mechaDiyPresetViewBase.GetItem(11)).GetOwner());
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_00aa;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0124;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0191;
				case 3:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fe;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01fe:
					result = val2.GetResult();
					mechaDiyPresetViewBase.SinglePresetTab = result;
					mechaDiyPresetViewBase.InitCustomPresetList();
					val3 = mechaDiyPresetViewBase.InitPartPaintViewAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__30>(ref val, ref this);
						return;
					}
					break;
					IL_00aa:
					val.GetResult();
					mechaDiyPresetViewBase.ActionButton.SetClickCallback(mechaDiyPresetViewBase.OnClickActionButton);
					val2 = mechaDiyPresetViewBase.CreatePresetTabAsync(EComponents.CustomPresetToggle).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MechaDiyPresetTabItem>, _003COnBeforeStartAsync_003Ed__30>(ref val2, ref this);
						return;
					}
					goto IL_0124;
					IL_0191:
					result = val2.GetResult();
					mechaDiyPresetViewBase.RecommendedPresetTab = result;
					val2 = mechaDiyPresetViewBase.CreatePresetTabAsync(EComponents.SingleTabToggle).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MechaDiyPresetTabItem>, _003COnBeforeStartAsync_003Ed__30>(ref val2, ref this);
						return;
					}
					goto IL_01fe;
					IL_0124:
					result = val2.GetResult();
					mechaDiyPresetViewBase.CustomPresetTab = result;
					val2 = mechaDiyPresetViewBase.CreatePresetTabAsync(EComponents.RecommendedPresetToggle).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MechaDiyPresetTabItem>, _003COnBeforeStartAsync_003Ed__30>(ref val2, ref this);
						return;
					}
					goto IL_0191;
				}
				val.GetResult();
				EventSystem.Instance.Add(EEventName.UpdateNavigationListener, (Action)mechaDiyPresetViewBase.OnNavigationFocusChanged);
				mechaDiyPresetViewBase.InitView();
				mechaDiyPresetViewBase.SequencePlayer = new UiSequencePlayer(mechaDiyPresetViewBase.GetRootItem());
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
	private struct _003CScrollToPresetItemAsync_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaDiyPresetViewBase _003C_003E4__this;

		public int presetId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaDiyPresetViewBase mechaDiyPresetViewBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007a;
				}
				if (mechaDiyPresetViewBase.CustomPresetList != null)
				{
					UniTask val2 = mechaDiyPresetViewBase.CustomPresetList.WaitLateUpdate();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CScrollToPresetItemAsync_003Ed__70>(ref val, ref this);
						return;
					}
					goto IL_007a;
				}
				goto end_IL_000e;
				IL_007a:
				val.GetResult();
				if (!mechaDiyPresetViewBase.IsDestroyOrDestroying && mechaDiyPresetViewBase.CustomPresetList?.GetScrollItemByKey(presetId) != null)
				{
					mechaDiyPresetViewBase.CustomPresetList.ScrollToTop(presetId);
				}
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

	protected SkeletalObserverHandle? PreviewModelHandle;

	protected bool IsPreviewModelActive;

	protected EMechaDiyPresetMode CurrentMode;

	protected EMechaDiyCustomPresetSelection CustomSelection;

	protected readonly MechaDiyCustomPresetData CustomPresetData = new MechaDiyCustomPresetData();

	protected MechaSuitData? CurrentSuitData;

	protected MechaDiyPresetTabItem? CustomPresetTab;

	protected MechaDiyPresetTabItem? RecommendedPresetTab;

	protected MechaDiyPresetTabItem? SinglePresetTab;

	private bool IsRequesting;

	private bool HasAppliedPreset;

	private bool HasRestoredInitialPreview;

	private Action? CloseCallback;

	private MechaSuitData? InitialSuitData;

	private MechaSuitData? LastPreviewSuitData;

	private MechaDiyPresetApplyButton? ActionButton;

	private GenericScrollViewNew<MechaDiyCustomPresetItem, MechaPresetPlanData>? CustomPresetList;

	private MechaDiyCustomPresetItem? CurrentAssemblyItem;

	private AUIBaseActor? CustomPresetListTemplate;

	private int PendingScrollPresetId;

	private MultiTemplateScrollView? PartPaintList;

	private TsUiNavigationBehaviorListener? LastPartPaintListener;

	private NavigationGroup? PartPaintNavigationGroup;

	private MechaDiyPresetMechaAvatarItem? MechaAvatarItem;

	private (int ModelId, EMechaDiyPresetMode Mode, int PresetId)? LastActionTipsSelection;

	private UiSequencePlayer? SequencePlayer;

	public SkeletalObserverHandle? ModelHandle => PreviewModelHandle;

	protected override void OnRegisterComponent()
	{
		int num = 27;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (26, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (12, new Action(OnClickDeleteCustomPreset));
		num++;
		span2[num] = (8, new Action(OnClickEditPresetName));
		num++;
		span2[num] = (25, new Action(OnClickCreatePreset));
		num++;
		span2[num] = (26, new Action(OnClickEditPreset));
		BtnBindInfo = list2;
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

	protected override void OnBeforeDestroy()
	{
		IsPreviewModelActive = false;
		MechaSystemUtil.DestroyMecha(PreviewModelHandle);
		PreviewModelHandle = null;
		IsRequesting = false;
		CloseCallback = null;
		ActionButton = null;
		CustomPresetTab = null;
		RecommendedPresetTab = null;
		SinglePresetTab = null;
		CurrentSuitData = null;
		InitialSuitData = null;
		LastPreviewSuitData = null;
		MechaAvatarItem = null;
		CustomPresetList?.UnBindLateUpdate();
		CustomPresetList = null;
		CurrentAssemblyItem = null;
		CustomPresetListTemplate = null;
		PendingScrollPresetId = 0;
		EventSystem.Instance.Remove(EEventName.UpdateNavigationListener, (Action)OnNavigationFocusChanged);
		PartPaintList = null;
		LastPartPaintListener = null;
		PartPaintNavigationGroup = null;
	}

	public bool InitPreviewModel()
	{
		IsPreviewModelActive = MechaSystemUtil.CreateMecha(ref PreviewModelHandle);
		return IsPreviewModelActive;
	}

	public void SuspendPreviewModel()
	{
		IsPreviewModelActive = false;
	}

	public void SetCloseCallback(Action closeCallback)
	{
		CloseCallback = closeCallback;
	}

	public void RestoreInitialPreview()
	{
		if (IsPreviewModelActive && !HasAppliedPreset && !HasRestoredInitialPreview && InitialSuitData != null)
		{
			HasRestoredInitialPreview = true;
			LastPreviewSuitData = InitialSuitData;
			MechaSystemUtil.LoadMechaByData(PreviewModelHandle, InitialSuitData);
		}
	}

	public void Refresh(MechaSuitData suitData)
	{
		int modelId = suitData.GetModelId();
		MechaSuitData? currentSuitData = CurrentSuitData;
		bool flag = currentSuitData == null || currentSuitData.GetModelId() != modelId;
		if (flag)
		{
			CustomSelection = EMechaDiyCustomPresetSelection.CurrentAssembly;
		}
		CurrentSuitData = suitData.Clone();
		if ((InitialSuitData == null) | flag)
		{
			InitialSuitData = suitData.Clone();
			LastPreviewSuitData = null;
			HasAppliedPreset = false;
			HasRestoredInitialPreview = false;
		}
		RefreshData();
		RefreshView();
		PreviewCurrentSelection();
	}

	public void RefreshFromModel()
	{
		if (CurrentSuitData != null)
		{
			RefreshData();
			RefreshView();
			LastPreviewSuitData = null;
			PreviewCurrentSelection();
		}
	}

	public UniTask PlayStartSequenceAsync()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (SequencePlayer == null)
		{
			return UniTask.CompletedTask;
		}
		return SequencePlayer.PlaySequenceAsync("Start", new CustomPromise<bool>());
	}

	public UniTask PlayCloseSequenceAsync()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (SequencePlayer == null)
		{
			return UniTask.CompletedTask;
		}
		PlayScrollSequence();
		return SequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
	}

	public void PlayScrollSequence(bool left = true, bool right = true)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (left)
		{
			UActorComponent componentByClass = ((UActorComponent)GetItem(23)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
			UActorComponent obj = ((componentByClass is UUIInturnAnimController) ? componentByClass : null);
			if (obj != null)
			{
				((UUIInturnAnimController)obj).Play("", -1, false);
			}
		}
		if (right)
		{
			UActorComponent componentByClass2 = ((UActorComponent)GetItem(24)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
			UActorComponent obj2 = ((componentByClass2 is UUIInturnAnimController) ? componentByClass2 : null);
			if (obj2 != null)
			{
				((UUIInturnAnimController)obj2).Play("", -1, false);
			}
		}
	}

	protected virtual void InitView()
	{
	}

	protected virtual void OnPresetTabClicked(EMechaDiyPresetMode mode)
	{
	}

	protected virtual void RefreshData()
	{
		int modelId = CurrentSuitData.GetModelId();
		CustomPresetData.Refresh(modelId);
		if (CustomSelection == EMechaDiyCustomPresetSelection.SavedPreset && CustomPresetData.GetCurrentPreset() == null)
		{
			CustomSelection = EMechaDiyCustomPresetSelection.CurrentAssembly;
		}
	}

	protected virtual void RefreshView()
	{
		ReloadCustomPresetList();
		MechaAvatarItem?.Refresh(CurrentSuitData.GetModelId());
		if (CurrentMode == EMechaDiyPresetMode.Custom)
		{
			RefreshPresetView();
		}
	}

	protected virtual MechaDiyPresetDataBase GetCurrentPresetData()
	{
		return CustomPresetData;
	}

	protected virtual MechaSuitData? GetCurrentPreviewSuitData()
	{
		if (CustomSelection != EMechaDiyCustomPresetSelection.CurrentAssembly)
		{
			return CustomPresetData.GetCurrentPreset()?.GetSuitData();
		}
		return CurrentSuitData;
	}

	protected virtual bool ShouldShowPresetModel(MechaPresetPlanData? preset)
	{
		return true;
	}

	protected virtual EMechaDiyPresetActionButtonState GetActionButtonState(bool hasPreset)
	{
		if (CustomSelection == EMechaDiyCustomPresetSelection.CurrentAssembly)
		{
			if (!IsPresetCountReached())
			{
				return EMechaDiyPresetActionButtonState.Save;
			}
			return EMechaDiyPresetActionButtonState.NotSavable;
		}
		if (!hasPreset)
		{
			return EMechaDiyPresetActionButtonState.Hidden;
		}
		MechaPresetPlanData currentPreset = CustomPresetData.GetCurrentPreset();
		if (currentPreset == null || !MechaSystemUtil.HasUnownedPresetContent(currentPreset.GetSuitData()))
		{
			return EMechaDiyPresetActionButtonState.Apply;
		}
		return EMechaDiyPresetActionButtonState.NotApplicable;
	}

	protected virtual bool CanDeleteSelectedPreset(bool hasPreset)
	{
		return (CustomSelection == EMechaDiyCustomPresetSelection.SavedPreset) & hasPreset;
	}

	protected virtual void ApplySelectedPreset()
	{
	}

	protected virtual bool IsPresetEditEntranceEnabled()
	{
		return false;
	}

	protected MechaPresetPlanData? GetSelectedPreset()
	{
		return GetCurrentPresetData().GetCurrentPreset();
	}

	protected void SetRequesting(bool requesting)
	{
		IsRequesting = requesting;
	}

	protected void RefreshCurrentActionButtonState()
	{
		RefreshActionButtonState(GetCurrentPresetData().GetPresetPlans().Count > 0);
	}

	protected void MarkPresetApplied()
	{
		HasAppliedPreset = true;
	}

	protected void CloseRootView()
	{
		CloseCallback?.Invoke();
	}

	protected void RefreshCurrentPresetState(MechaPresetPlanData? preset)
	{
		GetText(7).SetText(preset?.GetName() ?? string.Empty, true);
		MechaAvatarItem?.SetUiActive(ShouldShowPresetModel(preset));
		ReloadPartPaintList(preset, preset?.GetSuitData());
	}

	protected void RefreshActionButtonState(bool hasPreset)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		EMechaDiyPresetActionButtonState actionButtonState = GetActionButtonState(hasPreset);
		ActionButton?.RefreshState(actionButtonState, IsRequesting);
		RefreshActionTips(actionButtonState);
		bool flag = CanDeleteSelectedPreset(hasPreset);
		UUIButtonComponent? button = GetButton(12);
		((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
		((UUISelectableComponent)button).SetSelfInteractive(flag && !IsRequesting);
		bool flag2 = CanEditSelectedPresetName();
		UUIButtonComponent? button2 = GetButton(8);
		((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(flag2);
		((UUISelectableComponent)button2).SetSelfInteractive(flag2 && !IsRequesting);
		bool flag3 = IsPresetEditEntranceEnabled() && CurrentMode == EMechaDiyPresetMode.Custom;
		UUIButtonComponent? button3 = GetButton(25);
		((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(flag3);
		((UUISelectableComponent)button3).SetSelfInteractive(flag3 && !IsRequesting && !IsPresetCountReached());
		bool flag4 = IsPresetEditEntranceEnabled() && CanEditSelectedPresetName();
		UUIButtonComponent? button4 = GetButton(26);
		((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive(flag4);
		((UUISelectableComponent)button4).SetSelfInteractive(flag4 && !IsRequesting);
		((ULGUIBehaviour)GetButton(22)).RootUIComp.Get().SetUIActive(false);
	}

	protected void PreviewCurrentSelection()
	{
		if (IsPreviewModelActive)
		{
			MechaSuitData currentPreviewSuitData = GetCurrentPreviewSuitData();
			if (currentPreviewSuitData != null && LastPreviewSuitData != currentPreviewSuitData)
			{
				LastPreviewSuitData = currentPreviewSuitData;
				MechaSystemUtil.LoadMechaByData(PreviewModelHandle, currentPreviewSuitData);
			}
		}
	}

	protected void PlaySwitch1Sequence()
	{
		SequencePlayer?.PlayOrReplaySequenceByName("Switch_1");
	}

	protected void PlaySwitch2Sequence()
	{
		SequencePlayer?.PlayOrReplaySequenceByName("Switch_2");
	}

	[AsyncStateMachine(typeof(_003CCreatePresetTabAsync_003Ed__62))]
	private UniTask<MechaDiyPresetTabItem> CreatePresetTabAsync(EComponents component)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePresetTabAsync_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MechaDiyPresetTabItem>.Create();
		obj._003C_003E4__this = this;
		obj.component = component;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePresetTabAsync_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshActionTips(EMechaDiyPresetActionButtonState state)
	{
		int item = ((CurrentMode == EMechaDiyPresetMode.Custom && CustomSelection == EMechaDiyCustomPresetSelection.CurrentAssembly) ? (-1) : (GetSelectedPreset()?.GetId() ?? (-1)));
		(int, EMechaDiyPresetMode, int) tuple = (CurrentSuitData?.GetModelId() ?? 0, CurrentMode, item);
		(int, EMechaDiyPresetMode, int)? lastActionTipsSelection = LastActionTipsSelection;
		(int, EMechaDiyPresetMode, int) tuple2 = tuple;
		bool hasValue = lastActionTipsSelection.HasValue;
		if (hasValue)
		{
			if (!hasValue)
			{
				return;
			}
			(int, EMechaDiyPresetMode, int) valueOrDefault = lastActionTipsSelection.GetValueOrDefault();
			if (valueOrDefault.Item1 == tuple2.Item1 && valueOrDefault.Item2 == tuple2.Item2 && valueOrDefault.Item3 == tuple2.Item3)
			{
				return;
			}
		}
		LastActionTipsSelection = tuple;
		string text = null;
		if (state == EMechaDiyPresetActionButtonState.NotApplicable)
		{
			if (CurrentMode != EMechaDiyPresetMode.Recommended)
			{
				text = (HasSelectedPresetUnownedContent() ? "Mecha_DIYTemplate_Tips_Reason_Text_1" : null);
			}
			else
			{
				text = "Mecha_DIYTemplate_Tips_Reason_Text_2";
			}
		}
		if (text != null)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(text);
		}
	}

	private void ShowSaveMaxTipsIfNeeded()
	{
		if (IsPresetCountReached())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Mecha_DIYTemplate_Tips_Reason_Text_3");
		}
	}

	private bool HasSelectedPresetUnownedContent()
	{
		MechaPresetPlanData selectedPreset = GetSelectedPreset();
		if (selectedPreset != null)
		{
			return MechaSystemUtil.HasUnownedPresetContent(selectedPreset.GetSuitData());
		}
		return false;
	}

	private void InitCustomPresetList()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(3);
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		LguiUtil instance = LguiUtil.Instance;
		AActor owner = ((UActorComponent)item).GetOwner();
		AActor? val = instance.DuplicateActor((owner is AUIBaseActor) ? owner : null, (USceneComponent?)(object)((UUIScrollViewComponent)scrollViewWithScrollbar).ContentUIItem.Get());
		AUIBaseActor val2 = (CustomPresetListTemplate = (AUIBaseActor?)(object)((val is AUIBaseActor) ? val : null));
		if (((val2 != null) ? ((AActor)val2).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null) is TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener)
		{
			tsUiNavigationBehaviorListener.ScrollViewActor = ((UActorComponent)scrollViewWithScrollbar).GetOwner();
		}
		CurrentAssemblyItem = new MechaDiyCustomPresetItem
		{
			SkipDestroyActor = true
		};
		CurrentAssemblyItem.SetPresetClickCallback((int _, int _) =>
		{
			OnCurrentAssemblyClicked();
		});
		CurrentAssemblyItem.CreateThenShowByActor(((UActorComponent)item).GetOwner());
		CurrentAssemblyItem.RefreshCurrentAssembly(ConfigMultiTextLang.GetLocalTextNew("Mecha_DIYTemplate_ListItem_CurrentLoadout_Name", (string)null) ?? string.Empty);
		CustomPresetList = new GenericScrollViewNew<MechaDiyCustomPresetItem, MechaPresetPlanData>(scrollViewWithScrollbar, CreateCustomPresetItem, CustomPresetListTemplate);
	}

	private MechaDiyCustomPresetItem CreateCustomPresetItem()
	{
		MechaDiyCustomPresetItem mechaDiyCustomPresetItem = new MechaDiyCustomPresetItem();
		mechaDiyCustomPresetItem.SetPresetClickCallback(OnCustomPresetClicked);
		return mechaDiyCustomPresetItem;
	}

	private void ReloadCustomPresetList()
	{
		CustomPresetList?.RefreshByData(CustomPresetData.GetPresetPlans(), OnCustomPresetListRefreshed);
	}

	private void OnCustomPresetListRefreshed()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDestroyOrDestroying)
		{
			RefreshCustomPresetSelectionState();
			RefreshCustomPresetListDownNavigation();
			if (PendingScrollPresetId != 0)
			{
				int pendingScrollPresetId = PendingScrollPresetId;
				PendingScrollPresetId = 0;
				UniTaskExtensions.Forget(ScrollToPresetItemAsync(pendingScrollPresetId));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CScrollToPresetItemAsync_003Ed__70))]
	private UniTask ScrollToPresetItemAsync(int presetId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CScrollToPresetItemAsync_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.presetId = presetId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CScrollToPresetItemAsync_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCustomPresetListDownNavigation()
	{
		if (CustomPresetList == null)
		{
			return;
		}
		List<MechaDiyCustomPresetItem> scrollItemList = CustomPresetList.GetScrollItemList();
		int num = CustomPresetData.GetPresetPlans().Count - 1;
		AActor val = CurrentAssemblyItem?.GetRootActor();
		AActor firstItemActor = null;
		AActor lastItemActor = null;
		for (int i = 0; i < scrollItemList.Count; i++)
		{
			AActor rootActor = scrollItemList[i].GetRootActor();
			int gridIndex = scrollItemList[i].GridIndex;
			if (gridIndex == 0)
			{
				firstItemActor = rootActor;
			}
			if (gridIndex == num)
			{
				lastItemActor = rootActor;
			}
			SetListNavigation(rootActor, (gridIndex == num) ? val : null);
		}
		SetFixedItemNavigation(val, firstItemActor, lastItemActor);
	}

	private static void SetListNavigation(AActor? actor, AActor? downTarget)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (((actor != null) ? actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null) is TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener)
		{
			SNavigationMode navigationMode = tsUiNavigationBehaviorListener.NavigationMode;
			if (navigationMode != null)
			{
				navigationMode.DownMode = (EUISelectableNavigationMode)((downTarget == null) ? 1 : 2);
				navigationMode.DownActor = downTarget ?? actor;
				navigationMode.TopMode = (EUISelectableNavigationMode)1;
				navigationMode.TopActor = actor;
				tsUiNavigationBehaviorListener.NavigationMode = navigationMode;
			}
		}
	}

	private static void SetFixedItemNavigation(AActor? actor, AActor? firstItemActor, AActor? lastItemActor)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (((actor != null) ? actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null) is TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener)
		{
			SNavigationMode navigationMode = tsUiNavigationBehaviorListener.NavigationMode;
			if (navigationMode != null)
			{
				navigationMode.DownMode = (EUISelectableNavigationMode)((firstItemActor == null) ? 1 : 2);
				navigationMode.DownActor = firstItemActor ?? actor;
				navigationMode.TopMode = (EUISelectableNavigationMode)((lastItemActor == null) ? 1 : 2);
				navigationMode.TopActor = lastItemActor ?? actor;
				tsUiNavigationBehaviorListener.NavigationMode = navigationMode;
			}
		}
	}

	private void RefreshCustomPresetSelectionState()
	{
		CurrentAssemblyItem?.SetSelected(CustomSelection == EMechaDiyCustomPresetSelection.CurrentAssembly);
		if (CustomPresetList == null)
		{
			return;
		}
		int curIndex = CustomPresetData.GetCurIndex();
		foreach (MechaDiyCustomPresetItem scrollItem in CustomPresetList.GetScrollItemList())
		{
			scrollItem.SetSelected(CustomSelection == EMechaDiyCustomPresetSelection.SavedPreset && scrollItem.GridIndex == curIndex);
		}
	}

	private void OnCurrentAssemblyClicked()
	{
		if (CustomSelection != EMechaDiyCustomPresetSelection.CurrentAssembly)
		{
			CustomSelection = EMechaDiyCustomPresetSelection.CurrentAssembly;
			RefreshCustomPresetSelectionState();
			RefreshCurrentAssemblyState();
			RefreshActionButtonState(hasPreset: true);
			PreviewCurrentSelection();
			ShowSaveMaxTipsIfNeeded();
		}
	}

	private void OnCustomPresetClicked(int index, int presetId)
	{
		if (CustomSelection != EMechaDiyCustomPresetSelection.SavedPreset || CustomPresetData.GetCurIndex() != index)
		{
			IReadOnlyList<MechaPresetPlanData> presetPlans = CustomPresetData.GetPresetPlans();
			if (index >= 0 && index < presetPlans.Count && presetPlans[index].GetId() == presetId && CustomPresetData.TrySetCurIndex(index))
			{
				CustomSelection = EMechaDiyCustomPresetSelection.SavedPreset;
				RefreshCustomPresetSelectionState();
				RefreshCurrentPresetState(CustomPresetData.GetCurrentPreset());
				RefreshActionButtonState(hasPreset: true);
				PreviewCurrentSelection();
			}
		}
	}

	private bool IsPresetCountReached()
	{
		return MechaSystemModel.Instance.IsPresetCountReached(CurrentSuitData?.GetModelId() ?? 0);
	}

	private string GetNextPresetName()
	{
		return ConfigMultiTextLang.GetLocalTextNew("Mecha_NamingPopup_Input_Default_Name", (string)null) ?? string.Empty;
	}

	private void OnClickActionButton()
	{
		if (!IsRequesting)
		{
			switch (GetActionButtonState(GetCurrentPresetData().GetPresetPlans().Count > 0))
			{
			case EMechaDiyPresetActionButtonState.Save:
				SaveCurrentAssembly();
				break;
			case EMechaDiyPresetActionButtonState.Apply:
				ApplySelectedPreset();
				break;
			}
		}
	}

	private void SaveCurrentAssembly()
	{
		if (CurrentSuitData != null && !IsRequesting && !IsDestroyOrDestroying && !UiManager.Instance.IsViewOpen(EUiViewName.MechaDiyPresetNameInputView))
		{
			if (IsPresetCountReached())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MechaDiy_PresetSaveMaxTips");
				RefreshPresetView();
			}
			else
			{
				OpenPresetNameInputView(GetNextPresetName(), OnConfirmSavePresetAsync);
			}
		}
	}

	private bool CanEditSelectedPresetName()
	{
		if (CurrentMode == EMechaDiyPresetMode.Custom && CustomSelection == EMechaDiyCustomPresetSelection.SavedPreset)
		{
			return CustomPresetData.GetCurrentPreset() != null;
		}
		return false;
	}

	private void OnClickEditPresetName()
	{
		if (CanEditSelectedPresetName())
		{
			MechaPresetPlanData currentPreset = CustomPresetData.GetCurrentPreset();
			int presetId = currentPreset.GetId();
			MechaSuitData suitData = currentPreset.GetSuitData().Clone();
			OpenPresetNameInputView(currentPreset.GetName(), (string name) =>
			{
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				return OnConfirmEditPresetNameAsync(name, presetId, suitData);
			});
		}
	}

	private void OnClickCreatePreset()
	{
		if (IsPresetEditEntranceEnabled() && CurrentMode == EMechaDiyPresetMode.Custom && CurrentSuitData != null && !IsRequesting && !IsPresetCountReached())
		{
			OpenPresetNameInputView(GetNextPresetName(), OnConfirmCreatePresetAsync);
		}
	}

	private UniTask<ErrorCode> OnConfirmCreatePresetAsync(string name)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSuitData == null || IsDestroyOrDestroying || IsRequesting)
		{
			return UniTask.FromResult<ErrorCode>((ErrorCode)8);
		}
		int modelId = CurrentSuitData.GetModelId();
		HashSet<int> previousPresetIds = new HashSet<int>();
		foreach (MechaPresetPlanData presetPlan in MechaSystemModel.Instance.GetDiyData().GetPresetPlans())
		{
			previousPresetIds.Add(presetPlan.GetId());
		}
		IsRequesting = true;
		RefreshCurrentActionButtonState();
		return MechaSystemController.Instance.RequestCreatePresetAsync(name, MechaSystemUtil.BuildDefaultSuitData(modelId), (bool success) =>
		{
			OnCreatePresetFinished(success, modelId, previousPresetIds);
		});
	}

	private void OnCreatePresetFinished(bool success, int modelId, HashSet<int> previousPresetIds)
	{
		int num = OnSavePresetFinished(success, modelId, previousPresetIds);
		if (num != 0 && !IsDestroyOrDestroying)
		{
			MechaPresetPlanData currentPreset = CustomPresetData.GetCurrentPreset();
			if (currentPreset != null && currentPreset.GetId() == num)
			{
				MechaSystemController.Instance.OpenPresetEditView(num, currentPreset.GetSuitData().Clone());
			}
		}
	}

	private void OnClickEditPreset()
	{
		if (IsPresetEditEntranceEnabled() && CanEditSelectedPresetName() && !IsRequesting)
		{
			MechaPresetPlanData currentPreset = CustomPresetData.GetCurrentPreset();
			MechaSystemController.Instance.OpenPresetEditView(currentPreset.GetId(), currentPreset.GetSuitData().Clone());
		}
	}

	private void OpenPresetNameInputView(string inputText, Func<string, UniTask<ErrorCode>> confirmFunc)
	{
		if (!IsRequesting && !IsDestroyOrDestroying && !UiManager.Instance.IsViewOpen(EUiViewName.MechaDiyPresetNameInputView))
		{
			CommonInputViewData param = new CommonInputViewData
			{
				TitleTextArgs = new TableTextArgNew("Mecha_NamingPopup_Title"),
				ConfirmFunc = confirmFunc,
				InputText = inputText,
				DefaultText = (ConfigMultiTextLang.GetLocalTextNew("Mecha_NamingPopup_Input_Empty_Placeholder", (string)null) ?? string.Empty),
				IsCheckNone = true,
				NeedFunctionButton = false,
				BottomTipsText = string.Empty,
				BottomTipsColor = "000000",
				NeedCheckBlank = true
			};
			UiManager.Instance.OpenView(EUiViewName.MechaDiyPresetNameInputView, param);
		}
	}

	private UniTask<ErrorCode> OnConfirmSavePresetAsync(string name)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSuitData == null || IsDestroyOrDestroying || IsRequesting)
		{
			return UniTask.FromResult<ErrorCode>((ErrorCode)8);
		}
		int modelId = CurrentSuitData.GetModelId();
		HashSet<int> previousPresetIds = new HashSet<int>();
		foreach (MechaPresetPlanData presetPlan in MechaSystemModel.Instance.GetDiyData().GetPresetPlans())
		{
			previousPresetIds.Add(presetPlan.GetId());
		}
		IsRequesting = true;
		RefreshCurrentActionButtonState();
		return MechaSystemController.Instance.RequestCreatePresetAsync(name, CurrentSuitData, (bool success) =>
		{
			OnSavePresetFinished(success, modelId, previousPresetIds);
		});
	}

	private int OnSavePresetFinished(bool success, int modelId, HashSet<int> previousPresetIds)
	{
		IsRequesting = false;
		if (IsDestroyOrDestroying)
		{
			return 0;
		}
		int num = 0;
		if (success)
		{
			MechaSuitData? currentSuitData = CurrentSuitData;
			if (currentSuitData != null && currentSuitData.GetModelId() == modelId)
			{
				CustomPresetData.Refresh(modelId);
				IReadOnlyList<MechaPresetPlanData> presetPlans = CustomPresetData.GetPresetPlans();
				for (int i = 0; i < presetPlans.Count; i++)
				{
					if (!previousPresetIds.Contains(presetPlans[i].GetId()))
					{
						CustomPresetData.TrySetCurIndex(i);
						CustomSelection = EMechaDiyCustomPresetSelection.SavedPreset;
						num = presetPlans[i].GetId();
						break;
					}
				}
			}
		}
		PendingScrollPresetId = num;
		RefreshView();
		if (success)
		{
			MechaSuitData? currentSuitData2 = CurrentSuitData;
			if (currentSuitData2 != null && currentSuitData2.GetModelId() == modelId)
			{
				PreviewCurrentSelection();
			}
		}
		return num;
	}

	private UniTask<ErrorCode> OnConfirmEditPresetNameAsync(string name, int presetId, MechaSuitData suitData)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (IsDestroyOrDestroying || IsRequesting)
		{
			return UniTask.FromResult<ErrorCode>((ErrorCode)8);
		}
		IsRequesting = true;
		RefreshCurrentActionButtonState();
		return MechaSystemController.Instance.RequestEditPresetAsync(presetId, name, suitData, (bool success) =>
		{
			OnEditPresetNameFinished(success, suitData.GetModelId());
		});
	}

	private void OnEditPresetNameFinished(bool success, int modelId)
	{
		IsRequesting = false;
		if (IsDestroyOrDestroying)
		{
			return;
		}
		if (success)
		{
			MechaSuitData? currentSuitData = CurrentSuitData;
			if (currentSuitData != null && currentSuitData.GetModelId() == modelId)
			{
				CustomPresetData.Refresh(modelId);
			}
		}
		RefreshView();
	}

	private void OnClickDeleteCustomPreset()
	{
		if (IsRequesting || !CanDeleteSelectedPreset(CustomPresetData.GetPresetPlans().Count > 0))
		{
			return;
		}
		MechaPresetPlanData currentPreset = CustomPresetData.GetCurrentPreset();
		if (currentPreset != null)
		{
			int presetId = currentPreset.GetId();
			int deletedIndex = CustomPresetData.GetCurIndex();
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MechaDiyPresetDeleteConfirm);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				RequestDeletePreset(presetId, deletedIndex);
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void RequestDeletePreset(int presetId, int deletedIndex)
	{
		if (IsDestroyOrDestroying || IsRequesting)
		{
			return;
		}
		IsRequesting = true;
		RefreshPresetView();
		MechaSystemController.Instance.RequestDeletePreset(presetId, (bool success) =>
		{
			if (!IsDestroyOrDestroying)
			{
				IsRequesting = false;
				int num;
				if (success)
				{
					num = ((CurrentSuitData != null) ? 1 : 0);
					if (num != 0)
					{
						CustomPresetData.Refresh(CurrentSuitData.GetModelId());
						int num2 = deletedIndex - 1;
						if (num2 >= 0 && num2 < CustomPresetData.GetPresetPlans().Count && CustomPresetData.TrySetCurIndex(num2))
						{
							CustomSelection = EMechaDiyCustomPresetSelection.SavedPreset;
						}
						else
						{
							CustomSelection = EMechaDiyCustomPresetSelection.CurrentAssembly;
						}
					}
				}
				else
				{
					num = 0;
				}
				RefreshView();
				if (num != 0)
				{
					PreviewCurrentSelection();
				}
			}
		});
	}

	[AsyncStateMachine(typeof(_003CInitPartPaintViewAsync_003Ed__94))]
	private UniTask InitPartPaintViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPartPaintViewAsync_003Ed__94 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPartPaintViewAsync_003Ed__94>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnNavigationFocusChanged()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (IsDestroyOrDestroying || PartPaintList == null)
		{
			return;
		}
		TsUiNavigationBehaviorListener currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		if (currentNavigationFocusListener == null)
		{
			return;
		}
		if (TryGetPartPaintRowListener(currentNavigationFocusListener, out TsUiNavigationBehaviorListener rowListener))
		{
			if (PartPaintNavigationGroup == null)
			{
				PartPaintNavigationGroup = rowListener.GetNavigationGroup();
			}
			NavigationGroup partPaintNavigationGroup = PartPaintNavigationGroup;
			if (partPaintNavigationGroup != null && partPaintNavigationGroup.SelectableMemory)
			{
				LastPartPaintListener = rowListener;
				PartPaintNavigationGroup.LastSelectListener = rowListener;
			}
		}
		else if (LastPartPaintListener != null)
		{
			TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
			{
				RestorePartPaintMemory();
			}), (Stat)null, (string)null);
		}
	}

	private void RestorePartPaintMemory()
	{
		if (IsDestroyOrDestroying)
		{
			return;
		}
		NavigationGroup partPaintNavigationGroup = PartPaintNavigationGroup;
		if (partPaintNavigationGroup != null && partPaintNavigationGroup.SelectableMemory && PartPaintNavigationGroup.LastSelectListener == null)
		{
			TsUiNavigationBehaviorListener lastPartPaintListener = LastPartPaintListener;
			if (lastPartPaintListener != null && ((UnrealObject)lastPartPaintListener).IsValid() && lastPartPaintListener.IsCanFocus())
			{
				PartPaintNavigationGroup.LastSelectListener = lastPartPaintListener;
			}
		}
	}

	private bool TryGetPartPaintRowListener(TsUiNavigationBehaviorListener focusListener, out TsUiNavigationBehaviorListener rowListener)
	{
		rowListener = (IsPartPaintGridListener(focusListener) ? focusListener : UiNavigationLogic.FindUpNavigationListener(((UActorComponent)focusListener).GetOwner()));
		if (rowListener != null)
		{
			return IsPartPaintGridListener(rowListener);
		}
		return false;
	}

	private int GetPartPaintGridIndex(TsUiNavigationBehaviorListener? listener)
	{
		UUISelectableComponent val = listener?.GetSelectableComponent();
		if (val != null && PartPaintList != null)
		{
			return PartPaintList.ScrollView.GetGridIndexByChildComponent(val);
		}
		return -1;
	}

	private bool IsPartPaintGridListener(TsUiNavigationBehaviorListener listener)
	{
		if (PartPaintList == null)
		{
			return false;
		}
		UiNavigationScrollProxy? scrollProxy = listener.ScrollProxy;
		object obj;
		if (scrollProxy == null)
		{
			obj = null;
		}
		else
		{
			UUIScrollViewWithScrollbarComponent? scrollView = scrollProxy.ScrollView;
			obj = ((scrollView != null) ? ((UActorComponent)scrollView).GetOwner() : null);
		}
		AActor val = (AActor)obj;
		if (val != null && val == ((UActorComponent)PartPaintList.ScrollView).GetOwner())
		{
			return GetPartPaintGridIndex(listener) >= 0;
		}
		return false;
	}

	private void ReloadPartPaintList(MechaPresetPlanData? preset, MechaSuitData? suitData)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		if (suitData != null)
		{
			int modelId = preset?.GetModelId() ?? suitData.GetModelId();
			for (int i = 1; i <= 5; i++)
			{
				(int PartId, int ChromaId, int[] ZoneColors) partRowData = GetPartRowData(preset, suitData, i);
				int item = partRowData.PartId;
				int item2 = partRowData.ChromaId;
				int[] item3 = partRowData.ZoneColors;
				MechaDiyPresetPartItemData mechaDiyPresetPartItemData = new MechaDiyPresetPartItemData(modelId, i, item, item2, item3);
				IMultiTemplateGridData item4;
				if (!mechaDiyPresetPartItemData.HasPart)
				{
					IMultiTemplateGridData multiTemplateGridData = new MechaDiyPresetSimpleGridData
					{
						Data = mechaDiyPresetPartItemData
					};
					item4 = multiTemplateGridData;
				}
				else
				{
					IMultiTemplateGridData multiTemplateGridData = new MechaDiyPresetFullGridData
					{
						Data = mechaDiyPresetPartItemData
					};
					item4 = multiTemplateGridData;
				}
				list.Add(item4);
			}
		}
		PartPaintList?.RefreshByData(new MultiTemplateScrollViewRefreshContext(list)
		{
			ScrollToGridIndex = ((list.Count <= 0) ? (-1) : 0)
		});
		((ULGUIBehaviour)GetMultiTemplateScrollViewComponent(9)).RootUIComp.Get().SetUIActive(list.Count > 0);
	}

	private (int PartId, int ChromaId, int[] ZoneColors) GetPartRowData(MechaPresetPlanData? preset, MechaSuitData suitData, int partTypeId)
	{
		if (preset != null && preset.HasPartRows)
		{
			preset.TryGetPartRow(partTypeId, out var row);
			return (PartId: row.PartId, ChromaId: row.ChromaId, ZoneColors: row.ZoneColors ?? Array.Empty<int>());
		}
		int partId = suitData.GetPartId(partTypeId);
		MechaPartPaintData mechaPartPaintData = ((partId != 0) ? suitData.GetPartPaint(partId) : null);
		return (PartId: partId, ChromaId: mechaPartPaintData?.GetChromaId() ?? 0, ZoneColors: mechaPartPaintData?.GetZoneColors() ?? Array.Empty<int>());
	}

	private void RefreshPresetView()
	{
		IReadOnlyList<MechaPresetPlanData> presetPlans = CustomPresetData.GetPresetPlans();
		bool flag = presetPlans.Count > 0;
		GetItem(13).SetUIActive(true);
		GetItem(6).SetUIActive(!flag);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Mecha_DIYTemplate_List_Count_Name", (string)null);
		GetText(4).SetText($"{localTextNew} {presetPlans.Count}/{CustomPresetData.PresetPlansMaxCount}", true);
		switch (CustomSelection)
		{
		case EMechaDiyCustomPresetSelection.CurrentAssembly:
			RefreshCurrentAssemblyState();
			break;
		case EMechaDiyCustomPresetSelection.SavedPreset:
			RefreshCurrentPresetState(CustomPresetData.GetCurrentPreset());
			break;
		}
		RefreshActionButtonState(flag);
	}

	private void RefreshCurrentAssemblyState()
	{
		if (CurrentSuitData != null)
		{
			GetText(7).SetText(ConfigMultiTextLang.GetLocalTextNew("Mecha_DIYTemplate_ListItem_CurrentLoadout_Name", (string)null) ?? string.Empty, true);
			MechaAvatarItem?.SetUiActive(visibility: true);
			ReloadPartPaintList(null, CurrentSuitData);
		}
	}
}

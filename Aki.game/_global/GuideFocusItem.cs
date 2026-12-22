using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GuideFocusItem : UiPanelBase, IStaticVariableResetter
{
	private enum EFocusItem
	{
		ClickArea = 0,
		RectBg = 1,
		RectView = 2,
		TextPart = 3,
		PanelClickAnyWhere = TextPart
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__34_0;

		internal void _003CTryFinishByClick_003Eb__34_0(float _)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "DoCloseByFinished", default(ReadOnlySpan<(string, object)>));
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuideFocusItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuideFocusItem guideFocusItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = guideFocusItem.GetItem(3);
					guideFocusItem.TextPart = new FocusItemText(guideFocusItem);
					UniTask val = guideFocusItem.TextPart.OnlyCreateByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val2, ref this);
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
				guideFocusItem.AddChild(guideFocusItem.TextPart);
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

	private const int CANVAS_CLIP_FEATHER = 10;

	private const float GUIDE_CURSOR_FOLLOW_THRESHOLD = 0.5f;

	public static bool IsOpenLog;

	private FocusItemText? TextPart;

	public readonly GuideFocusView? Owner;

	private readonly UUIItem? AttachedItem;

	private readonly UUIItem? AttachedItemForShow;

	private UUIItem? MaskItem;

	public UUIItem? RectItem;

	public readonly Nullable Config;

	private bool IsFinishing;

	private bool IsDragging;

	private bool IsButtonDown;

	private UUIDraggableComponent? ParentDraggableComponent;

	private UUISelectableComponent? ParentSelectable;

	private ULGUIPointerEventData? DragEventData;

	private FVector2D MultiAttachPivot = new FVector2D(0f, 0f);

	private FVector MultiAttachPos = new FVector(0f, 0f, 0f);

	private bool HasExecutedClick;

	private UUIItem? GuideCursorFollowItem;

	private FVector2D LastGuideCursorViewportPos = new FVector2D(0f, 0f);

	private bool HasLastGuideCursorViewportPos;

	static GuideFocusItem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		IsOpenLog = false;
	}

	public static void ResetStaticDefaultValue()
	{
		IsOpenLog = false;
	}

	public GuideFocusItem(UUIItem attachedItem, UUIItem attachedItemForShow, GuideFocusView owner)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Owner = owner;
		Config = (GuideFocusNew)Owner.GetGuideStepInfo().ViewData.ViewConf;
		AttachedItem = attachedItem;
		AttachedItemForShow = attachedItemForShow;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnButtonClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__28))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		GuideFocusView owner = Owner;
		try
		{
			InitializeFocusItem(owner);
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ViewId", owner.GetViewId());
			buffer[1] = ("步骤Id", owner.GetGuideStepInfo()?.Id);
			instance.ErrorWithStack((ELogModule)52, (ELogAuthor)96, "聚焦引导控件初始化失败", ex, (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void InitializeFocusItem(GuideFocusView view)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected Obj, but got Unknown
		if (view.WaitToDestroy)
		{
			return;
		}
		UUIItem attachedItem = AttachedItem;
		AActor val = (ObjectUtils.IsValid((UObject)(object)attachedItem) ? ((UActorComponent)attachedItem).GetOwner() : null);
		if (!ObjectUtils.IsValid((UObject)(object)val))
		{
			view.CloseMe();
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		AActor? originalActor = GetOriginalActor();
		UActorComponent componentByClass = ((AActor)instance.GetChildActorByHierarchyIndex((AUIBaseActor)(object)((originalActor is AUIBaseActor) ? originalActor : null))).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass()));
		ULGUICanvas val2 = (ULGUICanvas)(object)((componentByClass is ULGUICanvas) ? componentByClass : null);
		GuideFocusNew value = Config.Value;
		if (value.OnlyFrame)
		{
			GetItem(3).SetUIActive(false);
		}
		else
		{
			GetItem(3).SetUIActive(true);
			TextPart.ShowText();
		}
		value = Config.Value;
		if (value.OnlyText)
		{
			GetItem(2).SetUIActive(false);
			val2.clipFeatherNew = new FMargin(0f, 0f, 0f, 0f);
		}
		else
		{
			GetItem(2).SetUIActive(true);
			val2.clipFeatherNew = new FMargin(10f, 10f, 10f, 10f);
		}
		MaskItem = GetItem(1);
		RectItem = GetItem(2);
		UUIItem? item = GetItem(1);
		value = Config.Value;
		item.SetUIActive(value.UseMask);
		UActorComponent componentByClass2 = val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISelectableComponent.StaticClass()));
		ParentSelectable = (UUISelectableComponent?)(object)((componentByClass2 is UUISelectableComponent) ? componentByClass2 : null);
		UUIButtonComponent button = GetButton(0);
		button.OnPointDownCallBack.Bind((Action)OnButtonPointerDownCallBack);
		button.OnPointUpCallBack.Bind((Action)OnButtonPointerUpCallBack);
		value = Config.Value;
		if (value.EnableHover)
		{
			button.OnPointEnterCallBack.Bind((Action)OnButtonHover);
			button.OnPointExitCallBack.Bind((Action)OnButtonUnHover);
		}
		UUIItem panelClickAnyWhere = GetItem(3);
		panelClickAnyWhere.SetUIActive(false);
		value = Config.Value;
		if (value.ClickAnywhere)
		{
			value = Config.Value;
			int clickAnywhereShowTime = value.ClickAnywhereShowTime;
			if (clickAnywhereShowTime > 0)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetRaycastTarget(false);
				TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
				{
					//IL_0012: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Unknown result type (might be due to invalid IL or missing references)
					panelClickAnyWhere.SetUIActive(true);
					((ULGUIBehaviour)button).RootUIComp.Get().SetRaycastTarget(true);
				}), Math.Min(clickAnywhereShowTime, 180000f), (Stat)null, (string)null, true, 1f);
			}
		}
		UActorComponent componentByClass3 = val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
		ParentDraggableComponent = (UUIDraggableComponent?)(object)((componentByClass3 is UUIDraggableComponent) ? componentByClass3 : null);
		UActorComponent componentByClass4 = ((UActorComponent)((ULGUIBehaviour)button).RootUIComp.Get()).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
		UActorComponent obj = ((componentByClass4 is UUIDraggableComponent) ? componentByClass4 : null);
		((UUIDraggableComponent)obj).OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
		{
			OnDraggablePointerDownCallBack(eventData);
		}));
		((UUIDraggableComponent)obj).OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
		{
			OnDraggablePointerBeginDragCallBack(eventData);
		}));
		((UUIDraggableComponent)obj).OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
		{
			OnDraggablePointerDragCallBack(eventData);
		}));
		((UUIDraggableComponent)obj).OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
		{
			OnDraggablePointerEndDragCallBack(eventData);
		}));
		((UUIDraggableComponent)obj).OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
		{
			OnDraggablePointerUpCallBack(eventData);
		}));
	}

	protected override void OnBeforeShow()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		InputDistributeController.Instance.BindTouches(new int[10] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }, OnTouch);
		GuideFocusView? owner = Owner;
		if (owner != null)
		{
			ref Nullable config = ref owner.Config;
			bool? flag;
			if (!config.HasValue)
			{
				flag = null;
			}
			else
			{
				GuideFocusNew valueOrDefault = config.GetValueOrDefault();
				flag = valueOrDefault.UseMask;
			}
			bool? flag2 = flag;
			if (flag2 == true)
			{
				UUIItem navigationTargetItem = GetNavigationTargetItem();
				if (navigationTargetItem != null)
				{
					GuideCursorFollowItem = navigationTargetItem;
					UiNavigationNewController.Instance.SetNavigationFocusForGuide(navigationTargetItem);
				}
				UiNavigationGlobalData.AddBlockListenerFocusTag("GuideFocus");
				return;
			}
		}
		if (ObjectUtils.IsValid((UObject)(object)ParentSelectable))
		{
			UUISelectableComponent? parentSelectable = ParentSelectable;
			if (parentSelectable != null)
			{
				parentSelectable.FocusListenerDelegate.Bind((Action)TryFinishByClick);
			}
		}
	}

	protected override void OnAfterHide()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		InputDistributeController.Instance.UnBindTouches(new _003C_003Ez__ReadOnlyArray<int>(new int[10] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }), OnTouch);
		GuideCursorFollowItem = null;
		HasLastGuideCursorViewportPos = false;
		GuideFocusView? owner = Owner;
		if (owner != null)
		{
			ref Nullable config = ref owner.Config;
			bool? flag;
			if (!config.HasValue)
			{
				flag = null;
			}
			else
			{
				GuideFocusNew valueOrDefault = config.GetValueOrDefault();
				flag = valueOrDefault.UseMask;
			}
			bool? flag2 = flag;
			if (flag2 == true)
			{
				UiNavigationGlobalData.DeleteBlockListenerFocusTag("GuideFocus");
				UiNavigationNewController.Instance.ResetNavigationFocusForGuide();
				return;
			}
		}
		if (ObjectUtils.IsValid((UObject)(object)ParentSelectable))
		{
			((FScriptDelegate)ParentSelectable.FocusListenerDelegate).Unbind();
		}
	}

	protected override void OnAfterShow()
	{
		Owner.ReadyToShow = true;
	}

	private void TryFinishByClick()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		GuideFocusNew value = Config.Value;
		if (!value.UseClick || IsFinishing)
		{
			return;
		}
		IsFinishing = true;
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "TryFinishByClick done", default(ReadOnlySpan<(string, object)>));
		}
		Owner.DoCloseByFinished();
		TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
		TTimerAction val = _003C_003Ec._003C_003E9__34_0;
		if (val == null)
		{
			TTimerAction val2 = (float _) =>
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "DoCloseByFinished", default(ReadOnlySpan<(string, object)>));
			};
			_003C_003Ec._003C_003E9__34_0 = val2;
			val = val2;
		}
		gameplayTimeInstance.Next(val, (Stat)null, (string)null);
	}

	private void OnButtonClick()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Invalid comparison between Unknown and I4
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Invalid comparison between Unknown and I4
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnButtonClick enter", default(ReadOnlySpan<(string, object)>));
		}
		UUISelectableComponent parentSelectable = ParentSelectable;
		TryFinishByClick();
		if (HasExecutedClick)
		{
			return;
		}
		HasExecutedClick = true;
		GuideFocusNew value = Config.Value;
		if (value.BlockUICallback || parentSelectable == null || !((UnrealObject)parentSelectable).IsValid() || parentSelectable == null || !parentSelectable.IsInteractable() || !AttachedItem.bIsUIActive)
		{
			return;
		}
		UUIExtendButtonComponent val = (UUIExtendButtonComponent)(object)((parentSelectable is UUIExtendButtonComponent) ? parentSelectable : null);
		if (val != null && !((FScriptDelegate)((UUIButtonComponent)val).OnClickCallBack).IsBound() && val.HelpGroupId > 0)
		{
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)75, "OnButtonClick execute parent SetDelegateForHelpClick UIExtendButtonComponent", default(ReadOnlySpan<(string, object)>));
			}
			HelpController.Instance.OpenHelpById(val.HelpGroupId);
			return;
		}
		UUIButtonComponent val2 = (UUIButtonComponent)(object)((parentSelectable is UUIButtonComponent) ? parentSelectable : null);
		if (val2 != null)
		{
			if (((FScriptDelegate)val2.OnClickCallBack).IsBound())
			{
				if (IsOpenLog)
				{
					Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnButtonClick execute parent OnClickCallBack UIButtonComponent", default(ReadOnlySpan<(string, object)>));
				}
				val2.OnClickCallBack.Execute();
			}
			return;
		}
		UUISelectableButtonComponent val3 = (UUISelectableButtonComponent)(object)((parentSelectable is UUISelectableButtonComponent) ? parentSelectable : null);
		if (val3 != null)
		{
			if (((FScriptDelegate)((UUIButtonComponent)val3).OnClickCallBack).IsBound())
			{
				if (IsOpenLog)
				{
					Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnButtonClick execute parent OnClickCallBack UISelectableButtonComponent", default(ReadOnlySpan<(string, object)>));
				}
				((UUIButtonComponent)val3).OnClickCallBack.Execute();
			}
			return;
		}
		UUIToggleComponent val4 = (UUIToggleComponent)(object)((parentSelectable is UUIToggleComponent) ? parentSelectable : null);
		if (val4 != null)
		{
			val4.SetState(!val4.IsOn, true);
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnButtonClick execute parent SetState UIToggleComponent", default(ReadOnlySpan<(string, object)>));
			}
			return;
		}
		UUIExtendToggle val5 = (UUIExtendToggle)(object)((parentSelectable is UUIExtendToggle) ? parentSelectable : null);
		if (val5 != null)
		{
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnButtonClick execute parent SetToggleState ETT_Checked UIExtendToggle", default(ReadOnlySpan<(string, object)>));
			}
			value = Config.Value;
			if (value.EnableAllToggleState)
			{
				if ((int)val5.GetToggleState() == 0)
				{
					val5.SetToggleState((EToggleState)1, true, false, false);
				}
				else if ((int)val5.GetToggleState() == 1)
				{
					val5.SetToggleState((EToggleState)0, true, false, false);
				}
			}
			else if ((int)val5.GetToggleState() == 0)
			{
				val5.SetToggleState((EToggleState)1, true, false, false);
			}
			if ((int)val5.GetToggleState() == 2 && val5.OnUndeterminedClicked != null && IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)96, "OnButtonClick execute parent OnUndeterminedClicked UIExtendToggle", default(ReadOnlySpan<(string, object)>));
				val5.OnUndeterminedClicked.Broadcast();
			}
			return;
		}
		UUISliderComponent val6 = (UUISliderComponent)(object)((parentSelectable is UUISliderComponent) ? parentSelectable : null);
		if (val6 != null && ((FScriptDelegate)val6.OnValueChangeCb).IsBound())
		{
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnButtonClick execute parent OnValueChangeCb UISliderComponent", default(ReadOnlySpan<(string, object)>));
			}
			val6.OnValueChangeCb.Execute(val6.Value);
		}
	}

	private void OnButtonPointerDownCallBack()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideFocusNew value = Config.Value;
		if (value.BlockUICallback || IsFinishing)
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnButtonPointerDownCallBack enter", default(ReadOnlySpan<(string, object)>));
		}
		UUISelectableComponent parentSelectable = ParentSelectable;
		if (parentSelectable == null || !((UnrealObject)parentSelectable).IsValid())
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnButtonPointerDownCallBack execute self", default(ReadOnlySpan<(string, object)>));
		}
		IsButtonDown = true;
		UUIButtonComponent val = (UUIButtonComponent)(object)((parentSelectable is UUIButtonComponent) ? parentSelectable : null);
		if (val != null)
		{
			if (((FScriptDelegate)val.OnPointDownCallBack).IsBound())
			{
				if (IsOpenLog)
				{
					Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnButtonPointerDownCallBack execute parent UIButtonComponent", default(ReadOnlySpan<(string, object)>));
				}
				val.OnPointDownCallBack.Execute();
			}
			return;
		}
		UUIExtendToggle val2 = (UUIExtendToggle)(object)((parentSelectable is UUIExtendToggle) ? parentSelectable : null);
		if (val2 != null && ((FScriptDelegate)val2.OnPointDownCallBack).IsBound())
		{
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnButtonPointerDownCallBack execute parent UIExtendToggle", default(ReadOnlySpan<(string, object)>));
			}
			val2.OnPointDownCallBack.Execute((EToggleState)1);
		}
	}

	private void OnButtonPointerUpCallBack()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideFocusNew value = Config.Value;
		if (value.BlockUICallback)
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnButtonPointerUpCallBack enter", default(ReadOnlySpan<(string, object)>));
		}
		UUISelectableComponent parentSelectable = ParentSelectable;
		if (parentSelectable == null || !((UnrealObject)parentSelectable).IsValid())
		{
			return;
		}
		IsButtonDown = false;
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnButtonPointerUpCallBack execute self TryFinishByClick", default(ReadOnlySpan<(string, object)>));
		}
		UUIButtonComponent val = (UUIButtonComponent)(object)((parentSelectable is UUIButtonComponent) ? parentSelectable : null);
		if (val != null)
		{
			if (((FScriptDelegate)val.OnPointUpCallBack).IsBound())
			{
				if (IsOpenLog)
				{
					Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnButtonPointerUpCallBack execute parent UIButtonComponent", default(ReadOnlySpan<(string, object)>));
				}
				TryFinishByClick();
				val.OnPointUpCallBack.Execute();
			}
			return;
		}
		UUIExtendToggle val2 = (UUIExtendToggle)(object)((parentSelectable is UUIExtendToggle) ? parentSelectable : null);
		if (val2 == null)
		{
			return;
		}
		if (((FScriptDelegate)val2.OnPointUpCallBack).IsBound())
		{
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnButtonPointerUpCallBack execute parent UIExtendToggle", default(ReadOnlySpan<(string, object)>));
			}
			TryFinishByClick();
			val2.OnPointUpCallBack.Execute((EToggleState)1);
		}
		if (((FScriptDelegate)val2.OnPointUpCallBackWithEventData).IsBound())
		{
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnButtonPointerUpCallBack execute parent UIExtendToggle", default(ReadOnlySpan<(string, object)>));
			}
			TryFinishByClick();
			val2.OnPointUpCallBackWithEventData.Execute((EToggleState)1, (ULGUIPointerEventData)null);
		}
	}

	private void OnButtonHover()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		GuideFocusNew value = Config.Value;
		if (value.BlockUICallback)
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)75, "OnButtonHover enter", default(ReadOnlySpan<(string, object)>));
		}
		UUISelectableComponent parentSelectable = ParentSelectable;
		if (parentSelectable == null || !((UnrealObject)parentSelectable).IsValid())
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)75, "OnButtonHover execute self", default(ReadOnlySpan<(string, object)>));
		}
		UUIButtonComponent val = (UUIButtonComponent)(object)((parentSelectable is UUIButtonComponent) ? parentSelectable : null);
		if (val != null)
		{
			if (((FScriptDelegate)val.OnPointEnterCallBack).IsBound())
			{
				if (IsOpenLog)
				{
					Log.Instance.Warn((ELogModule)52, (ELogAuthor)75, "OnButtonHover execute parent UIButtonComponent", default(ReadOnlySpan<(string, object)>));
				}
				val.OnPointEnterCallBack.Execute();
			}
			return;
		}
		UUIExtendToggle val2 = (UUIExtendToggle)(object)((parentSelectable is UUIExtendToggle) ? parentSelectable : null);
		if (val2 == null)
		{
			return;
		}
		if (((FMulticastScriptDelegate)val2.OnHover).IsBound())
		{
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)75, "OnButtonHover execute parent UIExtendToggle", default(ReadOnlySpan<(string, object)>));
			}
			val2.OnHover.Broadcast();
		}
		if (((FScriptDelegate)val2.OnPointEnterCallBack).IsBound())
		{
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)75, "OnButtonHover execute parent UIExtendToggle", default(ReadOnlySpan<(string, object)>));
			}
			EToggleState toggleState = val2.GetToggleState();
			val2.OnPointEnterCallBack.Execute(toggleState);
		}
	}

	private void OnButtonUnHover()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		GuideFocusNew value = Config.Value;
		if (value.BlockUICallback)
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)75, "OnButtonUnHover enter", default(ReadOnlySpan<(string, object)>));
		}
		UUISelectableComponent parentSelectable = ParentSelectable;
		if (parentSelectable == null || !((UnrealObject)parentSelectable).IsValid())
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)75, "OnButtonUnHover execute self", default(ReadOnlySpan<(string, object)>));
		}
		UUIButtonComponent val = (UUIButtonComponent)(object)((parentSelectable is UUIButtonComponent) ? parentSelectable : null);
		if (val != null)
		{
			if (((FScriptDelegate)val.OnPointExitCallBack).IsBound())
			{
				if (IsOpenLog)
				{
					Log.Instance.Warn((ELogModule)52, (ELogAuthor)75, "OnButtonUnHover execute parent UIButtonComponent", default(ReadOnlySpan<(string, object)>));
				}
				val.OnPointExitCallBack.Execute();
			}
			return;
		}
		UUIExtendToggle val2 = (UUIExtendToggle)(object)((parentSelectable is UUIExtendToggle) ? parentSelectable : null);
		if (val2 == null)
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)75, "OnButtonUnHover execute parent UIExtendToggle", default(ReadOnlySpan<(string, object)>));
		}
		val2.OnUnHover.Broadcast();
		if (((FScriptDelegate)val2.OnPointExitCallBack).IsBound())
		{
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)75, "OnButtonUnHover execute parent UIButtonComponent", default(ReadOnlySpan<(string, object)>));
			}
			EToggleState toggleState = val2.GetToggleState();
			val2.OnPointExitCallBack.Execute(toggleState);
		}
	}

	private void OnDraggablePointerDownCallBack(ULGUIPointerEventData eventData)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideFocusNew value = Config.Value;
		if (value.BlockUICallback || IsFinishing)
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerDownCallBack enter", default(ReadOnlySpan<(string, object)>));
		}
		UUIDraggableComponent parentDraggableComponent = ParentDraggableComponent;
		if (parentDraggableComponent == null || !((UnrealObject)parentDraggableComponent).IsValid())
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerDownCallBack execute self", default(ReadOnlySpan<(string, object)>));
		}
		if (((FScriptDelegate)parentDraggableComponent.OnPointerDownCallBack).IsBound())
		{
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerDownCallBack execute parent", default(ReadOnlySpan<(string, object)>));
			}
			parentDraggableComponent.OnPointerDownCallBack.Execute(eventData);
		}
	}

	private void OnDraggablePointerBeginDragCallBack(ULGUIPointerEventData eventData)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideFocusNew value = Config.Value;
		if (value.BlockUICallback || IsFinishing)
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerBeginDragCallBack enter", default(ReadOnlySpan<(string, object)>));
		}
		UUIDraggableComponent parentDraggableComponent = ParentDraggableComponent;
		if (parentDraggableComponent == null || !((UnrealObject)parentDraggableComponent).IsValid())
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerBeginDragCallBack execute self", default(ReadOnlySpan<(string, object)>));
		}
		IsDragging = true;
		if (((FScriptDelegate)parentDraggableComponent.OnPointerBeginDragCallBack).IsBound())
		{
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerBeginDragCallBack execute parent", default(ReadOnlySpan<(string, object)>));
			}
			parentDraggableComponent.OnPointerBeginDragCallBack.Execute(eventData);
		}
	}

	private void OnDraggablePointerDragCallBack(ULGUIPointerEventData eventData)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideFocusNew value = Config.Value;
		if (value.BlockUICallback || IsFinishing)
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerDragCallBack enter", default(ReadOnlySpan<(string, object)>));
		}
		UUIDraggableComponent parentDraggableComponent = ParentDraggableComponent;
		if (parentDraggableComponent == null || !((UnrealObject)parentDraggableComponent).IsValid())
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerDragCallBack execute self", default(ReadOnlySpan<(string, object)>));
		}
		DragEventData = eventData;
		if (((FScriptDelegate)parentDraggableComponent.OnPointerDragCallBack).IsBound())
		{
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerDragCallBack execute parent", default(ReadOnlySpan<(string, object)>));
			}
			parentDraggableComponent.OnPointerDragCallBack.Execute(eventData);
		}
	}

	private void OnDraggablePointerEndDragCallBack(ULGUIPointerEventData eventData)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideFocusNew value = Config.Value;
		if (value.BlockUICallback)
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerEndDragCallBack enter", default(ReadOnlySpan<(string, object)>));
		}
		UUIDraggableComponent parentDraggableComponent = ParentDraggableComponent;
		if (parentDraggableComponent == null || !((UnrealObject)parentDraggableComponent).IsValid())
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerEndDragCallBack execute self", default(ReadOnlySpan<(string, object)>));
		}
		IsDragging = false;
		if (((FScriptDelegate)parentDraggableComponent.OnPointerEndDragCallBack).IsBound())
		{
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerEndDragCallBack execute parent", default(ReadOnlySpan<(string, object)>));
			}
			parentDraggableComponent.OnPointerEndDragCallBack.Execute(eventData);
		}
	}

	private void OnDraggablePointerUpCallBack(ULGUIPointerEventData eventData)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideFocusNew value = Config.Value;
		if (value.BlockUICallback)
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerUpCallBack enter", default(ReadOnlySpan<(string, object)>));
		}
		UUIDraggableComponent parentDraggableComponent = ParentDraggableComponent;
		if (parentDraggableComponent == null || !((UnrealObject)parentDraggableComponent).IsValid())
		{
			return;
		}
		if (IsOpenLog)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerUpCallBack execute self", default(ReadOnlySpan<(string, object)>));
		}
		if (((FScriptDelegate)parentDraggableComponent.OnPointerUpCallBack).IsBound())
		{
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerUpCallBack execute parent", default(ReadOnlySpan<(string, object)>));
			}
			parentDraggableComponent.OnPointerUpCallBack.Execute(eventData);
			if (IsOpenLog)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "OnDraggablePointerUpCallBack execute TryFinishByClick", default(ReadOnlySpan<(string, object)>));
			}
			TryFinishByClick();
		}
	}

	public void OnBaseViewCloseWhenFinish()
	{
		TextPart.OnBaseViewCloseWhenFinish();
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		IsFinishing = true;
		if (IsDragging)
		{
			OnDraggablePointerEndDragCallBack(DragEventData);
			OnDraggablePointerUpCallBack(DragEventData);
			IsDragging = false;
			DragEventData = null;
		}
		if (IsButtonDown)
		{
			OnButtonPointerUpCallBack();
			IsButtonDown = false;
		}
		UUIButtonComponent button = GetButton(0);
		if (button == null)
		{
			return;
		}
		((FScriptDelegate)button.OnPointDownCallBack).Unbind();
		((FScriptDelegate)button.OnPointUpCallBack).Unbind();
		ref readonly Nullable config = ref Config;
		if (config.HasValue)
		{
			GuideFocusNew valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.EnableHover)
			{
				((FScriptDelegate)button.OnPointEnterCallBack).Unbind();
				((FScriptDelegate)button.OnPointExitCallBack).Unbind();
			}
		}
		AActor owner = ((UActorComponent)((ULGUIBehaviour)button).RootUIComp.Get()).GetOwner();
		UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass())) : null);
		UUIDraggableComponent val = (UUIDraggableComponent)(object)((obj is UUIDraggableComponent) ? obj : null);
		if (val != null)
		{
			((FScriptDelegate)val.OnPointerDownCallBack).Unbind();
			((FScriptDelegate)val.OnPointerBeginDragCallBack).Unbind();
			((FScriptDelegate)val.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)val.OnPointerEndDragCallBack).Unbind();
			((FScriptDelegate)val.OnPointerUpCallBack).Unbind();
		}
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification _)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideFocusNew value = Config.Value;
		if (value.BlockUICallback)
		{
			return;
		}
		int num = int.Parse(touchIdName);
		UUIButtonComponent button = GetButton(0);
		if (ObjectUtils.IsValid((UObject)(object)button) && ObjectUtils.IsValid((UObject)(object)AttachedItem))
		{
			TouchFingerData? touchFingerData = TouchFingerManager.Instance.GetTouchFingerData((EFingerIndex)num);
			object obj;
			if (touchFingerData == null)
			{
				obj = null;
			}
			else
			{
				ULGUIPointerEventData? pointerEventData = touchFingerData.GetPointerEventData();
				obj = ((pointerEventData != null) ? pointerEventData.pressComponent : null);
			}
			USceneComponent val = (USceneComponent)obj;
			if (val != null && ((UActorComponent)val).GetOwner() == ((UActorComponent)button).GetOwner())
			{
				EventSystem.Instance.Emit<int, AActor>(EEventName.GuideTouchIdInject, num, ((UActorComponent)AttachedItem).GetOwner());
			}
		}
	}

	public void OnTick(float delta)
	{
		if (!IsShowOrShowing)
		{
			return;
		}
		UUIItem? rootItem = RootItem;
		if (rootItem != null && ((UnrealObject)rootItem).IsValid())
		{
			UUIItem? attachedItem = AttachedItem;
			if (attachedItem != null && ((UnrealObject)attachedItem).IsValid())
			{
				ApplyButtonFollow();
				ApplyBgFollow();
				TickGamepadNavigationFocus();
				ApplyGuideCursorFollow();
				TextPart?.OnTick(delta);
			}
		}
	}

	private UUIItem? GetNavigationTargetItem()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		GuideFocusView? owner = Owner;
		if (owner == null || !owner.Config.HasValue)
		{
			return null;
		}
		if (!GuideController.Instance.CheckHasNewTagInHookNameForShow(Owner.Config.Value))
		{
			return AttachedItem;
		}
		return AttachedItemForShow;
	}

	private void TickGamepadNavigationFocus()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		GuideFocusView? owner = Owner;
		if (owner == null)
		{
			return;
		}
		ref Nullable config = ref owner.Config;
		bool? flag;
		if (!config.HasValue)
		{
			flag = null;
		}
		else
		{
			GuideFocusNew valueOrDefault = config.GetValueOrDefault();
			flag = valueOrDefault.TickGamepadNavigation;
		}
		bool? flag2 = flag;
		if (flag2 != true || IsFinishing || !Info.Instance.IsInGamepad())
		{
			return;
		}
		UUIItem navigationTargetItem = GetNavigationTargetItem();
		if (navigationTargetItem == null || !((UnrealObject)navigationTargetItem).IsValid() || !navigationTargetItem.IsUIActiveInHierarchy())
		{
			return;
		}
		AActor owner2 = ((UActorComponent)navigationTargetItem).GetOwner();
		if (!(((owner2 != null) ? owner2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null) is TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener) || string.IsNullOrWhiteSpace(tsUiNavigationBehaviorListener.GroupName))
		{
			return;
		}
		NavigationGroup navigationGroup = tsUiNavigationBehaviorListener.GetNavigationGroup();
		if (navigationGroup == null || navigationGroup.GroupType != 0)
		{
			return;
		}
		UiNavigationViewHandle currentViewHandle = UiNavigationViewManager.Instance.GetCurrentViewHandle();
		if (currentViewHandle == null || currentViewHandle.HasGamepadControlMouse())
		{
			return;
		}
		UiNavigationViewHandle uiNavigationViewHandle = tsUiNavigationBehaviorListener.PanelConfig?.ViewHandle;
		if (uiNavigationViewHandle != null && currentViewHandle == uiNavigationViewHandle)
		{
			TsUiNavigationBehaviorListener focusListener = currentViewHandle.GetFocusListener();
			ULGUIEventSystem? lguiEventSystem = LguiEventSystemManager.Instance.LguiEventSystem;
			USceneComponent val = ((lguiEventSystem != null) ? lguiEventSystem.navigationComponent : null);
			if (focusListener != tsUiNavigationBehaviorListener || currentViewHandle.IsNonNavigation() || (object)val != ((ULGUIBehaviour)tsUiNavigationBehaviorListener).RootUIComp.Get())
			{
				uiNavigationViewHandle.ResetNavigationDirty();
				GuideCursorFollowItem = navigationTargetItem;
				UiNavigationNewController.Instance.SetNavigationFocusForGuide(navigationTargetItem);
			}
		}
	}

	private void ApplyGuideCursorFollow()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInGamepad())
		{
			return;
		}
		UUIItem guideCursorFollowItem = GuideCursorFollowItem;
		if (guideCursorFollowItem == null || !((UnrealObject)guideCursorFollowItem).IsValid())
		{
			return;
		}
		FVector2D val = new FVector2D(0.5f, 0.5f);
		FVector2D positionInViewportWithPivot = guideCursorFollowItem.GetPositionInViewportWithPivot(true, ref val);
		if (HasLastGuideCursorViewportPos)
		{
			float num = Math.Abs(positionInViewportWithPivot.X - LastGuideCursorViewportPos.X);
			float num2 = Math.Abs(positionInViewportWithPivot.Y - LastGuideCursorViewportPos.Y);
			if (num < 0.5f && num2 < 0.5f)
			{
				return;
			}
		}
		LastGuideCursorViewportPos.X = positionInViewportWithPivot.X;
		LastGuideCursorViewportPos.Y = positionInViewportWithPivot.Y;
		HasLastGuideCursorViewportPos = true;
		UiNavigationNewController.Instance.RefreshNavigationMousePositionForGuide(guideCursorFollowItem);
	}

	public void OnDurationChange(float remainDuration)
	{
		if (GetActive())
		{
			TextPart?.OnDurationChange(remainDuration);
		}
	}

	public void ApplyButtonFollow()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected Obj, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected Obj, but got Unknown
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Expected Obj, but got Unknown
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Expected Obj, but got Unknown
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		UUIItem attachedItemForShow = AttachedItemForShow;
		FVectorDouble val = ((USceneComponent)attachedItemForShow).D_K2_GetComponentScale();
		FVectorDouble worldCenterOnRoot;
		float projWidth;
		float projHeight;
		if (Owner.GetGuideStepInfo().ViewData.IsMultiAttach)
		{
			List<UUIItem> multiAttachItems = Owner.GetGuideStepInfo().ViewData.GetMultiAttachItems();
			float[] array = new float[2] { 10000f, 10000f };
			float[] array2 = new float[2];
			foreach (UUIItem item in multiAttachItems ?? new List<UUIItem>())
			{
				(float, float, float, float) attachItemBound = GetAttachItemBound(item);
				array[0] = Math.Min(array[0], attachItemBound.Item1);
				array[1] = Math.Min(array[1], attachItemBound.Item2);
				array2[0] = Math.Max(array2[0], attachItemBound.Item3);
				array2[1] = Math.Max(array2[1], attachItemBound.Item4);
			}
			RootItem.SetPivot(MultiAttachPivot);
			MultiAttachPos.Set(array[1], array[0], MultiAttachPos.Z);
			RootItem.SetLGUISpaceAbsolutePosition(ref MultiAttachPos);
			RootItem.SetHeight(array2[0] - array[0]);
			RootItem.SetWidth(array2[1] - array[1]);
		}
		else if (TryProjectItemToUiRoot(attachedItemForShow, out worldCenterOnRoot, out projWidth, out projHeight))
		{
			RootItem.SetPivot(new FVector2D(0.5f, 0.5f));
			RootItem.SetWidth(projWidth);
			RootItem.SetHeight(projHeight);
			FHitResult val2 = new FHitResult();
			((USceneComponent)RootItem).D_K2_SetWorldLocation(worldCenterOnRoot, false, ref val2, false);
		}
		else
		{
			FHitResult val3 = new FHitResult();
			((USceneComponent)RootItem).D_K2_SetWorldLocation(((USceneComponent)attachedItemForShow).D_K2_GetComponentLocation(), false, ref val3, false);
			RootItem.SetPivot(attachedItemForShow.GetPivot());
			RootItem.SetHeight((float)((double)attachedItemForShow.Height * val.Y));
			RootItem.SetWidth((float)((double)attachedItemForShow.Width * val.X));
		}
		UUIItem attachedItem = AttachedItem;
		UUIItem val4 = ((ULGUIBehaviour)GetButton(0)).RootUIComp.Get();
		GuideFocusNew value = Config.Value;
		if (value.ClickAnywhere)
		{
			FHitResult val5 = new FHitResult();
			((USceneComponent)val4).D_K2_SetWorldLocation(((USceneComponent)UiLayer.Instance.UiRootItem).D_K2_GetComponentLocation(), false, ref val5, false);
			val4.SetPivot(UiLayer.Instance.UiRootItem.GetPivot());
			val4.SetHeight(UiLayer.Instance.UiRootItem.Height);
			val4.SetWidth(UiLayer.Instance.UiRootItem.Width);
			return;
		}
		value = Config.Value;
		UUIItem val6 = (value.ExpandClickArea ? attachedItemForShow : attachedItem);
		if (TryProjectItemToUiRoot(val6, out var worldCenterOnRoot2, out var projWidth2, out var projHeight2))
		{
			val4.SetPivot(new FVector2D(0.5f, 0.5f));
			((USceneComponent)val4).D_SetRelativeScale3D(new FVectorDouble(1.0, 1.0, 1.0));
			val4.SetWidth(projWidth2);
			val4.SetHeight(projHeight2);
			FHitResult val7 = new FHitResult();
			((USceneComponent)val4).D_K2_SetWorldLocation(worldCenterOnRoot2, false, ref val7, false);
		}
		else
		{
			val4.SetPivot(val6.GetPivot());
			val4.SetHeight(val6.Height);
			val4.SetWidth(val6.Width);
			((USceneComponent)val4).D_SetRelativeScale3D(((USceneComponent)val6).D_K2_GetComponentScale());
			FHitResult val8 = new FHitResult();
			((USceneComponent)val4).D_K2_SetWorldLocation(((USceneComponent)val6).D_K2_GetComponentLocation(), false, ref val8, false);
		}
	}

	public void ApplyBgFollow()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		GuideFocusNew value = Config.Value;
		if (value.UseMask)
		{
			UUIItem? maskItem = MaskItem;
			FHitResult val = new FHitResult();
			((USceneComponent)maskItem).D_K2_SetWorldLocation(((USceneComponent)UiLayer.Instance.UiRootItem).D_K2_GetComponentLocation(), false, ref val, false);
			maskItem.SetPivot(UiLayer.Instance.UiRootItem.GetPivot());
			maskItem.SetHeight(UiLayer.Instance.UiRootItem.Height);
			maskItem.SetWidth(UiLayer.Instance.UiRootItem.Width);
		}
	}

	private (float, float, float, float) GetAttachItemBound(UUIItem item)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (TryProjectItemRectOnUiRoot(item, out FTransformDouble _, out UUIItem _, out float minX, out float maxX, out float minY, out float maxY))
		{
			return (minY, minX, maxY, maxX);
		}
		FVector lGUISpaceCenterAbsolutePosition = item.GetLGUISpaceCenterAbsolutePosition();
		FVectorDouble val = ((USceneComponent)item).D_K2_GetComponentScale();
		double num = (double)item.Width * val.X;
		double num2 = (double)item.Height * val.Y;
		double num3 = (double)lGUISpaceCenterAbsolutePosition.Y - num2 / 2.0;
		double num4 = (double)lGUISpaceCenterAbsolutePosition.Y + num2 / 2.0;
		double num5 = (double)lGUISpaceCenterAbsolutePosition.X - num / 2.0;
		double num6 = (double)lGUISpaceCenterAbsolutePosition.X + num / 2.0;
		return ((float)num3, (float)num5, (float)num4, (float)num6);
	}

	private static bool TryProjectItemToUiRoot(UUIItem item, out FVectorDouble worldCenterOnRoot, out float projWidth, out float projHeight)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		worldCenterOnRoot = default;
		projWidth = 0f;
		projHeight = 0f;
		if (!TryProjectItemRectOnUiRoot(item, out FTransformDouble rootTransform, out UUIItem uiRoot, out float minX, out float maxX, out float minY, out float maxY))
		{
			return false;
		}
		projWidth = maxX - minX;
		projHeight = maxY - minY;
		FVector2D localSpaceCenter = uiRoot.GetLocalSpaceCenter();
		float num = (minX + maxX) * 0.5f - uiRoot.Width * 0.5f + localSpaceCenter.X;
		float num2 = (minY + maxY) * 0.5f - uiRoot.Height * 0.5f + localSpaceCenter.Y;
		worldCenterOnRoot = UKismetMathLibrary.D_TransformLocation(ref rootTransform, new FVectorDouble((double)num, (double)num2, 0.0));
		return true;
	}

	private static bool TryProjectItemRectOnUiRoot(UUIItem item, out FTransformDouble rootTransform, out UUIItem uiRoot, out float minX, out float maxX, out float minY, out float maxY)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		rootTransform = default;
		uiRoot = UiLayer.Instance.UiRootItem;
		minX = 0f;
		maxX = 0f;
		minY = 0f;
		maxY = 0f;
		UUIItem obj = uiRoot;
		if (obj == null || !((UnrealObject)obj).IsValid() || !item.IsScreenSpaceOverlayUI())
		{
			return false;
		}
		ULGUIBPLibrary.GetUIWorldPosForceUpdate(item);
		rootTransform = ((USceneComponent)uiRoot).D_K2_GetComponentToWorld();
		FVectorDouble val = UKismetMathLibrary.D_InverseTransformLocation(ref rootTransform, ((USceneComponent)item).D_K2_GetComponentLocation());
		FVectorDouble val2 = UKismetMathLibrary.D_InverseTransformDirection(ref rootTransform, ((USceneComponent)item).D_GetUpVector());
		if (Math.Abs(val.Z) <= 0.05 && Math.Abs(val2.Z) >= 0.9999)
		{
			return false;
		}
		FVector2D val3 = new FVector2D(0f, 0f);
		FVector2D positionInViewportWithPivotNormalized = item.GetPositionInViewportWithPivotNormalized(false, ref val3);
		val3 = new FVector2D(1f, 0f);
		FVector2D positionInViewportWithPivotNormalized2 = item.GetPositionInViewportWithPivotNormalized(false, ref val3);
		val3 = new FVector2D(0f, 1f);
		FVector2D positionInViewportWithPivotNormalized3 = item.GetPositionInViewportWithPivotNormalized(false, ref val3);
		val3 = new FVector2D(1f, 1f);
		FVector2D positionInViewportWithPivotNormalized4 = item.GetPositionInViewportWithPivotNormalized(false, ref val3);
		float num = Math.Min(Math.Min(positionInViewportWithPivotNormalized.X, positionInViewportWithPivotNormalized2.X), Math.Min(positionInViewportWithPivotNormalized3.X, positionInViewportWithPivotNormalized4.X));
		float num2 = Math.Max(Math.Max(positionInViewportWithPivotNormalized.X, positionInViewportWithPivotNormalized2.X), Math.Max(positionInViewportWithPivotNormalized3.X, positionInViewportWithPivotNormalized4.X));
		float num3 = Math.Min(Math.Min(positionInViewportWithPivotNormalized.Y, positionInViewportWithPivotNormalized2.Y), Math.Min(positionInViewportWithPivotNormalized3.Y, positionInViewportWithPivotNormalized4.Y));
		float num4 = Math.Max(Math.Max(positionInViewportWithPivotNormalized.Y, positionInViewportWithPivotNormalized2.Y), Math.Max(positionInViewportWithPivotNormalized3.Y, positionInViewportWithPivotNormalized4.Y));
		if (num2 <= num || num4 <= num3)
		{
			return false;
		}
		float width = uiRoot.Width;
		float height = uiRoot.Height;
		minX = num * width;
		maxX = num2 * width;
		minY = num3 * height;
		maxY = num4 * height;
		return true;
	}
}

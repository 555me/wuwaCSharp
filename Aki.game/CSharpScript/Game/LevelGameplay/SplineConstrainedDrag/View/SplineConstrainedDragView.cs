using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Define;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGameplay.SplineConstrainedDrag.View;

public class SplineConstrainedDragView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildType
	{
		Caption,
		Title,
		Desc,
		Draggable,
		PanelHotKeyA,
		PanelHotKeyB,
		PanelHotKeyC,
		PanelHotKeyD,
		TxtTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SplineConstrainedDragView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SplineConstrainedDragView splineConstrainedDragView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					splineConstrainedDragView.CaptionItem = new PopupCaptionItem();
					UniTask val = splineConstrainedDragView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)splineConstrainedDragView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				splineConstrainedDragView.CaptionItem.SetHelpBtnActive(state: true);
				splineConstrainedDragView.CaptionItem.SetCloseCallBack(splineConstrainedDragView.OnCloseButtonClick);
				splineConstrainedDragView.CaptionItem.SetHelpCallBack(splineConstrainedDragView.OnHelpButtonClick);
				SplineConstrainedDragModel instance = SplineConstrainedDragModel.Instance;
				string titleTid = instance.GetTitleTid();
				if (titleTid != null && !StringUtils.IsBlank(titleTid))
				{
					UUIText? text = splineConstrainedDragView.GetText(1);
					if (text != null)
					{
						text.SetText(PublicUtil.Instance.GetConfigTextByKey(titleTid), true);
					}
				}
				string descTid = instance.GetDescTid();
				if (descTid != null && !StringUtils.IsBlank(descTid))
				{
					UUIText? text2 = splineConstrainedDragView.GetText(2);
					if (text2 != null)
					{
						text2.SetText(PublicUtil.Instance.GetConfigTextByKey(descTid), true);
					}
				}
				string hintTid = instance.GetHintTid();
				if (hintTid != null && !StringUtils.IsBlank(hintTid))
				{
					UUIText? text3 = splineConstrainedDragView.GetText(8);
					if (text3 != null)
					{
						text3.SetText(PublicUtil.Instance.GetConfigTextByKey(hintTid), true);
					}
				}
				splineConstrainedDragView.CaptionItem.SetCloseBtnActive(!instance.GetDisableExit());
				splineConstrainedDragView.RefreshHintPanels();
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

	private PopupCaptionItem? CaptionItem;

	private bool? LastHintIsGamepad;

	private int LastHintDraggableCount = -1;

	private Nullable LastHintType;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		UUIDraggableComponent? draggable = GetDraggable(3);
		draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragMoved);
		draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
		draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnded);
		draggable.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
		draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnded);
		draggable.OnPointerScrollCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerScrollCallBack);
		InputDistributeController.Instance.BindAxis("UiScroll1", OnAxis);
		InputDistributeController.Instance.BindAxis("UiScroll2", OnAxis);
		InputDistributeController.Instance.BindAction("UI键盘Q手柄LB", OnInput);
		InputDistributeController.Instance.BindAction("UI键盘E手柄RB", OnInput);
		InputDistributeController.Instance.BindAction("UI左摇杆上", OnInput);
		InputDistributeController.Instance.BindAction("UI左摇杆下", OnInput);
		InputDistributeController.Instance.BindAction("UI左摇杆左", OnInput);
		InputDistributeController.Instance.BindAction("UI左摇杆右", OnInput);
		EventSystem.Instance.Add(EEventName.DragActorPlayConditionRecheck, (Action)OnHintPanelRecheck);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.DragActorPlayConditionRecheck, (Action)OnHintPanelRecheck);
		UUIDraggableComponent? draggable = GetDraggable(3);
		((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerDownCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerUpCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerScrollCallBack).Unbind();
		InputDistributeController.Instance.UnBindAxis("UiScroll1", OnAxis);
		InputDistributeController.Instance.UnBindAxis("UiScroll2", OnAxis);
		InputDistributeController.Instance.UnBindAction("UI键盘Q手柄LB", OnInput);
		InputDistributeController.Instance.UnBindAction("UI键盘E手柄RB", OnInput);
		InputDistributeController.Instance.UnBindAction("UI左摇杆上", OnInput);
		InputDistributeController.Instance.UnBindAction("UI左摇杆下", OnInput);
		InputDistributeController.Instance.UnBindAction("UI左摇杆左", OnInput);
		InputDistributeController.Instance.UnBindAction("UI左摇杆右", OnInput);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshHintPanels()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Invalid comparison between Unknown and I4
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Invalid comparison between Unknown and I4
		SplineConstrainedDragModel instance = SplineConstrainedDragModel.Instance;
		bool flag = Info.Instance.IsInGamepad();
		int draggableCount = SplineConstrainedDragController.Instance.GetDraggableCount();
		Nullable val = instance.GetActiveSplineConstrainedDrag()?.GetDragHintType();
		if (LastHintIsGamepad == flag && LastHintDraggableCount == draggableCount && LastHintType == val)
		{
			return;
		}
		LastHintIsGamepad = flag;
		LastHintDraggableCount = draggableCount;
		LastHintType = val;
		UUIItem item = GetItem(4);
		UUIItem item2 = GetItem(5);
		UUIItem item3 = GetItem(6);
		UUIItem item4 = GetItem(7);
		UUIText text = GetText(8);
		if (!flag)
		{
			if (item != null)
			{
				item.SetUIActive(false);
			}
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
		}
		else
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			if (item != null)
			{
				item.SetUIActive(draggableCount > 1);
			}
			if (item2 != null)
			{
				item2.SetUIActive(val == (Nullable)0);
			}
			if (item3 != null)
			{
				item3.SetUIActive((int)val.GetValueOrDefault() == 1);
			}
			if (item4 != null)
			{
				item4.SetUIActive((int)val.GetValueOrDefault() == 2);
			}
		}
	}

	private void OnHintPanelRecheck()
	{
		RefreshHintPanels();
	}

	private void OnHelpButtonClick()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("DragActorPlayGuideGroupId");
		int helpGroupId = ((intConfig.HasValue && intConfig > 0) ? intConfig.Value : 10001);
		HelpController.Instance.OpenHelpById(helpGroupId);
	}

	private void OnCloseButtonClick()
	{
		SplineConstrainedDragController.Instance.DisableDragActorPlay();
	}

	private void OnDragBegin(ULGUIPointerEventData? eventData)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null)
		{
			if (SundryModel.Instance.GetModuleDebugLevel("SplineConstrainedDrag") >= 5)
			{
				Log.Instance.Info((ELogModule)107, (ELogAuthor)73, "[SplineConstrainedDragView] OnDragBegin", new ReadOnlySpan<(string, object)>(("eventData", (object)eventData)));
			}
			SplineConstrainedDragController.Instance.OnPointerBegin((IVector)(object)eventData.pointerPosition);
		}
	}

	private void OnDragMoved(ULGUIPointerEventData? eventData)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null && eventData.isDragging)
		{
			if (SundryModel.Instance.GetModuleDebugLevel("SplineConstrainedDrag") >= 5)
			{
				Log.Instance.Info((ELogModule)107, (ELogAuthor)73, "[SplineConstrainedDragView] OnDragMoved", new ReadOnlySpan<(string, object)>(("eventData", (object)eventData)));
			}
			SplineConstrainedDragController.Instance.OnPointerMove((IVector)(object)eventData.pointerPosition);
		}
	}

	private void OnDragEnded(ULGUIPointerEventData? eventData)
	{
		if (SundryModel.Instance.GetModuleDebugLevel("SplineConstrainedDrag") >= 5)
		{
			Log.Instance.Info((ELogModule)107, (ELogAuthor)73, "[SplineConstrainedDragView] OnDragEnded", new ReadOnlySpan<(string, object)>(("eventData", (object)eventData)));
		}
		SplineConstrainedDragController.Instance.OnPointerEnd();
	}

	private void OnPointerScrollCallBack(ULGUIPointerEventData? eventData)
	{
	}

	private void OnAxis(string axisName, float value, InputIdentification identification)
	{
		if (SundryModel.Instance.GetModuleDebugLevel("SplineConstrainedDrag") >= 7)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("axisName", axisName);
			buffer[1] = ("value", value);
			instance.Info((ELogModule)107, (ELogAuthor)73, "[SplineConstrainedDragView] OnAxis", (ReadOnlySpan<(string, object)>)buffer);
		}
		SplineConstrainedDragController.Instance.OnGamepadAxis(axisName, value);
	}

	private void OnInput(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification identification)
	{
		if (SundryModel.Instance.GetModuleDebugLevel("SplineConstrainedDrag") >= 7)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("actionName", actionName);
			buffer[1] = ("actionType", actionType);
			instance.Info((ELogModule)107, (ELogAuthor)73, "[SplineConstrainedDragView] OnInput", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (actionType == InputDistributeDefine.EActionType.Press)
		{
			switch (actionName)
			{
			case "UI键盘Q手柄LB":
				SplineConstrainedDragController.Instance.SwitchActiveDragByStep(EGamepadSwitchStep.Previous);
				break;
			case "UI键盘E手柄RB":
				SplineConstrainedDragController.Instance.SwitchActiveDragByStep(EGamepadSwitchStep.Next);
				break;
			case "UI左摇杆上":
				SplineConstrainedDragController.Instance.SwitchActiveDragByDirection(EGamepadSwitchDirection.Up);
				break;
			case "UI左摇杆左":
				SplineConstrainedDragController.Instance.SwitchActiveDragByDirection(EGamepadSwitchDirection.Left);
				break;
			case "UI左摇杆右":
				SplineConstrainedDragController.Instance.SwitchActiveDragByDirection(EGamepadSwitchDirection.Right);
				break;
			case "UI左摇杆下":
				SplineConstrainedDragController.Instance.SwitchActiveDragByDirection(EGamepadSwitchDirection.Down);
				break;
			}
		}
	}
}

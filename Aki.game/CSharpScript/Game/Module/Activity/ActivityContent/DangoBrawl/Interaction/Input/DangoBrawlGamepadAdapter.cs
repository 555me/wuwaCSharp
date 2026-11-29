using System;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Sticky;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Input;

public class DangoBrawlGamepadAdapter : IDangobrawlInputAdapter
{
	private enum EEaPhase
	{
		None,
		Pick,
		Settle
	}

	private readonly DangoBrawlDragCtrl DragCtrl;

	private readonly DangoBrawlStickyCtrl StickyCtrl;

	private readonly InteractionStateMachine Fsm;

	private EEaPhase Phase;

	public EInputPlatform Platform => EInputPlatform.Gamepad;

	public DangoBrawlGamepadAdapter(DangoBrawlDragCtrl dragCtrl, DangoBrawlStickyCtrl stickyCtrl, InteractionStateMachine fsm)
	{
		DragCtrl = dragCtrl;
		StickyCtrl = stickyCtrl;
		Fsm = fsm;
	}

	public void Start()
	{
		InputDistributeController.Instance.BindActionIgnoreLimit("UI键盘F手柄A", OnConfirmAction);
	}

	public void Stop()
	{
		InputDistributeController.Instance.UnBindActionIgnoreLimit("UI键盘F手柄A", OnConfirmAction);
		Phase = EEaPhase.None;
	}

	public void OnTick(float _)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		ULGUIPointerEventData? pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
		Nullable val = ((pointerEventData != null) ? new Nullable(pointerEventData.pointerPosition) : ((Nullable)null));
		if (val.HasValue)
		{
			FVector valueOrDefault = val.GetValueOrDefault();
			if (DragCtrl.IsDragging)
			{
				DragCtrl.UpdateDrag(valueOrDefault);
			}
			else if (Fsm.IsSticky())
			{
				StickyCtrl.UpdateMove(valueOrDefault);
			}
		}
	}

	private void OnConfirmAction(string _, InputDistributeDefine.EActionType actionType, InputIdentification __)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (actionType == InputDistributeDefine.EActionType.Press)
		{
			Phase = ((!DragCtrl.IsDragging && !Fsm.IsBlocking()) ? EEaPhase.Pick : EEaPhase.Settle);
		}
		else
		{
			if (Phase != EEaPhase.Settle)
			{
				return;
			}
			Phase = EEaPhase.None;
			ULGUIPointerEventData? pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
			Nullable val = ((pointerEventData != null) ? new Nullable(pointerEventData.pointerPosition) : ((Nullable)null));
			if (val.HasValue)
			{
				FVector valueOrDefault = val.GetValueOrDefault();
				if (DragCtrl.IsDragging)
				{
					UniTaskExtensions.Forget(DragCtrl.EndDrag(valueOrDefault));
				}
				else if (Fsm.IsSticky())
				{
					UniTaskExtensions.Forget(StickyCtrl.Place(valueOrDefault));
				}
				else if (Fsm.IsHolding() && DragCtrl.IsHoveringBlockingItem())
				{
					DragCtrl.ResumeBlockingSession(valueOrDefault);
				}
			}
		}
	}

	public UniTask OnPointerClick(EDragSourceKind source, IDangoBrawlDraggableView view, FVector pointerPos)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (DangoBrawlViewManager.TryBlockIfThreeChoose())
		{
			return UniTask.CompletedTask;
		}
		if (Phase != EEaPhase.Pick || DragCtrl.IsDragging || Fsm.IsBlocking())
		{
			return UniTask.CompletedTask;
		}
		return DragCtrl.BeginDrag(source, view, pointerPos);
	}

	public UniTask OnPointerBeginDrag(EDragSourceKind source, IDangoBrawlDraggableView view, FVector pointerPos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public void OnPointerDrag(FVector pointerPos)
	{
	}

	public UniTask OnPointerEndDrag(FVector pointerPos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}
}

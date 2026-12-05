using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Input;

public class DangoBrawlMobileAdapter : IDangobrawlInputAdapter
{
	private readonly DangoBrawlDragCtrl DragCtrl;

	public EInputPlatform Platform => EInputPlatform.Mobile;

	public DangoBrawlMobileAdapter(DangoBrawlDragCtrl dragCtrl)
	{
		DragCtrl = dragCtrl;
	}

	public void Start()
	{
		InputDistributeController.Instance.BindTouch(1, OnSecondFingerTouch);
	}

	public void Stop()
	{
		InputDistributeController.Instance.UnBindTouch(1, OnSecondFingerTouch);
	}

	private void OnSecondFingerTouch(string _, InputDistributeDefine.ITouchData touchData, InputIdentification __)
	{
		Log.Instance.Info((ELogModule)345, (ELogAuthor)107, "charsiew : [旋转/Touch2] touchType=" + touchData.TouchType.ToString() + " draggingUid=" + (DragCtrl.DraggingUid?.ToString() ?? "null"), default(ReadOnlySpan<(string, object)>));
		if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchBegin)
		{
			int? draggingUid = DragCtrl.DraggingUid;
			if (draggingUid.HasValue)
			{
				int valueOrDefault = draggingUid.GetValueOrDefault();
				Log.Instance.Info((ELogModule)345, (ELogAuthor)107, "charsiew : [旋转/Touch2] 拖拽中第二指按下 → 旋转 uid=" + valueOrDefault, default(ReadOnlySpan<(string, object)>));
				EventSystem.Instance.Emit(EEventName.OnDangoBrawlRotateRequest, valueOrDefault);
			}
		}
	}

	public void OnTick(float delta)
	{
	}

	public UniTask OnPointerClick(EDragSourceKind source, IDangoBrawlDraggableView view, FVector pointerPos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public UniTask OnPointerBeginDrag(EDragSourceKind source, IDangoBrawlDraggableView view, FVector pointerPos)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return DragCtrl.BeginDrag(source, view, pointerPos);
	}

	public void OnPointerDrag(FVector pointerPos)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		DragCtrl.UpdateDrag(pointerPos);
	}

	public UniTask OnPointerEndDrag(FVector pointerPos)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return DragCtrl.EndDrag(pointerPos);
	}
}

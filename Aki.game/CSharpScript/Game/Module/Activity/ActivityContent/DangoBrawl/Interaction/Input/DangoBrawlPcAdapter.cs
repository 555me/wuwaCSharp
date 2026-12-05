using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Sticky;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Input;

public class DangoBrawlPcAdapter : IDangobrawlInputAdapter
{
	private readonly DangoBrawlDragCtrl DragCtrl;

	private readonly DangoBrawlStickyCtrl Sticky;

	private readonly InteractionStateMachine Fsm;

	private bool PrevLeftMouseDown;

	private bool WasStickyLastFrame;

	public EInputPlatform Platform => EInputPlatform.Pc;

	private TsCharacterController? CharacterController => Global.CharacterController;

	public DangoBrawlPcAdapter(DangoBrawlDragCtrl dragCtrl, DangoBrawlStickyCtrl sticky, InteractionStateMachine fsm)
	{
		DragCtrl = dragCtrl;
		Sticky = sticky;
		Fsm = fsm;
	}

	public void Start()
	{
	}

	public void Stop()
	{
	}

	public void OnTick(float _)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (CharacterController == null)
		{
			return;
		}
		bool flag = ((APlayerController)CharacterController).IsInputKeyDown(new FKey
		{
			KeyName = new FName((string)EKey.LeftMouseButton)
		});
		bool flag2 = PrevLeftMouseDown && !flag;
		PrevLeftMouseDown = flag;
		Vector2D cursorPosition = CharacterController.GetCursorPosition();
		if (cursorPosition == null)
		{
			return;
		}
		FVector pointerPos = new FVector((float)cursorPosition.X, (float)cursorPosition.Y, 0f);
		if (DragCtrl.IsDragging)
		{
			WasStickyLastFrame = false;
			DragCtrl.UpdateDrag(pointerPos);
			if (flag2)
			{
				UniTaskExtensions.Forget(DragCtrl.EndDrag(pointerPos));
			}
			return;
		}
		bool flag3 = Fsm.IsSticky();
		if (flag3)
		{
			Sticky.UpdateMove(pointerPos);
			if (WasStickyLastFrame & flag2)
			{
				UniTaskExtensions.Forget(Sticky.Place(pointerPos));
			}
		}
		WasStickyLastFrame = flag3;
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

using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;
using UnrealEngine.Extension;

public class ProjectionPhotoShowItem : UiPanelBase
{
	private enum EViewComponent
	{
		Root,
		TexPhoto,
		SprNormal,
		SprDragIn,
		SprPut
	}

	private enum State
	{
		Normal,
		DragIn,
		Put
	}

	private const float BaselineWidth = 1920f;

	private const float BaselineHeight = 1080f;

	private const float DebugPrintDurationSec = 5f;

	private const string DebugPrintDecimals = "F3";

	private UUIButtonComponent? ButtonRoot;

	private UUISprite? NormalSprite;

	private UUISprite? DragInSprite;

	private UUISprite? PutSprite;

	private bool IsHidden = true;

	private bool InRange;

	private bool IsDragging;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite))
		};
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		ButtonRoot = GetButton(0);
		NormalSprite = GetSprite(2);
		DragInSprite = GetSprite(3);
		PutSprite = GetSprite(4);
		UActorComponent componentByClass = ((UActorComponent)ButtonRoot).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		((UUIItem)((componentByClass is UUIItem) ? componentByClass : null)).SetRaycastTarget(true);
		SetHidden(isHidden: false);
		return base.OnBeforeStartAsync();
	}

	protected override void OnStart()
	{
		base.OnStart();
		ButtonRoot.OnPointEnterCallBack.Bind((Action)OnPointEnter);
		ButtonRoot.OnPointExitCallBack.Bind((Action)OnPointExit);
		EventSystem.Instance.Add(EEventName.OnProjectionPhotoItemStartDrag, (Action)OnProjectionPhotoItemStartDrag);
		EventSystem.Instance.Add(EEventName.OnProjectionPhotoItemEndDrag, (Action)OnProjectionPhotoItemEndDrag);
		EventSystem.Instance.Add(EEventName.OnProjectionPhotoItemDragCancel, (Action)OnPointExit);
		UpdateRootScaleToMatch3D();
		EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)OnViewPortSizeChanged);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		((FScriptDelegate)ButtonRoot.OnPointEnterCallBack).Unbind();
		((FScriptDelegate)ButtonRoot.OnPointExitCallBack).Unbind();
		EventSystem.Instance.Remove(EEventName.OnProjectionPhotoItemStartDrag, (Action)OnProjectionPhotoItemStartDrag);
		EventSystem.Instance.Remove(EEventName.OnProjectionPhotoItemEndDrag, (Action)OnProjectionPhotoItemEndDrag);
		EventSystem.Instance.Remove(EEventName.OnProjectionPhotoItemDragCancel, (Action)OnPointExit);
		EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnViewPortSizeChanged);
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		SetHidden(IsHidden);
	}

	private void OnFinishDrag(bool inRange)
	{
		if (inRange)
		{
			SetState(State.Put);
			EventSystem.Instance.Emit(EEventName.OnProjectionPhotoFinishDrag);
		}
		else
		{
			SetState(State.Normal);
		}
	}

	private void OnPointEnter()
	{
		if (IsDragging)
		{
			SetState(State.DragIn);
			InRange = true;
			Log.Instance.Info((ELogModule)107, (ELogAuthor)32, "[ProjectionPhotoShowItem] OnPointEnter", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void OnPointExit()
	{
		if (IsDragging)
		{
			SetState(State.Normal);
			InRange = false;
			Log.Instance.Info((ELogModule)107, (ELogAuthor)32, "[ProjectionPhotoShowItem] OnPointExit", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void SetHidden(bool isHidden)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		IsHidden = isHidden;
		UActorComponent componentByClass = ((UActorComponent)ButtonRoot).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		((UUIItem)((componentByClass is UUIItem) ? componentByClass : null)).SetUIActive(!IsHidden);
	}

	private void OnProjectionPhotoItemStartDrag()
	{
		IsDragging = true;
	}

	private void OnProjectionPhotoItemEndDrag()
	{
		OnFinishDrag(InRange);
		InRange = false;
		IsDragging = false;
	}

	private void SetState(State state)
	{
		switch (state)
		{
		case State.Normal:
			((UUIItem)NormalSprite).SetUIActive(true);
			((UUIItem)DragInSprite).SetUIActive(false);
			((UUIItem)PutSprite).SetUIActive(false);
			break;
		case State.DragIn:
			((UUIItem)NormalSprite).SetUIActive(false);
			((UUIItem)DragInSprite).SetUIActive(true);
			((UUIItem)PutSprite).SetUIActive(false);
			break;
		case State.Put:
			((UUIItem)NormalSprite).SetUIActive(false);
			((UUIItem)DragInSprite).SetUIActive(false);
			((UUIItem)PutSprite).SetUIActive(true);
			break;
		}
	}

	private void OnViewPortSizeChanged()
	{
		UpdateRootScaleToMatch3D();
	}

	private void UpdateRootScaleToMatch3D()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem == null)
		{
			return;
		}
		UWorld world = GlobalData.World;
		if (world != null)
		{
			Vector2D viewportSize = LGuiExtension.GetViewportSize();
			if (!(viewportSize.X <= 0.0) && !(viewportSize.Y <= 0.0))
			{
				float num = 1.7777778f;
				double num2 = viewportSize.X / viewportSize.Y;
				double num3 = (double)num / Math.Min(num2, num);
				RootItem.SetUIItemScale(new FVector((float)num3, (float)num3, 1f));
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("viewport", $"{viewportSize.X}x{viewportSize.Y}");
				buffer[1] = ("currentAspect", num2);
				buffer[2] = ("baselineAspect", num);
				buffer[3] = ("correction", num3);
				instance.Info((ELogModule)107, (ELogAuthor)32, "[ProjectionPhotoShowItem] UpdateRootScaleToMatch3D", (ReadOnlySpan<(string, object)>)buffer);
				string value = num2.ToString("F3");
				string value2 = num3.ToString("F3");
				string value3 = $"{viewportSize.X}x{viewportSize.Y}";
				string text = $"[Viewport] {value3}  aspect={value}  correction={value2}";
				UKismetSystemLibrary.PrintString((UObject)(object)world, text, true, false, (Nullable)new FLinearColor(1f, 1f, 0f, 1f), 5f);
			}
		}
	}
}

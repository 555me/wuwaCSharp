using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ProjectionPhotoDragItem : ProjectionPhotoItem
{
	private const string START_DRAG_EVENT = "play_interact_Camera_ui_photo_pickup";

	private const string STOP_DRAG_EVENT = "play_interact_Camera_ui_photo_putdown";

	private ProjectionPhotoItem? _ownerItem;

	public ProjectionPhotoDragItem(string? photoPath)
		: base(photoPath)
	{
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetRaycastTarget(false);
		}
	}

	public void StartDrag(ProjectionPhotoItem projectionPhotoItem, UTexture texture)
	{
		if (_ownerItem != projectionPhotoItem && _ownerItem != null)
		{
			Log.Instance.Error((ELogModule)101, (ELogAuthor)32, "[ProjectionPhotoDragItem.StartDrag]开始拖拽失败，当前已经在拖拽中", default(ReadOnlySpan<(string, object)>));
			return;
		}
		_ownerItem = projectionPhotoItem;
		((UUITextureBase)PhotoTexture).SetTexture(texture);
		UpdateDrag();
		SetHidden(isHidden: false);
		AudioSystem.Instance.PostEvent("play_interact_Camera_ui_photo_pickup");
		EventSystem.Instance.Emit(EEventName.OnProjectionPhotoItemStartDrag);
	}

	public void UpdateDrag()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (_ownerItem != null)
		{
			Nullable pointerEventDataPosition = LguiEventSystemManager.Instance.GetPointerEventDataPosition(0);
			if (pointerEventDataPosition.HasValue)
			{
				FVector2D val = new FVector2D(pointerEventDataPosition.Value.X, pointerEventDataPosition.Value.Y);
				FVector2D val2 = UiLayer.Instance.UiRootItem.GetCanvasScaler().ConvertPositionFromViewportToLGUICanvas(ref val);
				UUIItem? rootItem = RootItem;
				FVector val3 = new FVector(val2.X, val2.Y, 0f);
				rootItem.SetLGUISpaceAbsolutePosition(ref val3);
			}
		}
	}

	public void StopDrag()
	{
		_ownerItem = null;
		SetHidden(isHidden: true);
		AudioSystem.Instance.PostEvent("play_interact_Camera_ui_photo_putdown");
		EventSystem.Instance.Emit(EEventName.OnProjectionPhotoItemEndDrag);
	}
}

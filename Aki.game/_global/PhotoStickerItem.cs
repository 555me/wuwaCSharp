using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhotoStickerItem : UiPanelBase
{
	private enum EComponents
	{
		DraggableRoot,
		TextureIcon,
		ItemEditState,
		ButtonClose,
		ButtonSizeCtrl,
		LangTextureIcon,
		ItemHotKey
	}

	private readonly UiTransformDragController DragController = new UiTransformDragController();

	public Action<PhotoStickerItem> OnSelectMe = (PhotoStickerItem _) =>
	{
	};

	public Action<PhotoStickerItem> OnDeleteMe = (PhotoStickerItem _) =>
	{
	};

	private AUIBaseActor? BoundActor;

	private int LangTextureHandleId = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIDraggableComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUILangTexture)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnCloseClick)) };
	}

	protected override void OnStart()
	{
		UUIDraggableComponent draggable = GetDraggable(0);
		if (draggable == null || BoundActor == null)
		{
			return;
		}
		DragController.Init(draggable, BoundActor);
		DragController.SetScaleItem((UUIItem?)(object)GetTexture(1));
		DragController.EnableDrag();
		DragController.BindTransformButton(GetButton(4), supportRotate: false);
		draggable.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? _) =>
		{
			if (DragController.IsEnabled)
			{
				OnSelectMe(this);
			}
		}));
	}

	public void SetData(PhotoSticker cfg)
	{
		DragController.SetScaleRange(cfg.MinScale, cfg.MaxScale);
		UUITexture texture = GetTexture(1);
		UUILangTexture langTexture = GetLangTexture(5);
		CancelLangTextureLoad();
		if (!cfg.IsMultilingual)
		{
			UUILangTexture val = langTexture;
			if (val != null)
			{
				val.SetLangTextureData((ULGUILangTextureData)null);
			}
			SetTextureByPath(cfg.PicturePath, texture, null, (bool _) =>
			{
				UUITexture val2 = texture;
				if (val2 != null)
				{
					((UUITextureBase)val2).SetSizeFromTexture();
				}
				DragController.RefreshScaleBaseSize();
			});
			return;
		}
		LangTextureHandleId = ResourceSystem.Instance.LoadAsync<ULGUILangTextureData>(cfg.LangPicturePath, (Action<ULGUILangTextureData, string>)((ULGUILangTextureData? langData, string path) =>
		{
			LangTextureHandleId = -1;
			if (((UnrealObject)langTexture).IsValid())
			{
				if (langData == null || !((UnrealObject)langData).IsValid())
				{
					Log.Instance.Error((ELogModule)231, (ELogAuthor)72, "贴纸多语言图片数据加载失败", new ReadOnlySpan<(string, object)>(("路径", (object)path)));
				}
				else
				{
					langTexture.SetLangTextureData(langData);
					UUITexture val2 = texture;
					if (val2 != null)
					{
						((UUITextureBase)val2).SetSizeFromTexture();
					}
					DragController.RefreshScaleBaseSize();
				}
			}
		}), (EResourceLoadPriority)102, "js_undefined");
	}

	private void CancelLangTextureLoad()
	{
		if (LangTextureHandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LangTextureHandleId);
			LangTextureHandleId = -1;
		}
	}

	public void SetSelected(bool selected)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(selected);
		}
	}

	public void ChangeScaleByDelta(float delta)
	{
		DragController.ChangeScaleByDelta(delta);
	}

	public void MoveByDelta(float deltaX, float deltaY)
	{
		DragController.MoveByDelta(deltaX, deltaY);
	}

	public void SetHotKeyVisible(bool visible)
	{
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	public void SetEditable(bool editable)
	{
		DragController.SetEnabled(editable);
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(editable);
		}
		if (!editable)
		{
			SetSelected(selected: false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		CancelLangTextureLoad();
		DragController.Dispose();
		BoundActor = null;
	}

	private void OnCloseClick()
	{
		OnDeleteMe(this);
	}

	public void SetBoundActor(AUIBaseActor boundActor)
	{
		BoundActor = boundActor;
	}
}

using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlOutBackpackItemBase : DangoBrawlItemViewBase
{
	public Action<DangoBrawlOutBackpackItemBase>? OnClickItem;

	protected bool CanSelect = true;

	protected bool AutoSetPosition = true;

	protected bool IsSelected;

	protected Vector2D Position = Vector2D.Create();

	protected Vector2D Offset = Vector2D.Create();

	protected float OutGridSize;

	private readonly Vector IconScaleVector = Vector.Create();

	private int LastIconConfigId;

	private string? LastRaycastPath;

	private DangoBrawlOutBackpackTouchInput? TouchInput;

	public DangoBrawlOutBackpackItemData? MyItemData => ItemData as DangoBrawlOutBackpackItemData;

	protected UUITexture? TexIcon => GetTexture(2);

	protected UUITexture? TexIconMask => GetTexture(3);

	protected override void OnStart()
	{
		base.OnStart();
		BindClickCallbacks();
		SetFrameVisible(visible: false);
	}

	protected override void OnBeforeDestroy()
	{
		UnbindClickCallbacks();
		base.OnBeforeDestroy();
	}

	public void BindExData(DangoBrawlOutBackpackItemData itemData, float gridSize, Vector2D offset)
	{
		ItemData = itemData;
		OutGridSize = gridSize;
		GridSize = (int)gridSize;
		Offset.FromUeVector2D((IVector2D)(object)offset);
	}

	public void BindTouchInput(DangoBrawlOutBackpackTouchInput? touchInput)
	{
		TouchInput = touchInput;
	}

	public override void ResetOnInit()
	{
		IsSelected = false;
		SetFrameVisible(visible: false);
		ApplyIconScale(1f);
		SetItemActive(active: false);
		TouchInput = null;
	}

	public void ApplyIconScale(float scale)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		IconScaleVector.Set((double)scale, (double)scale, (double)scale);
		FVector relativeScale3D = IconScaleVector.ToUeVectorOld();
		List<UUITexture> list = new List<UUITexture>();
		CollectIconTextures(list);
		foreach (UUITexture item in list)
		{
			if (item != null)
			{
				((USceneComponent)item).SetRelativeScale3D(relativeScale3D);
			}
		}
	}

	public override void SetSelected(bool selected)
	{
		if (!CanSelect)
		{
			return;
		}
		bool isSelected = IsSelected;
		IsSelected = selected;
		if (selected != isSelected)
		{
			StopSelectSequence(selected ? "Unselected" : "Drop");
		}
		SetFrameVisible(selected);
		if (selected)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetAsLastHierarchy();
			}
			if (!isSelected)
			{
				SequencePlayer?.PlaySequencePurely("Drop");
			}
		}
		else if (isSelected)
		{
			SequencePlayer?.PlaySequencePurely("Unselected");
		}
	}

	private void StopSelectSequence(string sequenceName)
	{
		SequencePlayer?.StopSequenceByKey(sequenceName, needEvent: false, toLastFrame: true);
	}

	public void SetCanSelect(bool canSelect)
	{
		CanSelect = canSelect;
	}

	public void SetAutoSetPosition(bool canSetPosition)
	{
		AutoSetPosition = canSetPosition;
	}

	public void SetItemActive(bool active)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(active);
		}
	}

	private void SetFrameVisible(bool visible)
	{
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	public virtual void RefreshView()
	{
		DangoBrawlOutBackpackItemData myItemData = MyItemData;
		if (myItemData != null)
		{
			RefreshIcon();
			RefreshBoundSize(myItemData.Rotate);
			ApplyRotationToPnlRotate(myItemData.Rotate);
			RefreshPosition();
			RefreshShadow(myItemData.Rotate);
		}
	}

	protected override void RefreshIcon()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlOutBackpackItemData myItemData = MyItemData;
		if (myItemData == null)
		{
			return;
		}
		Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(myItemData.MyConfigId);
		if (!dangoBrawlItemById.HasValue)
		{
			return;
		}
		int loadId = myItemData.MyConfigId;
		DangoBrawlItem value = dangoBrawlItemById.Value;
		string iconRaycast = value.IconRaycast;
		if ((loadId == LastIconConfigId && iconRaycast == LastRaycastPath) || string.IsNullOrEmpty(iconRaycast))
		{
			return;
		}
		List<UUITexture> textures = new List<UUITexture>();
		CollectIconTextures(textures);
		if (textures.Count == 0)
		{
			return;
		}
		SetIconTexturesActive(active: false);
		LastIconConfigId = loadId;
		LastRaycastPath = iconRaycast;
		ResourceSystem.Instance.LoadAsync<ULGUIVertsData>(iconRaycast, (Action<ULGUIVertsData, string>)((ULGUIVertsData? vertsData, string _) =>
		{
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			if (vertsData != null && ((UnrealObject)vertsData).IsValid() && MyItemData != null && loadId == MyItemData.MyConfigId)
			{
				string path = ((vertsData.SourceAsset == null) ? "" : ((UnrealUObject)vertsData.SourceAsset).GetPathName());
				foreach (UUITexture item in textures)
				{
					if (item != null && ((UnrealObject)item).IsValid())
					{
						UUITexture target = item;
						SetTextureByPath(path, target, null, (bool suc) =>
						{
							if (suc && MyItemData != null && loadId == MyItemData.MyConfigId)
							{
								UUITexture val = target;
								if (val != null)
								{
									((UUITextureBase)val).SetSizeFromTexture();
								}
								UUITexture val2 = target;
								if (val2 != null)
								{
									((UUIItem)val2).SetUIActive(true);
								}
							}
						});
					}
				}
				UUIDraggableComponent? draggableComponent = DraggableComponent;
				object obj;
				if (draggableComponent == null)
				{
					obj = null;
				}
				else
				{
					AActor owner = ((UActorComponent)draggableComponent).GetOwner();
					obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIRaycastRangeComponent.StaticClass())) : null);
				}
				object obj2 = ((obj is UUIRaycastRangeComponent) ? obj : null);
				if (obj2 != null)
				{
					((UUIRaycastRangeComponent)obj2).SetVertsData(vertsData);
				}
			}
		}), 100, "js_undefined");
	}

	private void SetIconTexturesActive(bool active)
	{
		List<UUITexture> list = new List<UUITexture>();
		CollectIconTextures(list);
		foreach (UUITexture item in list)
		{
			if (item != null)
			{
				((UUIItem)item).SetUIActive(active);
			}
		}
	}

	protected override void RefreshPosition()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlOutBackpackItemData myItemData = MyItemData;
		if (myItemData != null && AutoSetPosition && RootItem != null && ((UnrealObject)RootItem).IsValid())
		{
			PanelPos leftTopPos = myItemData.LeftTopPos;
			Position.Set((double)((float)leftTopPos.ColIndex * OutGridSize) + Offset.X, (double)((float)(-leftTopPos.RowIndex) * OutGridSize) + Offset.Y);
			RootItem.SetAnchorOffset(Position.ToUeVector2D(false));
		}
	}

	protected override bool EnableFloatAnim()
	{
		return true;
	}

	private void BindClickCallbacks()
	{
		UUIDraggableComponent draggableComponent = DraggableComponent;
		if (draggableComponent != null)
		{
			draggableComponent.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDown);
			draggableComponent.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
			draggableComponent.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
		}
	}

	private void UnbindClickCallbacks()
	{
		UUIDraggableComponent draggableComponent = DraggableComponent;
		if (draggableComponent != null)
		{
			((FScriptDelegate)draggableComponent.OnPointerDownCallBack).Unbind();
			((FScriptDelegate)draggableComponent.OnPointerUpCallBack).Unbind();
			((FScriptDelegate)draggableComponent.OnPointerCancelCallBack).Unbind();
		}
	}

	private void OnPointerDown(ULGUIPointerEventData? data)
	{
		if (Info.Instance.IsInTouch())
		{
			TouchInput?.OnPointerDown(this, data);
		}
	}

	private void OnPointerUp(ULGUIPointerEventData? data)
	{
		if (MyItemData != null && CanSelect && IsValidPointerUp(data))
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetAsLastHierarchy();
			}
			SetFrameVisible(visible: true);
			OnClickItem?.Invoke(this);
		}
	}

	private bool IsValidPointerUp(ULGUIPointerEventData? data)
	{
		if (Info.Instance.IsInKeyBoard())
		{
			return IsValidMousePointerUp(data);
		}
		if (Info.Instance.IsInTouch())
		{
			return IsValidTouchPointerUp(data);
		}
		return true;
	}

	private bool IsValidMousePointerUp(ULGUIPointerEventData? data)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if (data == null)
		{
			return true;
		}
		return (int)data.mouseButtonType != 2;
	}

	private bool IsValidTouchPointerUp(ULGUIPointerEventData? data)
	{
		return TouchInput?.TryAcceptPointerUp(this, data) ?? true;
	}
}

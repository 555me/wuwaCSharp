using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views;
using UnrealEngine;

namespace CSharpScript.Game.Module.GameMainView.DangoBrawl.Item;

public class DangoBrawlBattleBackpack : DangoBrawlItemViewBase
{
	protected enum EComponents
	{
		SprIconMask03 = 10,
		SprIconMask02
	}

	public Action<DangoBrawlBattleBackpack>? OnClickItem;

	public DangoBrawlBackpackItemData? MyItemData => ItemData as DangoBrawlBackpackItemData;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((10, typeof(UUITexture)));
		ComponentRegisterInfos.Add((11, typeof(UUITexture)));
	}

	public void RefreshOnShow(DangoBrawlNormalBagItemInfo info)
	{
		DangoBrawlBackPackItemServerData serverData = new DangoBrawlBackPackItemServerData(info);
		RefreshOnShow(new DangoBrawlBackpackItemData(serverData));
	}

	public void RefreshOnShow(DangoBrawlBackpackItemData itemData)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
		SequencePlayer?.StopPrevSequence(needEvent: false, toLastFrame: true);
		ActivityDangoBrawlData activityDangoBrawlData = ActivityDangoBrawlController.Instance?.MyActivityData;
		if (activityDangoBrawlData != null)
		{
			BindData(activityDangoBrawlData, itemData, 136);
			RefreshView();
		}
	}

	public void BindData(ActivityDangoBrawlData actData, DangoBrawlBackpackItemData itemData, int gridSize = 0)
	{
		base.BindData(actData, itemData, gridSize);
	}

	public virtual void RefreshView()
	{
		EDangoBrawlRotate eDangoBrawlRotate = MyItemData?.MyRotation ?? EDangoBrawlRotate.Direction0;
		RefreshIcon();
		RefreshBoundSize(eDangoBrawlRotate);
		RefreshRotation(eDangoBrawlRotate);
		RefreshShadow(eDangoBrawlRotate);
		RefreshPosition();
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		BindClickCallbacks();
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		UnbindClickCallbacks();
	}

	public void OnItemEffectShow(DangoBrawlItemUIEffectData data)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer?.StopPrevSequence(needEvent: false, toLastFrame: true);
		Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(ItemData.MyConfigId);
		object obj;
		if (!dangoBrawlItemById.HasValue)
		{
			obj = null;
		}
		else
		{
			DangoBrawlItem valueOrDefault = dangoBrawlItemById.GetValueOrDefault();
			obj = valueOrDefault.UIAnimSeqName;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			SequencePlayer?.PlayOrReplaySequenceByName(text);
		}
	}

	private void BindClickCallbacks()
	{
		UUIDraggableComponent draggable = GetDraggable(1);
		if (draggable != null)
		{
			draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
			draggable.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
		}
	}

	private void UnbindClickCallbacks()
	{
		UUIDraggableComponent draggable = GetDraggable(1);
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerUpCallBack).Unbind();
			((FScriptDelegate)draggable.OnPointerCancelCallBack).Unbind();
		}
	}

	private void OnPointerUp(ULGUIPointerEventData? data)
	{
		if (ItemData != null)
		{
			OnClickItem?.Invoke(this);
		}
	}

	protected virtual void RefreshRotation(EDangoBrawlRotate val)
	{
		ApplyRotationToPnlRotate(val);
	}

	protected override float GetIconScale(DangoBrawlItem itemConfig)
	{
		return itemConfig.IconBattleScale;
	}

	protected override void CollectIconTextures(List<UUITexture> textures)
	{
		base.CollectIconTextures(textures);
		UUITexture texture = GetTexture(10);
		if (texture != null)
		{
			textures.Add(texture);
		}
		UUITexture texture2 = GetTexture(11);
		if (texture2 != null)
		{
			textures.Add(texture2);
		}
	}

	public UUIItem GetCenterItem()
	{
		return RootItem;
	}
}

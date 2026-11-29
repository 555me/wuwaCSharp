using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views;

public abstract class DangoBrawlItemViewBase : UiPanelBase
{
	protected enum EBaseComponents
	{
		Dragable = 1,
		Icon,
		IconMask,
		PnlOffset,
		PnlRotate,
		PnlFrame,
		Toggle,
		ItemSellFx
	}

	protected ActivityDangoBrawlData ActData;

	protected DangoBrawlItemBase ItemData;

	protected int GridSize;

	protected FVector Location = new FVector(0f, 0f, 0f);

	protected UiSequencePlayer? SequencePlayer;

	protected UUIExtendToggle? Toggle => GetExtendToggle(7);

	protected UUIDraggableComponent? DraggableComponent => GetDraggable(1);

	public int Uid => ItemData?.MyUid ?? (-1);

	public int ConfigId => ItemData?.MyConfigId ?? (-1);

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		BindBaseEvents();
		InitSequencePlayer();
	}

	protected override void OnBeforeDestroy()
	{
		UnBindEvents();
		ClearSequencePlayer();
	}

	private void InitSequencePlayer()
	{
		ClearSequencePlayer();
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			SequencePlayer = new UiSequencePlayer(rootItem);
			SequencePlayer.BindOnStartSequenceEvent(OnStartSequenceEvent);
			SequencePlayer.BindOnEndSequenceEvent(OnEndSequenceEvent);
		}
	}

	private void ClearSequencePlayer()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	private void BindBaseEvents()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(7);
		if (extendToggle != null)
		{
			extendToggle.OnPointEnterCallBack.Bind((Action<EToggleState>)OnPointerEnter);
			extendToggle.OnPointExitCallBack.Bind((Action<EToggleState>)OnPointerExit);
		}
	}

	private void UnBindEvents()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(7);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.OnPointEnterCallBack).Unbind();
			((FScriptDelegate)extendToggle.OnPointExitCallBack).Unbind();
		}
	}

	protected virtual float GetIconScale(DangoBrawlItem itemConfig)
	{
		return itemConfig.IconBackpackScale;
	}

	protected virtual bool EnableFloatAnim()
	{
		return true;
	}

	public virtual void BindData(ActivityDangoBrawlData actData, DangoBrawlItemBase itemData, int gridSize = 0)
	{
		ActData = actData;
		ItemData = itemData;
		GridSize = gridSize;
	}

	public virtual void SetSelected(bool selected)
	{
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(selected);
		}
		if (selected)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetAsLastHierarchy();
			}
		}
	}

	public virtual void ResetOnInit()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
	}

	protected void RefreshBoundSize(EDangoBrawlRotate rotate)
	{
		if (RootItem != null && ((UnrealObject)RootItem).IsValid() && GridSize > 0 && ItemData != null)
		{
			var (num, num2) = DangoBrawlUtil.GetBoundSize(DangoBrawlUtil.RotatePanelPosList(ItemData.MyConfigId, rotate));
			RootItem.SetWidth((float)(num2 * GridSize));
			RootItem.SetHeight((float)(num * GridSize));
		}
	}

	protected void RefreshShadow(EDangoBrawlRotate rotate)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(2);
		object obj;
		if (texture == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)texture).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectShadow.StaticClass())) : null);
		}
		UUIEffectShadow val = (UUIEffectShadow)((obj is UUIEffectShadow) ? obj : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			val.shadowOffset = DangoBrawlUtil.GetShadowOffset(rotate);
		}
	}

	protected void ApplyRotationToPnlRotate(EDangoBrawlRotate val)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(5);
		if (item != null && ((UnrealObject)item).IsValid() && ItemData != null)
		{
			var (num, num2) = DangoBrawlUtil.GetBoundSize(DangoBrawlUtil.RotatePanelPosList(ItemData.MyConfigId, EDangoBrawlRotate.Direction0));
			if (num > 0 && num2 > 0)
			{
				int num3 = ((DangoBrawlConst.DangoBrawlRotateAngle.Length > (int)val) ? DangoBrawlConst.DangoBrawlRotateAngle[(int)val] : 0);
				FRotator val2 = new FRotator(0f, (float)num3, 0f);
				item.SetUIRelativeRotation(ref val2);
			}
		}
	}

	protected virtual void RefreshPosition()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem != null && ((UnrealObject)RootItem).IsValid() && ItemData is DangoBrawlBackpackItemData { MyLeftTopPos: var myLeftTopPos })
		{
			Location.X = myLeftTopPos.ColIndex * GridSize;
			Location.Y = -myLeftTopPos.RowIndex * GridSize;
			Location.Z = 0f;
			RootItem.SetUIRelativeLocation(Location);
		}
	}

	protected virtual void RefreshIcon()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(ItemData.MyConfigId);
		if (!dangoBrawlItemById.HasValue)
		{
			return;
		}
		List<UUITexture> textures = new List<UUITexture>();
		CollectIconTextures(textures);
		if (textures.Count == 0)
		{
			return;
		}
		int loadId = ItemData.MyConfigId;
		float iconScale = GetIconScale(dangoBrawlItemById.Value);
		DangoBrawlItem value = dangoBrawlItemById.Value;
		string iconRaycast = value.IconRaycast;
		foreach (UUITexture item in textures)
		{
			if (item != null)
			{
				((USceneComponent)item).SetRelativeScale3D(new FVector(iconScale, iconScale, iconScale));
			}
		}
		if (string.IsNullOrEmpty(iconRaycast))
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<ULGUIVertsData>(iconRaycast, (Action<ULGUIVertsData, string>)((ULGUIVertsData? vertsData, string _) =>
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			if (vertsData != null && ((UnrealObject)vertsData).IsValid() && loadId == ItemData.MyConfigId)
			{
				string path = ((vertsData.SourceAsset == null) ? "" : ((UnrealUObject)vertsData.SourceAsset).GetPathName());
				foreach (UUITexture item2 in textures)
				{
					if (item2 != null && ((UnrealObject)item2).IsValid())
					{
						UUITexture target = item2;
						SetTextureByPath(path, target, null, (bool suc) =>
						{
							if (suc && loadId == ItemData.MyConfigId)
							{
								UUITexture val = target;
								if (val != null)
								{
									((UUITextureBase)val).SetSizeFromTexture();
								}
							}
						});
					}
				}
				UUIDraggableComponent? draggable = GetDraggable(1);
				object obj;
				if (draggable == null)
				{
					obj = null;
				}
				else
				{
					AActor owner = ((UActorComponent)draggable).GetOwner();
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

	protected virtual void RefreshQualityFx(UUIItem? fxType1, UUIItem? fxType2, UUINiagara? qualityFx)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemConfigById = DangoBrawlConfig.Instance.GetItemConfigById(ItemData.MyConfigId);
		int num;
		DangoBrawlItem valueOrDefault;
		if (!itemConfigById.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = itemConfigById.GetValueOrDefault();
			num = valueOrDefault.Quality;
		}
		int num2 = num;
		int num3;
		if (!itemConfigById.HasValue)
		{
			num3 = 0;
		}
		else
		{
			valueOrDefault = itemConfigById.GetValueOrDefault();
			num3 = valueOrDefault.UINiagaraType;
		}
		bool flag = num3 == 1;
		bool flag2 = num3 == 2;
		bool uIActive = !flag && !flag2 && num2 >= 5;
		if (fxType1 != null)
		{
			fxType1.SetUIActive(flag);
		}
		if (fxType2 != null)
		{
			fxType2.SetUIActive(flag2);
		}
		if (qualityFx != null)
		{
			((UUIItem)qualityFx).SetUIActive(uIActive);
		}
		if (qualityFx != null)
		{
			((USceneComponent)qualityFx).SetRelativeScale3D(DangoBrawlUtil.GetFxScale(ItemData.MyConfigId));
		}
		if (qualityFx != null)
		{
			bool flag3 = num2 >= 6;
			Nullable val = ((UUIItem)qualityFx).changeColor;
			((UUIItem)qualityFx).SetChangeColor(flag3, ref val);
		}
	}

	protected virtual void CollectIconTextures(List<UUITexture> textures)
	{
		UUITexture texture = GetTexture(2);
		if (texture != null)
		{
			textures.Add(texture);
		}
		UUITexture texture2 = GetTexture(3);
		if (texture2 != null)
		{
			textures.Add(texture2);
		}
	}

	protected virtual void OnStartSequenceEvent(string sequenceName)
	{
	}

	protected virtual void OnEndSequenceEvent(string sequenceName)
	{
	}

	protected virtual void OnPointerEnter(EToggleState _)
	{
		if (EnableFloatAnim())
		{
			SequencePlayer?.PlaySequencePurely("FloatIn");
		}
	}

	protected virtual void OnPointerExit(EToggleState _)
	{
		if (EnableFloatAnim())
		{
			SequencePlayer?.PlaySequencePurely("FloatOut");
		}
	}

	protected DangoBrawlItemViewBase()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
	}
}

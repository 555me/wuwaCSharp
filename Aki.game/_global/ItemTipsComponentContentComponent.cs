using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ItemTipsComponentContentComponent : UiPanelBase
{
	public EItemTipsType? ItemType;

	private Action? ButtonQuestFunction;

	private readonly Dictionary<EItemTipsType, TipsBaseSubComponent>? TipsSubComponentMap = new Dictionary<EItemTipsType, TipsBaseSubComponent>();

	private ESkipName PreviewType = ESkipName.NoSkip;

	private int ItemConfigId;

	private Action? ButtonPreviewFunction;

	private readonly Dictionary<EItemTipsType, Type> TypeComponentRelationMap = new Dictionary<EItemTipsType, Type>
	{
		{
			EItemTipsType.Normal,
			typeof(TipsMaterialComponent)
		},
		{
			EItemTipsType.Weapon,
			typeof(TipsWeaponComponent)
		},
		{
			EItemTipsType.Vision,
			typeof(TipsVisionComponent)
		},
		{
			EItemTipsType.Character,
			typeof(ItemTipsCharacterComponent)
		},
		{
			EItemTipsType.AbyssDango,
			typeof(ItemTipsAbyssDangoComponent)
		},
		{
			EItemTipsType.RoleSkin,
			typeof(TipsMaterialComponent)
		}
	};

	public TipsBaseSubComponent? GetComponentByType(EItemTipsType type)
	{
		if (!TipsSubComponentMap.ContainsKey(type))
		{
			if (!TypeComponentRelationMap.TryGetValue(type, out Type value))
			{
				Log.Instance.Error((ELogModule)54, (ELogAuthor)38, "[ItemTips] 常规Tips组件未注册,请检查类型", new ReadOnlySpan<(string, object)>(("Type", (object)type)));
				return null;
			}
			UUIItem item = GetItem(4);
			TipsBaseSubComponent value2 = (TipsBaseSubComponent)Activator.CreateInstance(value, item);
			TipsSubComponentMap.Add(type, value2);
		}
		if (TipsSubComponentMap.TryGetValue(type, out TipsBaseSubComponent value3))
		{
			return value3;
		}
		return null;
	}

	public void RefreshTipsComponentByType(ItemTipsData data)
	{
		GetComponentByType(data.ItemType).Refresh(data);
		GetComponentByType(data.ItemType).SetVisible(isShow: true);
	}

	public void SetTipsComponentVisibleByType(EItemTipsType type, bool isShow)
	{
		if (TipsSubComponentMap.TryGetValue(type, out TipsBaseSubComponent value))
		{
			value.SetVisible(isShow);
		}
	}

	public void SetTipsComponentLockButton(bool isShow)
	{
		if (ItemType.HasValue)
		{
			GetComponentByType(ItemType.Value).SetLockButtonShow(isShow);
		}
	}

	public void SetTipsNumShow(bool isShow)
	{
		if (ItemType.HasValue)
		{
			GetComponentByType(ItemType.Value).SetPanelNumVisible(isShow);
		}
	}

	public ESkipName GetTipsPreviewType()
	{
		return PreviewType;
	}

	public int GetTipsItemConfigId()
	{
		return ItemConfigId;
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OpenPreview));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetTexture(1)).SetUIActive(false);
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		foreach (KeyValuePair<EItemTipsType, TipsBaseSubComponent> item in TipsSubComponentMap)
		{
			item.Value.Destroy();
		}
		TipsSubComponentMap.Clear();
		ButtonPreviewFunction = null;
		if (ButtonQuestFunction != null)
		{
			ButtonQuestFunction = null;
		}
	}

	public void Refresh(ItemTipsData data)
	{
		if (ItemType.HasValue)
		{
			SetTipsComponentVisibleByType(ItemType.Value, isShow: false);
		}
		ItemType = data.ItemType;
		ItemConfigId = data.ConfigId;
		PreviewType = data.PreviewType;
		ButtonPreviewFunction = data.PreviewFunction;
		RefreshBase(data);
		RefreshTipsComponentByType(data);
		SetActive(visibility: true);
	}

	private void RefreshBase(ItemTipsData data)
	{
		RefreshBaseName(data);
		RefreshBaseQuality(data);
		RefreshBaseIcon(data);
		RefreshPreviewButton(data);
		SetDebugText(data.ConfigId);
	}

	private void RefreshBaseName(ItemTipsData data)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		if (data.IsQualityByType)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		Nullable qualityConfig = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetQualityConfig(data.QualityId);
		if (qualityConfig.HasValue)
		{
			QualityInfo value = qualityConfig.Value;
			FColor color = FColor.FromHex(value.DropColor);
			((UUIItem)GetText(0)).SetColor(color);
			LguiUtil.Instance.SetLocalTextNew(text, data.Title);
		}
	}

	private void RefreshBaseQuality(ItemTipsData data)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(7);
		if (data.IsQualityByType)
		{
			item.SetUIActive(false);
			return;
		}
		QualityInfo value = InventoryConfig.Instance.GetItemQualityConfig(data.QualityId).Value;
		FColor color = FColor.FromHex(value.ItemTipsEffectColor);
		item.SetColor(color);
		item.SetUIActive(true);
	}

	private void RefreshBaseIcon(ItemTipsData data)
	{
		((UUIItem)GetTexture(2)).SetUIActive(false);
		((UUIItem)GetTexture(6)).SetUIActive(false);
		UUITexture texture = GetTexture(2);
		if (data.IsShowIconBig())
		{
			texture = GetTexture(6);
		}
		if (data.IsIconByType)
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		((UUIItem)texture).SetUIActive(true);
		SetItemIcon(texture, data.ConfigId);
	}

	private void RefreshPreviewButton(ItemTipsData data)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(data.PreviewType != ESkipName.NoSkip && data.ShowPreview);
	}

	private void SetDebugText(int debugId)
	{
		UUIText text = GetText(5);
		if (!GlobalData.IsPlayInEditor)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		LguiUtil.Instance.SetLocalText(text, "CommonTipsDebugItemId", new _003C_003Ez__ReadOnlySingleElementList<object>(debugId));
		((UUIItem)text).SetUIActive(true);
	}

	public void OpenPreview()
	{
		ButtonPreviewFunction?.Invoke();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "DangoPlugin" && TipsSubComponentMap.TryGetValue(EItemTipsType.AbyssDango, out TipsBaseSubComponent value))
		{
			return value.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return null;
	}
}

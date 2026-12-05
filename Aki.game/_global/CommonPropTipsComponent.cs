using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonPropTipsComponent : UiPanelBase
{
	private enum ECommonPropTipsComponentDefine
	{
		NameText,
		IconTexture,
		TypeText,
		ContentText,
		GetWayButton,
		GetWayLayout,
		BottomItem,
		DoubleButtonItem,
		OneButtonItem,
		CanGetWayItem,
		CantGetWayItem,
		TitleSprite,
		BgDescribeText,
		ChipSprite,
		OwnText,
		GetWayBg
	}

	private UUIText? DebugText;

	protected GenericLayoutAdd<UiPanelBase>? GetWayLayout;

	protected int ConfigId;

	protected List<ButtonItem> DoubleButtonItemList = new List<ButtonItem>();

	protected ButtonItem? OneButtonItem;

	protected bool IsOpenGetWay;

	private LevelSequencePlayer? LevelSequencePlayer;

	private int DebugTextLoadId = LguiResourceManager.Instance.InvalidId;

	public CommonPropTipsComponent(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUILayoutBase)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUISprite)),
			(12, typeof(UUIText)),
			(13, typeof(UUISprite)),
			(14, typeof(UUIText)),
			(15, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(GetWayButtonClick)) };
	}

	private void GetWayButtonClick()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		IsOpenGetWay = !IsOpenGetWay;
		((ULGUIBehaviour)GetLayoutBase(5)).GetRootComponent().SetUIActive(IsOpenGetWay);
		GetExtendToggle(4).SetToggleState((EToggleState)(IsOpenGetWay ? 1 : 0), false, false, false);
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		GetWayLayout = new GenericLayoutAdd<UiPanelBase>(GetLayoutBase(5), InitItem);
		GetItem(15).SetUIActive(true);
		SetGetWayState(bActive: false);
		SetBottomState(bActive: false, isOneButton: false);
		OneButtonItem = new ButtonItem(GetItem(8));
		TArray<UUIItem> attachUIChildren = GetItem(7).GetAttachUIChildren();
		int i = 0;
		for (int num = attachUIChildren.Num(); i < num; i++)
		{
			ButtonItem item = new ButtonItem(attachUIChildren.Get(i));
			DoubleButtonItemList.Add(item);
		}
		SetOwnTextState(bActive: false);
	}

	private ILayoutItem<UiPanelBase> InitItem(object data, UUIItem uiItem, int index, int originalItemIndex)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		int getWayId = (int)data;
		ButtonItem buttonItem = new ButtonItem(uiItem);
		Nullable configById = GetWayConfig.Instance.GetConfigById(getWayId);
		if (!configById.HasValue)
		{
			return new LayoutItem<UiPanelBase>
			{
				Key = index,
				Value = buttonItem
			};
		}
		buttonItem.SetData(getWayId);
		AccessPath value = configById.Value;
		buttonItem.SetEnableClick(value.Type == 2);
		buttonItem.SetFunction((int dataId) =>
		{
			SkipTaskManager.RunByConfigId(getWayId, ConfigId);
		});
		buttonItem.SetButtonAllowEventBubbleUp(value: true);
		value = configById.Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Description, (string)null);
		buttonItem.SetText(localTextNew);
		return new LayoutItem<UiPanelBase>
		{
			Key = index,
			Value = buttonItem
		};
	}

	private void SetGetWayState(bool bActive)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetExtendToggle(4)).RootUIComp.Get().SetUIActive(bActive);
		((ULGUIBehaviour)GetLayoutBase(5)).GetRootComponent().SetUIActive(false);
		IsOpenGetWay = false;
		GetExtendToggle(4).SetToggleState((EToggleState)(IsOpenGetWay ? 1 : 0), false, false, false);
	}

	private void UpdateGetWay(int[] getWayList)
	{
		object[] array = new object[getWayList.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = getWayList[i];
		}
		GetWayLayout.AddItemToLayout(array, 1);
	}

	protected void LoadDebugText()
	{
		if (!GlobalData.IsPlayInEditor)
		{
			return;
		}
		if (DebugText == null)
		{
			LguiResourceManager.Instance.CancelLoadPrefab(DebugTextLoadId);
			DebugTextLoadId = LguiResourceManager.Instance.LoadPrefabByResourceId("UiItem_DebugText_Prefab", RootItem, (AActor? actor, string _, ELguiLoadResultType _1) =>
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				DebugTextLoadId = LguiResourceManager.Instance.InvalidId;
				UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass()));
				DebugText = (UUIText?)(object)((componentByClass is UUIText) ? componentByClass : null);
				LguiUtil.Instance.SetLocalText(DebugText, "CommonTipsDebugItemId", new _003C_003Ez__ReadOnlySingleElementList<object>(ConfigId));
			});
		}
		else
		{
			LguiUtil.Instance.SetLocalText(DebugText, "CommonTipsDebugItemId", new _003C_003Ez__ReadOnlySingleElementList<object>(ConfigId));
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
		GetWayLayout.ClearChildren();
		GetWayLayout = null;
		OneButtonItem.Destroy();
		OneButtonItem = null;
		foreach (ButtonItem doubleButtonItem in DoubleButtonItemList)
		{
			doubleButtonItem.Destroy();
		}
		DoubleButtonItemList.Clear();
		LguiResourceManager.Instance.CancelLoadPrefab(DebugTextLoadId);
		if (DebugText != null)
		{
			ActorSystem.Instance.Put("CommonPropTipsComponent.OnBeforeDestroy", ((UActorComponent)DebugText).GetOwner(), (TClearFunction)null);
			DebugText = null;
		}
	}

	public void UpdateComponent(int configId, bool needGetWay = false)
	{
		ConfigId = configId;
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(configId);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), itemConfigData.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), itemConfigData.TypeDescription);
		UUIText text = GetText(3);
		if (itemConfigData.AttributesDescription != null)
		{
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text, itemConfigData.AttributesDescription);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(12), itemConfigData.BgDescription);
		SetItemIcon(GetTexture(1), ConfigId);
		SetItemQualityIcon(GetSprite(11), ConfigId, null, (EQualityIconType)2);
		LoadDebugText();
		if (needGetWay)
		{
			GetWayLayout.ClearChildren();
			if (itemConfigData.ItemAccess != null && itemConfigData.ItemAccess.Length != 0)
			{
				UpdateGetWay(itemConfigData.ItemAccess);
				SetGetWayState(bActive: true);
				return;
			}
		}
		SetGetWayState(bActive: false);
	}

	public void SetBottomState(bool bActive, bool isOneButton)
	{
		UUIItem item = GetItem(6);
		if (!bActive)
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(true);
		UUIItem item2 = GetItem(8);
		UUIItem? item3 = GetItem(7);
		item2.SetUIActive(isOneButton);
		item3.SetUIActive(!isOneButton);
	}

	public void SetOwnTextState(bool bActive)
	{
		UUIText text = GetText(14);
		if (bActive)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(ConfigId);
			LguiUtil.Instance.SetLocalText(text, "ItemTipsHaveNum", new _003C_003Ez__ReadOnlySingleElementList<object>(itemCountByConfigId));
			((UUIItem)text).SetUIActive(true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	public ButtonItem GetDoubleLeftButton()
	{
		return DoubleButtonItemList[0];
	}

	public ButtonItem GetDoubleRightButton()
	{
		return DoubleButtonItemList[1];
	}

	public ButtonItem? GetOneButton()
	{
		return OneButtonItem;
	}

	public void SetOneButtonEnable(bool bEnable)
	{
		OneButtonItem.SetEnableClick(bEnable);
	}

	public int GetConfigId()
	{
		return ConfigId;
	}

	public void PlayStartSequence()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
	}

	public void StopStartSequence()
	{
		LevelSequencePlayer.StopSequenceByKey("Start");
	}
}

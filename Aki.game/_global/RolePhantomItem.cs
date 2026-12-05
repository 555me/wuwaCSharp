using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RolePhantomItem : UiPanelBase
{
	private enum EPhantomItemDefine
	{
		ItemButton,
		PhantomIconTexture,
		QualitySprite,
		EquipSkillItem,
		LevelItem,
		LevelText
	}

	protected readonly Action<int> ClickFunction;

	protected int Id;

	protected readonly EPhantomItemIndex Index;

	public RolePhantomItem(UUIItem uiItem, Action<int> onFunction, EPhantomItemIndex index)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		ClickFunction = onFunction;
		Index = index;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClick)) };
	}

	public virtual void UpdateItem(int id)
	{
		Id = id;
		RefreshIcon();
		RefreshQuality();
		RefreshLevel();
	}

	public void UpdateTrialItem(int itemId)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(2)).SetUIActive(itemId != 0);
		((UUIItem)GetTexture(1)).SetUIActive(itemId != 0);
		GetItem(4).SetUIActive(itemId != 0);
		if (itemId != 0)
		{
			CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
			Nullable qualityConfig = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetQualityConfig(itemConfigData.QualityId);
			if (qualityConfig.HasValue)
			{
				QualityInfo value = qualityConfig.Value;
				SetSpriteByPath(value.BackgroundSprite, GetSprite(2), setSize: false);
				SetItemIcon(GetTexture(1), itemId);
				SetLevelText();
			}
		}
	}

	private void RefreshIcon()
	{
		((UUIItem)GetTexture(1)).SetUIActive(Id != 0);
		if (Id != 0)
		{
			PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(Id);
			if (phantomItemDataByUniqueId != null)
			{
				SetItemIcon(GetTexture(1), phantomItemDataByUniqueId.GetConfigId());
			}
		}
	}

	private void RefreshQuality()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(2)).SetUIActive(Id != 0);
		if (Id == 0)
		{
			return;
		}
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(Id);
		if (phantomItemDataByUniqueId != null)
		{
			Nullable qualityConfig = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetQualityConfig(phantomItemDataByUniqueId.GetQuality());
			if (qualityConfig.HasValue)
			{
				QualityInfo value = qualityConfig.Value;
				SetSpriteByPath(value.BackgroundSprite, GetSprite(2), setSize: false);
			}
		}
	}

	private void RefreshLevel()
	{
		GetItem(4).SetUIActive(Id != 0);
		if (Id != 0)
		{
			SetLevelText();
		}
	}

	private void SetLevelText()
	{
		RoleInstance curSelectMainRoleInstance = RoleModel.Instance.GetCurSelectMainRoleInstance();
		if (curSelectMainRoleInstance != null)
		{
			PhantomDataBase dataByIndex = curSelectMainRoleInstance.GetPhantomData().GetDataByIndex((int)Index);
			if (dataByIndex == null)
			{
				GetItem(4).SetUIActive(false);
			}
			else
			{
				GetText(5).SetText(dataByIndex.GetPhantomLevel().ToString(), true);
			}
		}
	}

	protected void OnClick()
	{
		if (ClickFunction != null)
		{
			ClickFunction((int)Index);
		}
	}

	protected void OnClickSkillButton()
	{
		RoleInstance curSelectMainRoleInstance = RoleModel.Instance.GetCurSelectMainRoleInstance();
		if (curSelectMainRoleInstance != null)
		{
			PhantomDataBase dataByIndex = curSelectMainRoleInstance.GetPhantomData().GetDataByIndex((int)Index);
			if (dataByIndex != null)
			{
				Dictionary<string, object> param = new Dictionary<string, object>
				{
					{
						"SkillInfoData",
						ESkillInfoType.SkillType
					},
					{ "SkillId", Id },
					{
						"SkillLevel",
						dataByIndex.GetPhantomLevel()
					}
				};
				UiManager.Instance.OpenView(EUiViewName.PhantomBattleSkillInfoView, param);
			}
		}
	}
}

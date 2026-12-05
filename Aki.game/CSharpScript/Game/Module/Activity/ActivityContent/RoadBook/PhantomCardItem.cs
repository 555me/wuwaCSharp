using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class PhantomCardItem : GridProxyAbstract<int>
{
	protected int PhantomId;

	private double LastClickTimestamp;

	protected ActivityRoadBookData ActivityBaseData;

	public PhantomCardItem(ActivityRoadBookData activityBaseData)
	{
		ActivityBaseData = activityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUITexture)),
			(6, typeof(UUITexture)),
			(7, typeof(UUITexture)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIText)),
			(10, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickItem)) };
	}

	public override void Refresh(int phantomId, bool isSelected, int gridIndex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		PhantomId = phantomId;
		RoadBookPhantomGain value = ActivityRoadBookConfig.Instance.GetPhantomConfig(PhantomId).Value;
		ActivityBaseData.PhantomDataMap.TryGetValue(phantomId, out var value2);
		Nullable val = InventoryConfig.Instance.GetPhantomItemConfigListByMonsterId(phantomId)?[0];
		if (val.HasValue)
		{
			PhantomBattleConfig instance = PhantomBattleConfig.Instance;
			PhantomItem value3 = val.Value;
			Nullable phantomSkillBySkillId = instance.GetPhantomSkillBySkillId(value3.SkillId);
			object obj;
			if (!phantomSkillBySkillId.HasValue)
			{
				obj = null;
			}
			else
			{
				PhantomSkill valueOrDefault = phantomSkillBySkillId.GetValueOrDefault();
				obj = valueOrDefault.BattleViewIcon;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			SetTextureByPath((string)obj, GetTexture(8));
			value3 = val.Value;
			RefreshTexture(value3.Rarity);
		}
		GetItem(1).SetUIActive(!value2);
		GetItem(2).SetUIActive(value2);
		LguiUtil.Instance.SetLocalTextNew(GetText(9), value.Name);
		UUIText? text = GetText(9);
		if (text != null)
		{
			((UUIItem)text).SetColor(FColor.FromHex(value2 ? "#2B2D2E" : "#515155"));
		}
		SetTextureShowUntilLoaded(value.TexPhantom, GetTexture(4));
		if (value2)
		{
			TryUnlockItem();
		}
	}

	private void RefreshTexture(int rarity)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		PhantomRarity value = PhantomBattleConfig.Instance.GetPhantomRareConfig(rarity).Value;
		int cost = value.Cost;
		int num = 0;
		switch (cost)
		{
		case 1:
			num = 0;
			break;
		case 3:
			num = 1;
			break;
		case 4:
			num = 2;
			break;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath($"T_TheMeMapChipBg{((num < 2) ? 1 : 2)}");
		SetTextureByPath(resourcePath, GetTexture(3));
		SetTextureByPath(UiResourceConfig.Instance.GetResourcePath($"T_TheMeMapChipTop{num}"), GetTexture(5));
		SetTextureByPath(UiResourceConfig.Instance.GetResourcePath($"T_TheMeMapDisk{num}"), GetTexture(6));
		SetTextureByPath(UiResourceConfig.Instance.GetResourcePath($"T_TheMeMapCalipers{num}"), GetTexture(7));
		ActivityRoadBookDefine.RoadBookPhantomColorText.TryGetValue(num + 1, out string value2);
		((UUIItem)GetSprite(10)).SetColor(FColor.FromHex(value2));
	}

	private void TryUnlockItem()
	{
	}

	private void OnClickItem()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		double systemNow = Time.Instance.SystemNow;
		if (!(systemNow - LastClickTimestamp < 3000.0))
		{
			LastClickTimestamp = systemNow;
			RoadBookPhantomGain value = ActivityRoadBookConfig.Instance.GetPhantomConfig(PhantomId).Value;
			if (GameModeController.Instance.IsInInstance())
			{
				GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
				return;
			}
			AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
			AdventureGuideController.Instance.RequestForDetection((DetectionType)0, Array.Empty<int>(), value.MonsterInfoId);
		}
	}
}

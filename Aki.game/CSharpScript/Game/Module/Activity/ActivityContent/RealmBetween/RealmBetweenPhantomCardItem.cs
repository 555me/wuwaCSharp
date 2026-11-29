using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class RealmBetweenPhantomCardItem : GridProxyAbstract<int>, IStaticVariableResetter
{
	private const int CLICK_COOLDOWN_MS = 3000;

	protected int PhantomId;

	private static double LastClickTimestamp;

	protected ActivityRealmBetweenData ActivityData;

	static RealmBetweenPhantomCardItem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LastClickTimestamp = 0.0;
	}

	public static void ResetStaticDefaultValue()
	{
		LastClickTimestamp = 0.0;
	}

	public RealmBetweenPhantomCardItem(ActivityRealmBetweenData activityData)
	{
		ActivityData = activityData;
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
			(6, typeof(UUIText))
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
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		PhantomId = phantomId;
		RealmBetweenPhantomGain value = ActivityRealmBetweenConfig.Instance.GetPhantomConfig(PhantomId).Value;
		ActivityData.PhantomDataMap.TryGetValue(phantomId, out var value2);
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
			SetTextureByPath((string)obj, GetTexture(5));
			value3 = val.Value;
			RefreshTexture(value3.Rarity);
		}
		GetItem(1).SetUIActive(!value2);
		GetItem(2).SetUIActive(value2);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), value.Name);
		UUIText? text = GetText(6);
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
		if (ActivityRealmBetweenDefine.RealmBetweenMonsterTexture.TryGetValue(rarity, out string value))
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(value);
			if (!string.IsNullOrEmpty(resourcePath))
			{
				SetTextureByPath(resourcePath, GetTexture(3));
			}
		}
	}

	private void TryUnlockItem()
	{
	}

	private void OnClickItem()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		double systemNow = Time.Instance.SystemNow;
		if (systemNow - LastClickTimestamp < 3000.0)
		{
			return;
		}
		LastClickTimestamp = systemNow;
		Nullable phantomConfig = ActivityRealmBetweenConfig.Instance.GetPhantomConfig(PhantomId);
		if (phantomConfig.HasValue)
		{
			if (GameModeController.Instance.IsInInstance())
			{
				GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
				return;
			}
			AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
			AdventureGuideController instance = AdventureGuideController.Instance;
			int[] detectionArr = Array.Empty<int>();
			RealmBetweenPhantomGain value = phantomConfig.Value;
			instance.RequestForDetection((DetectionType)0, detectionArr, value.MonsterInfoId);
		}
	}
}

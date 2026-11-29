using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SurvivorsWeaponDetailItem : GridProxyAbstract<int>
{
	private GenericLayout<EntryItem, IEntryItemData>? EntryLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUITexture)),
			(4, typeof(UUISprite)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIText)),
			(7, typeof(UUISprite)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIVerticalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUIItem)),
			(15, typeof(UUITexture))
		};
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(9);
		Func<EntryItem> gridProxyCreateFunction = CreateGridProxy;
		AActor owner = ((UActorComponent)GetItem(10)).GetOwner();
		EntryLayout = new GenericLayout<EntryItem, IEntryItemData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(11),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.SurvivorsRogue
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	private EntryItem CreateGridProxy()
	{
		return new EntryItem();
	}

	public void SetIsCurrentState(bool state)
	{
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(state);
		}
		UUITexture? texture = GetTexture(15);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(state);
		}
	}

	public void SetIsLocked(bool isLocked)
	{
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(isLocked);
		}
	}

	public override void Refresh(int evolveId, bool isSelected, int gridIndex)
	{
		RefreshByWeaponEvolveId(evolveId);
	}

	public void RefreshByWeaponEvolveId(int weaponEvolveId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsWeaponEvolve = SurvivorsRogueConfig.Instance.GetSurvivorsWeaponEvolve(weaponEvolveId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(6);
		SurvivorsWeaponEvolve value = survivorsWeaponEvolve.Value;
		instance.SetLocalTextNew(text, value.EvolveName);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(11);
		value = survivorsWeaponEvolve.Value;
		instance2.SetLocalTextNew(text2, value.Describe);
		SurvivorsRogueConfig instance3 = SurvivorsRogueConfig.Instance;
		value = survivorsWeaponEvolve.Value;
		Nullable survivorsWeapon = instance3.GetSurvivorsWeapon(value.WeaponId);
		SurvivorsWeapon value2 = survivorsWeapon.Value;
		SetTextureShowUntilLoaded(value2.Icon, GetTexture(8));
		SurvivorsRogueConfig instance4 = SurvivorsRogueConfig.Instance;
		value = survivorsWeaponEvolve.Value;
		Nullable qualityConfig = instance4.GetQualityConfig(value.Quality);
		SurvivorsQuality value3 = qualityConfig.Value;
		SetColorFromHex(value3.WeaponColor ?? "");
		value3 = qualityConfig.Value;
		SetTextureShowUntilLoaded(value3.WeaponEvolvePath, GetTexture(3));
		RefreshEntryList(survivorsWeaponEvolve.Value);
	}

	private void RefreshEntryList(SurvivorsWeaponEvolve config)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		List<IEntryItemData> list = new List<IEntryItemData>();
		List<int> list2 = new List<int>();
		DicIntInt value;
		for (int i = 0; i < config.ConditionArgsLength; i++)
		{
			Nullable val = config.ConditionArgs(i);
			if (val.HasValue)
			{
				value = val.Value;
				list2.Add(value.Key);
			}
		}
		for (int j = 0; j < list2.Count; j++)
		{
			int weaponId = list2[j];
			Nullable val2 = config.ConditionArgs(j);
			if (val2.HasValue)
			{
				value = val2.Value;
				int value2 = value.Value;
				List<string> list3 = new List<string>();
				Nullable survivorsWeapon = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(weaponId);
				SurvivorsWeapon value3 = survivorsWeapon.Value;
				list3.Add(ConfigMultiTextLang.GetLocalTextNew(value3.Name, (string)null) ?? "");
				list3.Add(value2.ToString());
				string text = "";
				if (j < config.UnlockDescLength)
				{
					text = config.UnlockDesc(j) ?? "";
				}
				Nullable qualityConfig = SurvivorsRogueConfig.Instance.GetQualityConfig(config.Quality);
				EntryItemData entryItemData = new EntryItemData
				{
					Text = text,
					Args = list3.ToArray()
				};
				SurvivorsQuality value4 = qualityConfig.Value;
				entryItemData.Color = value4.WeaponColor ?? "";
				list.Add(entryItemData);
			}
		}
		EntryLayout.RefreshByData(list);
	}

	private void SetColorFromHex(string hex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		FColor color = FColor.FromHex(hex);
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetColor(color);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetColor(color);
		}
		UUISprite? sprite3 = GetSprite(2);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetColor(color);
		}
		UUISprite? sprite4 = GetSprite(4);
		if (sprite4 != null)
		{
			((UUIItem)sprite4).SetColor(color);
		}
		UUISprite? sprite5 = GetSprite(5);
		if (sprite5 != null)
		{
			((UUIItem)sprite5).SetColor(color);
		}
		UUISprite? sprite6 = GetSprite(7);
		if (sprite6 != null)
		{
			((UUIItem)sprite6).SetColor(color);
		}
	}
}

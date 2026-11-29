using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View.Item;

public class BossPilingBuffTipsPanel : UiPanelBase
{
	private enum EDefine
	{
		TexBg,
		TxtName,
		TxtTips,
		TexIcon,
		SpriteQuality,
		NiagaraPurple,
		NiagaraGold,
		CountItem,
		TxtCount,
		NiagaraBlue
	}

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, string> QualityTexMap = new Dictionary<int, string>
	{
		{ 3, "T_BossPilingCollectionQualityBlue" },
		{ 4, "T_BossPilingCollectionQualityPurple" },
		{ 5, "T_BossPilingCollectionQualityGold" }
	};

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, string> QualitySpriteMap = new Dictionary<int, string>
	{
		{ 3, "SP_QualityBlueA" },
		{ 4, "SP_QualityPurpleA" },
		{ 5, "SP_QualityGlodA" }
	};

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUINiagara));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	public void Refresh(BossPilingBuffCountInfo buffInfo)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		BossPilingBuff value = BossPilingConfig.Instance.GetBuffInfo(buffInfo.BuffId).Value;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(value.Name);
		}
		SetTextureByPath(value.Icon, GetTexture(3));
		UUINiagara? uiNiagara = GetUiNiagara(5);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(value.Quality == 3);
		}
		UUINiagara? uiNiagara2 = GetUiNiagara(5);
		if (uiNiagara2 != null)
		{
			((UUIItem)uiNiagara2).SetUIActive(value.Quality == 4);
		}
		UUINiagara? uiNiagara3 = GetUiNiagara(6);
		if (uiNiagara3 != null)
		{
			((UUIItem)uiNiagara3).SetUIActive(value.Quality == 5);
		}
		string valueOrDefault = QualityTexMap.GetValueOrDefault(value.Quality, "");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(valueOrDefault);
		SetTextureByPath(resourcePath, GetTexture(0));
		string valueOrDefault2 = QualitySpriteMap.GetValueOrDefault(value.Quality, "");
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(valueOrDefault2);
		SetSpriteByPath(resourcePath2, GetSprite(4), setSize: false);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(buffInfo.Count > 1);
		}
		if (buffInfo.Count > 1)
		{
			UUIText? text2 = GetText(8);
			if (text2 != null)
			{
				text2.SetText($"x{buffInfo.Count}", true);
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), value.Desc, value.DescArgs());
	}
}

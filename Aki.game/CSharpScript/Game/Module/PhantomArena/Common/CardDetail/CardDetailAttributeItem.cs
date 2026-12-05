using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailAttributeItem : GridProxyAbstract<CardDetailAttributeItemData>
{
	private static class EComponents
	{
		public const int BgSprite = 0;

		public const int AttributeNameText = 1;

		public const int AttributeValueText = 2;
	}

	private const string HIGH_LIGHT_BG_PATH = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity24/SoundRemnantArena/Outside/SP_CardAttrBg1.SP_CardAttrBg1";

	private const string BG_PATH = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity24/SoundRemnantArena/Outside/SP_CardAttrBg2.SP_CardAttrBg2";

	private bool IsHighLight = true;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	public override void Refresh(CardDetailAttributeItemData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.AttributeName);
		GetText(2).SetText(data.AttributeValue.ToString(), true);
		RefreshHighLightState(data.IsHighLight);
	}

	public void RefreshHighLightState(bool isHighLight)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (IsHighLight != isHighLight)
		{
			IsHighLight = isHighLight;
			UUISprite sprite = GetSprite(0);
			UUIText text = GetText(1);
			UUIText text2 = GetText(2);
			string path = (isHighLight ? "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity24/SoundRemnantArena/Outside/SP_CardAttrBg1.SP_CardAttrBg1" : "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity24/SoundRemnantArena/Outside/SP_CardAttrBg2.SP_CardAttrBg2");
			SetSpriteByPath(path, sprite, setSize: false);
			bool flag = !isHighLight;
			bool flag2 = flag;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag2, ref val);
			bool flag3 = flag;
			val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag3, ref val);
			bool flag4 = flag;
			val = ((UUIItem)text2).changeColor;
			((UUIItem)text2).SetChangeColor(flag4, ref val);
		}
	}
}

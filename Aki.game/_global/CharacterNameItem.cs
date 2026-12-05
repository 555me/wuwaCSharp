using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class CharacterNameItem : GridProxyAbstract<CharacterData>
{
	private static class EComponentDefine
	{
		public const int Name = 0;

		public const int Sprite = 1;

		public const int GoodItem = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public override void Refresh(CharacterData data, bool isSelected, int gridIndex)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Character characterConfig = BusinessConfig.Instance.GetCharacterConfig(data.Id);
		if (data.UseScoreName)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), characterConfig.ScoreName);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), characterConfig.Name);
		}
		((UUIItem)GetSprite(1)).SetColor(FColor.FromHex(characterConfig.Color));
	}

	public void SetGoodItemActive(bool value)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(value);
		}
	}
}

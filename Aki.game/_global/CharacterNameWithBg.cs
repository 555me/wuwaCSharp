using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class CharacterNameWithBg : GridProxyAbstract<int>
{
	private static class EComponentDefine
	{
		public const int Sprite = 0;

		public const int Name = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(int characterId, bool isSelected, int gridIndex)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Character characterConfig = BusinessConfig.Instance.GetCharacterConfig(characterId);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), characterConfig.Name);
		((UUIItem)GetSprite(0)).SetColor(FColor.FromHex(characterConfig.Color));
	}
}

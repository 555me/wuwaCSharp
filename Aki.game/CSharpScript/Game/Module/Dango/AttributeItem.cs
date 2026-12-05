using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Dango;

internal class AttributeItem : GridProxyAbstract<AttributeItemData>
{
	private enum EAttributeItemComponent
	{
		SpriteBg,
		NameText,
		Texture
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture))
		};
	}

	public override void Refresh(AttributeItemData data, bool isSelected, int gridIndex)
	{
		if (data.DangoRoleData != null)
		{
			AbyssDangoRoleData? dangoRoleData = data.DangoRoleData;
			string skillCastTypeName = dangoRoleData.GetSkillCastTypeName();
			LguiUtil.Instance.SetLocalTextNew(GetText(1), skillCastTypeName);
			string skillCastTypeIconPath = dangoRoleData.GetSkillCastTypeIconPath();
			SetTextureByPath(skillCastTypeIconPath, GetTexture(2));
		}
	}
}

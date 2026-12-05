using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Settlement;

internal class AttributeItem : GridProxyAbstract<IKurotatoRoleSkillInfo>
{
	private class EAttributeComps
	{
		public const int TextureIcon = 0;

		public const int TextName = 1;

		public const int TextValue = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IKurotatoRoleSkillInfo data, bool isSelected, int gridIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		KurotatoProperty value = KurotatoConfig.Instance.GetPropertyById(data.AttrId).Value;
		SetTextureByPath(value.Icon, GetTexture(0));
		GetText(1).ShowTextNew(value.ShowName);
		GetText(2).SetText(KurotatoUtil.GetPropertyShowValue(data.AttrId, data.Value), true);
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Overview;

public class PropertyInfoItem : GridProxyAbstract<IKurotatoAttrDisplay>
{
	private enum EAttrChildComp
	{
		TextureIcon,
		TextAttr,
		TextNum,
		TextureBg
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IKurotatoAttrDisplay data, bool isSelected, int gridIndex)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		SetTextureByPath(data.Icon, GetTexture(0));
		Nullable propertyById = KurotatoConfig.Instance.GetPropertyById(data.PropertyId);
		string text;
		if (propertyById.HasValue)
		{
			KurotatoProperty valueOrDefault = propertyById.GetValueOrDefault();
			text = ConfigMultiTextLang.GetLocalTextNew(valueOrDefault.ShowName, (string)null) ?? valueOrDefault.ShowName;
		}
		else
		{
			text = "";
		}
		string text2 = text;
		GetText(1).SetText(text2, true);
		GetText(2).SetText(data.Text, true);
		((UUIItem)GetTexture(3)).SetUIActive(gridIndex % 2 == 0);
	}
}

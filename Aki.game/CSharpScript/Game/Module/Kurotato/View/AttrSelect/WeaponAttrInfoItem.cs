using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.AttrSelect;

internal class WeaponAttrInfoItem : SyncGridProxyAbstract<IKurotatoAttrDisplay>
{
	private class EWeaponAttrInfoComp
	{
		public const int TextTitle = 0;

		public const int ItemAttrInfo = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IKurotatoAttrDisplay data)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable propertyById = KurotatoConfig.Instance.GetPropertyById(data.PropertyId);
		if (propertyById.HasValue)
		{
			UUIText? text = GetText(0);
			KurotatoProperty value = propertyById.Value;
			text.ShowTextNew(value.ShowName);
		}
		else
		{
			GetText(0).SetText("", true);
		}
		GetText(1).SetText(data.Text, true);
	}
}

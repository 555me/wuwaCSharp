using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Overview;

public class KurotatoRoleSkillInfoItem : GridProxyAbstract<IKurotatoRoleSkillInfo>
{
	private enum EChildComp
	{
		TextSkillDesc
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IKurotatoRoleSkillInfo data, bool isSelected, int gridIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		KurotatoProperty value = KurotatoConfig.Instance.GetPropertyById(data.AttrId).Value;
		GetText(0).SetText(value.Desc, true);
	}
}

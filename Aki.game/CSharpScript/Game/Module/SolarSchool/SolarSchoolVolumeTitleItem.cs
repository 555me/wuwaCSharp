using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Menu;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolVolumeTitleItem : SyncGridProxyAbstract<EFunction>
{
	private const int Title = 1;

	private const int HelpButton = 2;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(EFunction functionId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		Nullable menuConfigByFunctionId = MenuBaseConfig.Instance.GetMenuConfigByFunctionId(1);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
		if (menuConfigByFunctionId.HasValue)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), new MenuData(menuConfigByFunctionId.Value).SubName);
		}
	}
}

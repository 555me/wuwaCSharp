using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerFeatureItem : GridProxyAbstract<RoleTowerFeatureData>
{
	private static class EChildType
	{
		public const int TxtDesc = 0;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public override void Refresh(RoleTowerFeatureData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Desc, data.DescParams);
	}
}

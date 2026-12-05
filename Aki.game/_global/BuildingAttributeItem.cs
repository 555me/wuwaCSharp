using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class BuildingAttributeItem : GridProxyAbstract<IAdditionData>
{
	private static class EComponentDefine
	{
		public const int Name = 0;

		public const int Value = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(IAdditionData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TextId);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(data.ValueText, true);
		}
	}
}

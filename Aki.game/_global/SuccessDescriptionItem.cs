using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SuccessDescriptionItem : GridProxyAbstract<SingleText>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public void SetDescriptionText(SingleText text)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), text.TextId, text.Params ?? Array.Empty<string>());
	}

	public override void Refresh(SingleText data, bool isSelected, int gridIndex)
	{
		SetDescriptionText(data);
	}
}

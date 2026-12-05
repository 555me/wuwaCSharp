using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorBrochureDetailPointItem : GridProxyAbstract<int>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite))
		};
	}

	public override void Refresh(int curIndex, bool isSelected, int gridIndex)
	{
		SetSelectedState(isSelected);
	}

	private void SetSelectedState(bool isSelected)
	{
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isSelected);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelectedState(isSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelectedState(isSelected: false);
	}
}

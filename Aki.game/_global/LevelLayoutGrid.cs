using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class LevelLayoutGrid : GridProxyAbstract<ILevelLayoutGridData>
{
	private enum ELevelLayoutGridComponent
	{
		DarkItem,
		DarkText,
		LightItem,
		LightText,
		LeftLine,
		Toggle
	}

	private RoleBreakPreviewViewModel? BoundViewModel;

	public LevelLayoutGrid(RoleBreakPreviewViewModel vm)
	{
		BoundViewModel = vm;
	}

	private void Dispose()
	{
		BoundViewModel = null;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnClickToggle)) };
	}

	public override void Refresh(ILevelLayoutGridData data, bool isSelected, int gridIndex)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		GridIndex = gridIndex;
		bool isAvailable = data.IsAvailable;
		string text = data.LevelContent.ToString();
		GetItem(0).SetUIActive(!isAvailable);
		GetText(1).SetText(isAvailable ? "" : text, true);
		GetItem(2).SetUIActive(isAvailable);
		GetText(3).SetText(isAvailable ? text : "", true);
		GetItem(4).SetUIActive(gridIndex != 0);
		GetExtendToggle(5).SetToggleState((EToggleState)(data.IsChosen ? 1 : 0), false, false, false);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		Dispose();
	}

	private void OnClickToggle()
	{
		BoundViewModel.HandleItemOnClickToggle(GridIndex);
	}
}

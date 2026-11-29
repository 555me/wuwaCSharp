using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorWeaponExhibitGrid : LoopScrollMediumItemGrid<SpringManorWeaponExhibitItem>
{
	private Action<int, int>? OnWeaponSelectedCallback;

	private SpringManorWeaponExhibitItem? CurrentData;

	public void BindOnWeaponSelected(Action<int, int> callback)
	{
		OnWeaponSelectedCallback = callback;
	}

	public override void OnSelected(bool _)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool _)
	{
		SetSelected(bSelected: false);
	}

	protected override void OnRefresh(SpringManorWeaponExhibitItem data, bool isSelected, int gridIndex)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		WeaponConfig instance = WeaponConfig.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			Nullable weaponConfigByItemId = instance.GetWeaponConfigByItemId(data.ConfigId);
			if (!weaponConfigByItemId.HasValue)
			{
				obj = null;
			}
			else
			{
				WeaponConf valueOrDefault = weaponConfigByItemId.GetValueOrDefault();
				obj = valueOrDefault.WeaponName;
			}
		}
		if (obj == null)
		{
			obj = "";
		}
		string bottomTextId = (string)obj;
		PropMediumItemGrid parameters = new PropMediumItemGrid
		{
			ItemConfigId = data.ConfigId,
			IsCheckTick = data.IsSelected,
			BottomTextId = bottomTextId
		};
		Apply(parameters);
		SetSelected(isSelected);
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		if (OnWeaponSelectedCallback != null && CurrentData != null)
		{
			OnWeaponSelectedCallback(CurrentData.ConfigId, GridIndex);
		}
	}
}

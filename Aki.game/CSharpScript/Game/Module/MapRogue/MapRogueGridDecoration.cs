using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueGridDecoration : UiPanelBase
{
	private const string GRID_TAKE_SPRITE = "/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/SP_PieceFlag.SP_PieceFlag";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	private void SetSprite(string path)
	{
		UUISprite sprite = GetSprite(0);
		SetSpriteByPath(path, sprite, setSize: false, null, (bool success) =>
		{
			if (success)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
		});
	}

	public void Refresh(MapGridData data)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = data.ExtraPathIndex >= 0;
		((UUIItem)GetSprite(0)).SetUIActive(false);
		if (data.IsExplore && data.GridEventId != 0)
		{
			SetSprite("/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/SP_PieceFlag.SP_PieceFlag");
		}
		else if (flag)
		{
			Nullable gridMapTypeConfigById = MapRogueConfig.Instance.GetGridMapTypeConfigById(data.GridTypeId);
			if (gridMapTypeConfigById.HasValue)
			{
				RogueResGridMapType value = gridMapTypeConfigById.Value;
				List<string> list = new List<string>(value.DecorationPath().Keys);
				SetSprite(list[data.ExtraPathIndex]);
			}
		}
	}

	public void SetVision(bool bHasVision)
	{
		SetActive(bHasVision);
	}
}

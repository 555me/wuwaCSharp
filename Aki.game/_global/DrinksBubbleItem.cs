using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DrinksBubbleItem : UiPanelBase
{
	private static class EBubble
	{
		public const int Icon = 0;
	}

	protected LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUITexture)) };
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public void SetIsVisible(bool value, bool isEnd = false)
	{
		bool flag = IsUiActiveInHierarchy();
		if (!((value == flag && !value) | isEnd))
		{
			SequencePlayer?.StopSequenceByKey("Start");
			SequencePlayer?.StopSequenceByKey("Close");
			SequencePlayer?.PlayLevelSequenceByName(value ? "Start" : "Close");
		}
	}

	public void Update(bool isBatching, int id)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		string path;
		if (isBatching)
		{
			DrinksBatching value = DrinksConfig.Instance.GetBatching(id).Value;
			path = value.Icon;
		}
		else
		{
			DrinksDrinkBase value2 = DrinksConfig.Instance.GetDrinkBase(id).Value;
			path = value2.DrinkIcon;
		}
		SetTextureByPath(path, GetTexture(0));
	}
}

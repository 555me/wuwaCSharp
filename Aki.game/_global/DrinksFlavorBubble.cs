using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DrinksFlavorBubble : UiPanelBase
{
	private class EBubble
	{
		public const int TexIcon = 0;

		public const int TxtValue = 1;
	}

	protected Vector Location = Vector.Create(0.0, 0.0, 0.0);

	protected LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText("+0", true);
		}
	}

	public void Refresh(EDrinksFlavorType type, int value, float locX, float locZ)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		Nullable flavorType = DrinksConfig.Instance.GetFlavorType(type);
		DrinksFlavorType value2 = flavorType.Value;
		SetTextureByPath(value2.Icon, GetTexture(0));
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"+{value}", true);
		}
		Location.X = locX;
		Location.Z = locZ;
		UUIItem? rootItem = RootItem;
		FVector val = Location.ToUeVectorOld();
		rootItem.SetUIWorldLocation(ref val);
		SequencePlayer?.PlayLevelSequenceByName("Start");
	}
}

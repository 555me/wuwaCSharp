using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.Views;

public class MenuScrollSettingTitleItem : MenuScrollSettingBaseItem
{
	private class EComponents
	{
		public const int TitleSprite = 0;

		public const int TitleText = 1;
	}

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		if (SequencePlayer == null)
		{
			SequencePlayer = new LevelSequencePlayer(RootItem);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (SequencePlayer != null)
		{
			SequencePlayer = null;
		}
		if (Data != null)
		{
			Data = null;
		}
	}

	public override void Update(MenuData data, bool bGameSettingsUpdate)
	{
		Data = data;
		RefreshTitle();
	}

	private void RefreshTitle()
	{
		SetSpriteByPath(Data.SubImage, GetSprite(0), setSize: false);
		GetText(1).ShowTextNew(Data.SubName ?? "");
	}

	public override void PlaySequenceFromName(string name)
	{
		SequencePlayer?.PlayLevelSequenceByName(name);
	}

	public override void SetInteractionActive(bool val)
	{
	}
}

using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class LevelItemGrid : GridProxyAbstract<int>
{
	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIArtText))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		UUIArtText? artText = GetArtText(1);
		if (artText != null)
		{
			artText.SetText(data.ToString());
		}
		UUIArtText? artText2 = GetArtText(3);
		if (artText2 != null)
		{
			artText2.SetText(data.ToString());
		}
		SetIsCurrentLevelItem(isSelected);
	}

	public void SetIsCurrentLevelItem(bool isActive)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(isActive);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!isActive);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetIsCurrentLevelItem(isActive: true);
	}

	public void PlayLevelUpAnim()
	{
		LevelSequencePlayer?.PlayLevelSequenceByName("LevelUp");
	}

	public void PlayBigAnim()
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		LevelSequencePlayer?.PlayLevelSequenceByName("TtoA");
	}

	public void PlaySmallAnim()
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		LevelSequencePlayer?.PlayLevelSequenceByName("AtoT");
	}
}

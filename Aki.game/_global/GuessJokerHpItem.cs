using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class GuessJokerHpItem : GridProxyAbstract<bool>
{
	private static class EComponentDefine
	{
		public const int LightSprite = 0;

		public const int BrokenItem = 1;
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool LastIsShow = true;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		((UUIItem)GetSprite(0)).SetUIActive(false);
		GetItem(1).SetUIActive(false);
		LastIsShow = true;
	}

	public override void Refresh(bool isShow, bool isSelected, int gridIndex)
	{
		if (LastIsShow && !isShow)
		{
			ShowBrokenAnim();
		}
		((UUIItem)GetSprite(0)).SetUIActive(isShow);
		GetItem(1).SetUIActive(!isShow);
		LastIsShow = isShow;
	}

	public void ShowBrokenAnim()
	{
		if (LevelSequencePlayer == null)
		{
			LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		}
		LevelSequencePlayer.PlayLevelSequenceByName("Damage");
	}
}

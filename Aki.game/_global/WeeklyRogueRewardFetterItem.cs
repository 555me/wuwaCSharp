using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WeeklyRogueRewardFetterItem : GridProxyAbstract<int>
{
	private enum EFetter
	{
		Sprite,
		Texture
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture))
		};
	}

	protected override void OnStart()
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(data);
		string fetterElementPath = fetterGroupById.FetterElementPath;
		SetTextureByPath(fetterElementPath, GetTexture(1));
	}
}

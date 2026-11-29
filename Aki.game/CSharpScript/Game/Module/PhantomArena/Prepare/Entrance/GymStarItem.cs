using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class GymStarItem : GridProxyAbstract<GymChallengeData>
{
	private class EComponent
	{
		public const int SpriteBg = 0;

		public const int SpriteIcon = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite))
		};
	}

	public override void Refresh(GymChallengeData data, bool isSelected, int gridIndex)
	{
		((UUIItem)GetSprite(0)).SetUIActive(true);
		((UUIItem)GetSprite(1)).SetUIActive(data.State == EChallengeState.Finish);
	}

	public override void OnSelected(bool fireEvent)
	{
	}

	public override void OnDeselected(bool fireEvent)
	{
	}
}

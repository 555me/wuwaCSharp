using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeReviveLifeItem : GridProxyAbstract<bool>
{
	private class EChildType
	{
		public const int SprLight = 0;
	}

	private const string NEWLY_ACQUIRED_LIFE_SEQ = "Get";

	private LevelSequencePlayer? SequencePlayer;

	private bool? IsAvailable;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public override void Refresh(bool data, bool isSelected, int gridIndex)
	{
		if (IsAvailable != data)
		{
			IsAvailable = data;
			OnStateChange(data);
		}
	}

	private void OnStateChange(bool newState)
	{
		UUIItem item = GetItem(0);
		if (newState)
		{
			if (item != null)
			{
				item.SetUIActive(true);
			}
			SequencePlayer?.PlayLevelSequenceByName("Get");
		}
		else
		{
			SequencePlayer?.StopSequenceByKey("Get", needEvent: false, toLastFrame: true);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}
}

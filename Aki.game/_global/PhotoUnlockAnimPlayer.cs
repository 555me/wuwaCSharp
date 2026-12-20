using System;
using Aki.Protocol;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using UnrealEngine;

public class PhotoUnlockAnimPlayer
{
	private LevelSequencePlayer? SequencePlayer;

	public static bool IsUnlockByItem(int relativeItem)
	{
		if (relativeItem == 0)
		{
			return true;
		}
		return InventoryModel.Instance.GetItemCountByConfigId(relativeItem) > 0;
	}

	public static bool IsUnlockAnimationUnplayed(int relativeItem)
	{
		if (relativeItem == 0 || !IsUnlockByItem(relativeItem))
		{
			return false;
		}
		ServerStorageSet obj = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)45) as ServerStorageSet;
		if (obj == null)
		{
			return false;
		}
		return !obj.Has(relativeItem);
	}

	public void TryPlay(UUIItem? rootItem, int relativeItem)
	{
		if (rootItem == null || !((UnrealObject)rootItem).IsValid())
		{
			return;
		}
		if (SequencePlayer == null)
		{
			SequencePlayer = new LevelSequencePlayer(rootItem);
		}
		SequencePlayer.StopSequenceByKey("Unlock", needEvent: false, toLastFrame: true);
		if (relativeItem != 0 && IsUnlockByItem(relativeItem))
		{
			if (!(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)45) is ServerStorageSet serverStorageSet))
			{
				Log.Instance.Error((ELogModule)231, (ELogAuthor)72, "拍照解锁动画取存储项失败", new ReadOnlySpan<(string, object)>(("道具id", (object)relativeItem)));
			}
			else if (!serverStorageSet.Has(relativeItem))
			{
				serverStorageSet.Add(relativeItem);
				SequencePlayer.PlayLevelSequenceByName("Unlock");
			}
		}
	}

	public void Clear()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}
}

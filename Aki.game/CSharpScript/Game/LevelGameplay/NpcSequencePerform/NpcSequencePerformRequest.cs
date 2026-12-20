using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.NpcSequencePerform;

public sealed class NpcSequencePerformRequest
{
	public readonly int RequestId;

	public readonly string Key;

	public readonly string SequencePath;

	public readonly List<NpcSequencePlayItem> PlayItems = new List<NpcSequencePlayItem>();

	public readonly List<int> Actors = new List<int>();

	public readonly List<NpcSequenceBlendOutConfig> BlendOuts = new List<NpcSequenceBlendOutConfig>();

	public NpcSequencePerformRequest(int requestId, string key, string sequencePath)
	{
		RequestId = requestId;
		Key = key;
		SequencePath = sequencePath;
	}

	public bool HasSameActors(NpcSequencePerformRequest other)
	{
		if (Actors.Count != other.Actors.Count)
		{
			return false;
		}
		for (int i = 0; i < Actors.Count; i++)
		{
			if (Actors[i] != other.Actors[i])
			{
				return false;
			}
		}
		return true;
	}

	public bool IsSameContent(NpcSequencePerformRequest other)
	{
		if (SequencePath != other.SequencePath || PlayItems.Count != other.PlayItems.Count || BlendOuts.Count != other.BlendOuts.Count || !HasSameActors(other))
		{
			return false;
		}
		for (int i = 0; i < PlayItems.Count; i++)
		{
			if (!PlayItems[i].IsSame(other.PlayItems[i]))
			{
				return false;
			}
		}
		for (int j = 0; j < BlendOuts.Count; j++)
		{
			if (BlendOuts[j].Target != other.BlendOuts[j].Target || BlendOuts[j].MontageId != other.BlendOuts[j].MontageId)
			{
				return false;
			}
		}
		return true;
	}

	public NpcSequenceBlendOutConfig? GetBlendOut(int target)
	{
		foreach (NpcSequenceBlendOutConfig blendOut in BlendOuts)
		{
			if (blendOut.Target == target)
			{
				return blendOut;
			}
		}
		return null;
	}

	public string GetPlayItemsText()
	{
		string text = "";
		for (int i = 0; i < PlayItems.Count; i++)
		{
			NpcSequencePlayItem npcSequencePlayItem = PlayItems[i];
			if (i > 0)
			{
				text += ",";
			}
			text = text + npcSequencePlayItem.Mark + (npcSequencePlayItem.IsLoop ? "(Loop)" : "") + (npcSequencePlayItem.IsWaitCurrentSequenceFinish ? "(Wait)" : "");
		}
		return text;
	}

	public string GetActorsText()
	{
		string text = "";
		for (int i = 0; i < Actors.Count; i++)
		{
			if (i > 0)
			{
				text += ",";
			}
			text += Actors[i];
		}
		return text;
	}
}

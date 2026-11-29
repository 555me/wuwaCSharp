using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeChooseData
{
	public int BindId;

	public int SubViewIncId;

	public RoverRogueGainOperateType Type;

	public int Layer;

	public bool IsSelect;

	public int MaxTime;

	public int UseTime;

	public int RefreshCost;

	public List<RoverlikeGainEntry> Entries = new List<RoverlikeGainEntry>();

	public RoverlikeChooseData(RoverRogueChooseData proto)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		BindId = proto.BindId;
		Type = proto.Type;
		Layer = proto.Layer;
		IsSelect = proto.IsSelect;
		MaxTime = proto.MaxTime;
		UseTime = proto.UseTime;
		RefreshCost = proto.RefreshCost;
		Entries = new List<RoverlikeGainEntry>();
		if (proto.Entries == null)
		{
			return;
		}
		foreach (RoverRogueGainEntry entry in proto.Entries)
		{
			Entries.Add(new RoverlikeGainEntry(entry));
		}
	}

	public bool EnableRefresh()
	{
		return MaxTime > 0;
	}

	public bool HasRefreshTime()
	{
		return UseTime < MaxTime;
	}

	public bool HasRefreshCost()
	{
		return RoverlikeModel.Instance.Gold >= RefreshCost;
	}

	public bool CanRefresh()
	{
		if (!EnableRefresh())
		{
			return false;
		}
		if (UseTime >= MaxTime)
		{
			return false;
		}
		if (RoverlikeModel.Instance.Gold < RefreshCost)
		{
			return false;
		}
		return true;
	}
}

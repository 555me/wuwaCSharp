using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Game.Module.Map;

internal sealed class DiceGameMapNpcData
{
	public int ActivityId { get; }

	public DiceGameNpc Config
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public DiceGameNpcSnapshot? Snapshot { get; }

	public EDiceGameMapNpcState State { get; }

	public bool HasRedDot
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return DiceGameMapData.IsNpcRowNew(ActivityId, Config, State);
		}
	}

	public bool IsRecommended
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			DiceGameNpc config = Config;
			if (config.Recommend)
			{
				return DiceGameMapData.HasNoFirstClear(Snapshot);
			}
			return false;
		}
	}

	public int NpcId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			DiceGameNpc config = Config;
			return config.Id;
		}
	}

	public int MarkId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			DiceGameNpc config = Config;
			return config.MarkId;
		}
	}

	public int ListId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			DiceGameNpc config = Config;
			return config.ListId;
		}
	}

	public bool IsListVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			DiceGameNpc config = Config;
			return config.Visible != 2;
		}
	}

	public bool IsOccupied
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MapModel instance = MapModel.Instance;
			DiceGameNpc config = Config;
			int mapId = config.MapId;
			config = Config;
			return instance.IsMarkHideByServer(mapId, config.EntityId);
		}
	}

	public string? OccupiedReason
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MapModel instance = MapModel.Instance;
			DiceGameNpc config = Config;
			int mapId = config.MapId;
			config = Config;
			return instance.GetMarkHideReason(mapId, config.EntityId);
		}
	}

	public DiceGameMapNpcData(int activityId, DiceGameNpc config, DiceGameNpcSnapshot? snapshot)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		ActivityId = activityId;
		Config = config;
		Snapshot = snapshot;
		State = DiceGameMapData.GetState(snapshot);
	}
}

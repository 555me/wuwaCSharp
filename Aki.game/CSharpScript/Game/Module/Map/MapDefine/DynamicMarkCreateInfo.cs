using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class DynamicMarkCreateInfo : MarkCreateInfo
{
	protected IDynamicMarkCreateParams CreateParams;

	private EMapGravityDirection? _cachedMapGravity;

	public TTrackTarget TrackTarget
	{
		get
		{
			return CreateParams.TrackTarget;
		}
		set
		{
			CreateParams.TrackTarget = value;
		}
	}

	public int MarkConfigId
	{
		get
		{
			return CreateParams.MarkConfigId;
		}
		set
		{
			CreateParams.MarkConfigId = value;
		}
	}

	public EMarkType MarkType => CreateParams.MarkType;

	public int? MarkId
	{
		get
		{
			return CreateParams.MarkId;
		}
		set
		{
			CreateParams.MarkId = value;
		}
	}

	public ETrackSource? TrackSource => CreateParams.TrackSource;

	public bool DestroyOnUnTrack => CreateParams.DestroyOnUnTrack == true;

	public int? TeleportId
	{
		get
		{
			return CreateParams.TeleportId;
		}
		set
		{
			CreateParams.TeleportId = value;
		}
	}

	public int? EntityConfigId => CreateParams.EntityConfigId;

	public int? AreaId
	{
		get
		{
			return CreateParams.AreaId;
		}
		set
		{
			CreateParams.AreaId = value;
		}
	}

	public MarkState ServerMarkState
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			return CreateParams.ServerMarkState.GetValueOrDefault();
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CreateParams.ServerMarkState = value;
		}
	}

	public int MapId { get; }

	public int? InstanceDungeonId { get; }

	public EMapGravityDirection MapGravity
	{
		get
		{
			if (_cachedMapGravity.HasValue)
			{
				return _cachedMapGravity.Value;
			}
			_cachedMapGravity = CalculateMapGravity();
			return _cachedMapGravity.Value;
		}
	}

	private EMapGravityDirection CalculateMapGravity()
	{
		if (CreateParams.Gravity.HasValue)
		{
			return CreateParams.Gravity.Value;
		}
		if (EntityConfigId.HasValue)
		{
			EMapGravityDirection entityGravityDirection = WorldMapConfig.Instance.GetEntityGravityDirection(MapId, EntityConfigId.Value);
			if (entityGravityDirection != EMapGravityDirection.All)
			{
				return entityGravityDirection;
			}
		}
		EMarkType markType = MarkType;
		if (markType == EMarkType.Custom || markType == EMarkType.TemporaryTeleport || markType == EMarkType.TreasureBoxDetector)
		{
			return EMapGravityDirection.All;
		}
		if (!WorldMapModel.Instance.IsGravityMap(MapId))
		{
			return EMapGravityDirection.All;
		}
		return EMapGravityDirection.Down;
	}

	public DynamicMarkCreateInfo(IDynamicMarkCreateParams @params)
		: base(EMarkCreateType.DynamicMark)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		CreateParams = @params;
		if (CreateParams.MapAndDungeonInfo == null)
		{
			CreateParams.MapAndDungeonInfo = new MapAndDungeonInfo
			{
				MapConfigId = 8
			};
		}
		if (@params.MarkType == EMarkType.Quest)
		{
			int? dungeonId = CreateParams.MapAndDungeonInfo.DungeonId;
			if (dungeonId.HasValue)
			{
				CreateParams.MapAndDungeonInfo.MapConfigId = dungeonId;
			}
		}
		int? mapConfigId = CreateParams.MapAndDungeonInfo.MapConfigId;
		if (mapConfigId.HasValue && mapConfigId.GetValueOrDefault() == 0)
		{
			mapConfigId = 8;
		}
		if (mapConfigId.HasValue)
		{
			CreateParams.MapAndDungeonInfo.MapConfigId = mapConfigId;
		}
		else
		{
			Nullable val = MapConfig.Instance.SearchMapConfigByType(CreateParams.MarkConfigId, @params.MarkType);
			MapAndDungeonInfo? mapAndDungeonInfo = CreateParams.MapAndDungeonInfo;
			int mapId;
			if (!val.Value.IsT1)
			{
				DynamicMapMark asT = val.Value.AsT2;
				mapId = asT.MapId;
			}
			else
			{
				MapMark asT2 = val.Value.AsT1;
				mapId = asT2.MapId;
			}
			mapAndDungeonInfo.MapConfigId = mapId;
		}
		MapAndDungeonInfo mapAndDungeonInfo2 = CreateParams.MapAndDungeonInfo;
		int? dungeonId2 = mapAndDungeonInfo2.DungeonId;
		if (!dungeonId2.HasValue)
		{
			mapAndDungeonInfo2.DungeonId = MapConfig.Instance.SearchMarkInstanceDungeonId(CreateParams.MarkConfigId, @params.MarkType);
		}
		MapId = CreateParams.MapAndDungeonInfo.MapConfigId.Value;
		InstanceDungeonId = CreateParams.MapAndDungeonInfo.DungeonId;
	}
}

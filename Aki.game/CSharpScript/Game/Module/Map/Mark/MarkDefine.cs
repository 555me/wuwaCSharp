using System.Collections.Generic;
using CSharpScript.Game.Module.Map.MapDefine;

namespace CSharpScript.Game.Module.Map.Mark;

[StaticVariableRuleIgnore]
public class MarkDefine
{
	public class FishingShipMarkCacheInfo
	{
		public required int InstanceId;

		public required int TemplateId;

		public required double PositionX;

		public required double PositionY;

		public required double PositionZ;
	}

	public class EMarkLockShowState
	{
		public const int Hide = 0;

		public const int Show = 1;
	}

	public static readonly HashSet<EMarkType> PermanentUpdateTypeSet = new HashSet<EMarkType>
	{
		EMarkType.OtherPlayers,
		EMarkType.EnrichmentArea,
		EMarkType.TreasureBoxDetector,
		EMarkType.FishingShip,
		EMarkType.DarkTidePing
	};

	public static readonly HashSet<EMarkType> CanOutOfBoundUpdateTypeSet = new HashSet<EMarkType> { EMarkType.OtherPlayers };

	public static readonly HashSet<EMarkType> PermanentShowInGravityLayerTypeSet = new HashSet<EMarkType>
	{
		EMarkType.OtherPlayers,
		EMarkType.EnrichmentArea,
		EMarkType.EnrichmentCollectProduct,
		EMarkType.TreasureBoxDetector,
		EMarkType.TreasureBox,
		EMarkType.SoundBox,
		EMarkType.CalmingWindBell
	};

	public static readonly HashSet<EMarkType> AllFloorShowMarkTypeSet = new HashSet<EMarkType>
	{
		EMarkType.Custom,
		EMarkType.SoundBox,
		EMarkType.TreasureBoxDetector
	};

	public const int HONAMI_SCAN_MARK_ITEM_ID = 157012;

	public const float MARK_HIDE_ANCHOR_OFFSET_X = 500000f;
}

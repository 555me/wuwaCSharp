using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityCategory : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntityMainType MainType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntityMainType.Npc;
			}
			return (EEntityMainType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string EntityPlotBindingType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public EControlMatchType ControlMatchType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EControlMatchType.GrowSolution;
			}
			return (EControlMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EMonsterMatchType MonsterMatchType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EMonsterMatchType.Normal;
			}
			return (EMonsterMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EItemFoundationMatchType ItemFoundation
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EItemFoundationMatchType.Branch;
			}
			return (EItemFoundationMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EHideInFlowType HideInFlowType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return EHideInFlowType.None;
			}
			return (EHideInFlowType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ExploratoryDegree
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ETraceMatchType TraceMatchType
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return ETraceMatchType.None;
			}
			return (ETraceMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDestructibleType DestructibleType
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return EDestructibleType.Rock;
			}
			return (EDestructibleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECollectType CollectType
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return ECollectType.Botany;
			}
			return (ECollectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETreasureChestStatType TreasureChestStatType
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return ETreasureChestStatType.OneTime;
			}
			return (ETreasureChestStatType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ENpcType NpcType
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return ENpcType.Common;
			}
			return (ENpcType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EBulletPenetrationType BulletPenetrationType
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return EBulletPenetrationType.Penetrable;
			}
			return (EBulletPenetrationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EMechanismType MechanismType
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return EMechanismType.Portal;
			}
			return (EMechanismType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EInhaledItemType InhaledItemType
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return EInhaledItemType.LonelyDollPollutant;
			}
			return (EInhaledItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPullStatueMatchType PullStatueMatchType
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return EPullStatueMatchType.Statue;
			}
			return (EPullStatueMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVehicleType VehicleType
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return EVehicleType.Gongduola;
			}
			return (EVehicleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EFishingMechanismType FishingMechanismType
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return EFishingMechanismType.FishingPoint;
			}
			return (EFishingMechanismType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EHonamiStoryMapMarkType HonamiStoryMapMarkType
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return EHonamiStoryMapMarkType.EvacuateMachine;
			}
			return (EHonamiStoryMapMarkType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVisionDisplayType VisionDisplayType
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return EVisionDisplayType.MechanicalDeer;
			}
			return (EVisionDisplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ESunSpiritInteractType SunSpiritInteractType
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return ESunSpiritInteractType.RollingBall;
			}
			return (ESunSpiritInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAnimalType AnimalType
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return EAnimalType.Cat;
			}
			return (EAnimalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ERegionType RegionType
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return ERegionType.Lahailuo;
			}
			return (ERegionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ERaceType RaceType
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return ERaceType.Luoyizu;
			}
			return (ERaceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EProfessionType ProfessionType
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return EProfessionType.Teacher;
			}
			return (EProfessionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EGenderType GenderType
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return EGenderType.Male;
			}
			return (EGenderType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CollectiblesDetectionId
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EMonsterChaseType MonsterChaseType
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return EMonsterChaseType.Default;
			}
			return (EMonsterChaseType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAbilityTransferGameplay AbilityTransferType
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return EAbilityTransferGameplay.BlackRockGun;
			}
			return (EAbilityTransferGameplay)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public uint NullMask
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0u;
			}
			return __p.bb.GetUint(num + __p.bb_pos);
		}
	}

	public static IEntityCategory GetRootAsIEntityCategory(ByteBuffer _bb)
	{
		return GetRootAsIEntityCategory(_bb, default);
	}

	public static IEntityCategory GetRootAsIEntityCategory(ByteBuffer _bb, IEntityCategory obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityCategory __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}

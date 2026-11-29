using System;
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

	public int DarkTideMarkId
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EVisionDisplayType VisionDisplayType
	{
		get
		{
			int num = __p.__offset(44);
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
			int num = __p.__offset(46);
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
			int num = __p.__offset(48);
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
			int num = __p.__offset(50);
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
			int num = __p.__offset(52);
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
			int num = __p.__offset(54);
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
			int num = __p.__offset(56);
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
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public uint NullMask
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return 0u;
			}
			return __p.bb.GetUint(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public Span<byte> GetEntityPlotBindingTypeBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEntityPlotBindingTypeArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IEntityCategory> CreateIEntityCategory(FlatBufferBuilder builder, EEntityMainType MainType = EEntityMainType.Npc, StringOffset EntityPlotBindingTypeOffset = default(StringOffset), EControlMatchType ControlMatchType = EControlMatchType.GrowSolution, EMonsterMatchType MonsterMatchType = EMonsterMatchType.Normal, EItemFoundationMatchType ItemFoundation = EItemFoundationMatchType.Branch, EHideInFlowType HideInFlowType = EHideInFlowType.None, int ExploratoryDegree = 0, ETraceMatchType TraceMatchType = ETraceMatchType.None, EDestructibleType DestructibleType = EDestructibleType.Rock, ECollectType CollectType = ECollectType.Botany, ETreasureChestStatType TreasureChestStatType = ETreasureChestStatType.OneTime, ENpcType NpcType = ENpcType.Common, EBulletPenetrationType BulletPenetrationType = EBulletPenetrationType.Penetrable, EMechanismType MechanismType = EMechanismType.Portal, EInhaledItemType InhaledItemType = EInhaledItemType.LonelyDollPollutant, EPullStatueMatchType PullStatueMatchType = EPullStatueMatchType.Statue, EVehicleType VehicleType = EVehicleType.Gongduola, EFishingMechanismType FishingMechanismType = EFishingMechanismType.FishingPoint, EHonamiStoryMapMarkType HonamiStoryMapMarkType = EHonamiStoryMapMarkType.EvacuateMachine, int DarkTideMarkId = 0, EVisionDisplayType VisionDisplayType = EVisionDisplayType.MechanicalDeer, ESunSpiritInteractType SunSpiritInteractType = ESunSpiritInteractType.RollingBall, EAnimalType AnimalType = EAnimalType.Cat, ERegionType RegionType = ERegionType.Lahailuo, ERaceType RaceType = ERaceType.Luoyizu, EProfessionType ProfessionType = EProfessionType.Teacher, EGenderType GenderType = EGenderType.Male, int CollectiblesDetectionId = 0, uint NullMask = 0u)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(29);
		AddNullMask(builder, NullMask);
		AddCollectiblesDetectionId(builder, CollectiblesDetectionId);
		AddDarkTideMarkId(builder, DarkTideMarkId);
		AddExploratoryDegree(builder, ExploratoryDegree);
		AddEntityPlotBindingType(builder, EntityPlotBindingTypeOffset);
		AddGenderType(builder, GenderType);
		AddProfessionType(builder, ProfessionType);
		AddRaceType(builder, RaceType);
		AddRegionType(builder, RegionType);
		AddAnimalType(builder, AnimalType);
		AddSunSpiritInteractType(builder, SunSpiritInteractType);
		AddVisionDisplayType(builder, VisionDisplayType);
		AddHonamiStoryMapMarkType(builder, HonamiStoryMapMarkType);
		AddFishingMechanismType(builder, FishingMechanismType);
		AddVehicleType(builder, VehicleType);
		AddPullStatueMatchType(builder, PullStatueMatchType);
		AddInhaledItemType(builder, InhaledItemType);
		AddMechanismType(builder, MechanismType);
		AddBulletPenetrationType(builder, BulletPenetrationType);
		AddNpcType(builder, NpcType);
		AddTreasureChestStatType(builder, TreasureChestStatType);
		AddCollectType(builder, CollectType);
		AddDestructibleType(builder, DestructibleType);
		AddTraceMatchType(builder, TraceMatchType);
		AddHideInFlowType(builder, HideInFlowType);
		AddItemFoundation(builder, ItemFoundation);
		AddMonsterMatchType(builder, MonsterMatchType);
		AddControlMatchType(builder, ControlMatchType);
		AddMainType(builder, MainType);
		return EndIEntityCategory(builder);
	}

	public static void StartIEntityCategory(FlatBufferBuilder builder)
	{
		builder.StartTable(29);
	}

	public static void AddMainType(FlatBufferBuilder builder, EEntityMainType mainType)
	{
		builder.AddByte(0, (byte)mainType, (byte)0);
	}

	public static void AddEntityPlotBindingType(FlatBufferBuilder builder, StringOffset entityPlotBindingTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, entityPlotBindingTypeOffset.Value, 0);
	}

	public static void AddControlMatchType(FlatBufferBuilder builder, EControlMatchType controlMatchType)
	{
		builder.AddByte(2, (byte)controlMatchType, (byte)0);
	}

	public static void AddMonsterMatchType(FlatBufferBuilder builder, EMonsterMatchType monsterMatchType)
	{
		builder.AddByte(3, (byte)monsterMatchType, (byte)0);
	}

	public static void AddItemFoundation(FlatBufferBuilder builder, EItemFoundationMatchType itemFoundation)
	{
		builder.AddByte(4, (byte)itemFoundation, (byte)0);
	}

	public static void AddHideInFlowType(FlatBufferBuilder builder, EHideInFlowType hideInFlowType)
	{
		builder.AddByte(5, (byte)hideInFlowType, (byte)0);
	}

	public static void AddExploratoryDegree(FlatBufferBuilder builder, int exploratoryDegree)
	{
		builder.AddInt(6, exploratoryDegree, 0);
	}

	public static void AddTraceMatchType(FlatBufferBuilder builder, ETraceMatchType traceMatchType)
	{
		builder.AddByte(7, (byte)traceMatchType, (byte)0);
	}

	public static void AddDestructibleType(FlatBufferBuilder builder, EDestructibleType destructibleType)
	{
		builder.AddByte(8, (byte)destructibleType, (byte)0);
	}

	public static void AddCollectType(FlatBufferBuilder builder, ECollectType collectType)
	{
		builder.AddByte(9, (byte)collectType, (byte)0);
	}

	public static void AddTreasureChestStatType(FlatBufferBuilder builder, ETreasureChestStatType treasureChestStatType)
	{
		builder.AddByte(10, (byte)treasureChestStatType, (byte)0);
	}

	public static void AddNpcType(FlatBufferBuilder builder, ENpcType npcType)
	{
		builder.AddByte(11, (byte)npcType, (byte)0);
	}

	public static void AddBulletPenetrationType(FlatBufferBuilder builder, EBulletPenetrationType bulletPenetrationType)
	{
		builder.AddByte(12, (byte)bulletPenetrationType, (byte)0);
	}

	public static void AddMechanismType(FlatBufferBuilder builder, EMechanismType mechanismType)
	{
		builder.AddByte(13, (byte)mechanismType, (byte)0);
	}

	public static void AddInhaledItemType(FlatBufferBuilder builder, EInhaledItemType inhaledItemType)
	{
		builder.AddByte(14, (byte)inhaledItemType, (byte)0);
	}

	public static void AddPullStatueMatchType(FlatBufferBuilder builder, EPullStatueMatchType pullStatueMatchType)
	{
		builder.AddByte(15, (byte)pullStatueMatchType, (byte)0);
	}

	public static void AddVehicleType(FlatBufferBuilder builder, EVehicleType vehicleType)
	{
		builder.AddByte(16, (byte)vehicleType, (byte)0);
	}

	public static void AddFishingMechanismType(FlatBufferBuilder builder, EFishingMechanismType fishingMechanismType)
	{
		builder.AddByte(17, (byte)fishingMechanismType, (byte)0);
	}

	public static void AddHonamiStoryMapMarkType(FlatBufferBuilder builder, EHonamiStoryMapMarkType honamiStoryMapMarkType)
	{
		builder.AddByte(18, (byte)honamiStoryMapMarkType, (byte)0);
	}

	public static void AddDarkTideMarkId(FlatBufferBuilder builder, int darkTideMarkId)
	{
		builder.AddInt(19, darkTideMarkId, 0);
	}

	public static void AddVisionDisplayType(FlatBufferBuilder builder, EVisionDisplayType visionDisplayType)
	{
		builder.AddByte(20, (byte)visionDisplayType, (byte)0);
	}

	public static void AddSunSpiritInteractType(FlatBufferBuilder builder, ESunSpiritInteractType sunSpiritInteractType)
	{
		builder.AddByte(21, (byte)sunSpiritInteractType, (byte)0);
	}

	public static void AddAnimalType(FlatBufferBuilder builder, EAnimalType animalType)
	{
		builder.AddByte(22, (byte)animalType, (byte)0);
	}

	public static void AddRegionType(FlatBufferBuilder builder, ERegionType regionType)
	{
		builder.AddByte(23, (byte)regionType, (byte)0);
	}

	public static void AddRaceType(FlatBufferBuilder builder, ERaceType raceType)
	{
		builder.AddByte(24, (byte)raceType, (byte)0);
	}

	public static void AddProfessionType(FlatBufferBuilder builder, EProfessionType professionType)
	{
		builder.AddByte(25, (byte)professionType, (byte)0);
	}

	public static void AddGenderType(FlatBufferBuilder builder, EGenderType genderType)
	{
		builder.AddByte(26, (byte)genderType, (byte)0);
	}

	public static void AddCollectiblesDetectionId(FlatBufferBuilder builder, int collectiblesDetectionId)
	{
		builder.AddInt(27, collectiblesDetectionId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, uint nullMask)
	{
		builder.AddUint(28, nullMask, 0u);
	}

	public static Offset<IEntityCategory> EndIEntityCategory(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityCategory>(builder.EndTable());
	}

	public IEntityCategoryT UnPack()
	{
		IEntityCategoryT entityCategoryT = new IEntityCategoryT();
		UnPackTo(entityCategoryT);
		return entityCategoryT;
	}

	public void UnPackTo(IEntityCategoryT _o)
	{
		_o.MainType = MainType;
		_o.EntityPlotBindingType = EntityPlotBindingType;
		_o.ControlMatchType = ControlMatchType;
		_o.MonsterMatchType = MonsterMatchType;
		_o.ItemFoundation = ItemFoundation;
		_o.HideInFlowType = HideInFlowType;
		_o.ExploratoryDegree = ExploratoryDegree;
		_o.TraceMatchType = TraceMatchType;
		_o.DestructibleType = DestructibleType;
		_o.CollectType = CollectType;
		_o.TreasureChestStatType = TreasureChestStatType;
		_o.NpcType = NpcType;
		_o.BulletPenetrationType = BulletPenetrationType;
		_o.MechanismType = MechanismType;
		_o.InhaledItemType = InhaledItemType;
		_o.PullStatueMatchType = PullStatueMatchType;
		_o.VehicleType = VehicleType;
		_o.FishingMechanismType = FishingMechanismType;
		_o.HonamiStoryMapMarkType = HonamiStoryMapMarkType;
		_o.DarkTideMarkId = DarkTideMarkId;
		_o.VisionDisplayType = VisionDisplayType;
		_o.SunSpiritInteractType = SunSpiritInteractType;
		_o.AnimalType = AnimalType;
		_o.RegionType = RegionType;
		_o.RaceType = RaceType;
		_o.ProfessionType = ProfessionType;
		_o.GenderType = GenderType;
		_o.CollectiblesDetectionId = CollectiblesDetectionId;
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityCategory> Pack(FlatBufferBuilder builder, IEntityCategoryT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset entityPlotBindingTypeOffset = ((_o.EntityPlotBindingType == null) ? default(StringOffset) : builder.CreateString(_o.EntityPlotBindingType));
		return CreateIEntityCategory(builder, _o.MainType, entityPlotBindingTypeOffset, _o.ControlMatchType, _o.MonsterMatchType, _o.ItemFoundation, _o.HideInFlowType, _o.ExploratoryDegree, _o.TraceMatchType, _o.DestructibleType, _o.CollectType, _o.TreasureChestStatType, _o.NpcType, _o.BulletPenetrationType, _o.MechanismType, _o.InhaledItemType, _o.PullStatueMatchType, _o.VehicleType, _o.FishingMechanismType, _o.HonamiStoryMapMarkType, _o.DarkTideMarkId, _o.VisionDisplayType, _o.SunSpiritInteractType, _o.AnimalType, _o.RegionType, _o.RaceType, _o.ProfessionType, _o.GenderType, _o.CollectiblesDetectionId, _o.NullMask);
	}
}

using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityCategoryT
{
	public EEntityMainType MainType { get; set; }

	public string EntityPlotBindingType { get; set; }

	public EControlMatchType ControlMatchType { get; set; }

	public EMonsterMatchType MonsterMatchType { get; set; }

	public EItemFoundationMatchType ItemFoundation { get; set; }

	public EHideInFlowType HideInFlowType { get; set; }

	public int ExploratoryDegree { get; set; }

	public ETraceMatchType TraceMatchType { get; set; }

	public EDestructibleType DestructibleType { get; set; }

	public ECollectType CollectType { get; set; }

	public ETreasureChestStatType TreasureChestStatType { get; set; }

	public ENpcType NpcType { get; set; }

	public EBulletPenetrationType BulletPenetrationType { get; set; }

	public EMechanismType MechanismType { get; set; }

	public EInhaledItemType InhaledItemType { get; set; }

	public EPullStatueMatchType PullStatueMatchType { get; set; }

	public EVehicleType VehicleType { get; set; }

	public EFishingMechanismType FishingMechanismType { get; set; }

	public EHonamiStoryMapMarkType HonamiStoryMapMarkType { get; set; }

	public int DarkTideMarkId { get; set; }

	public EVisionDisplayType VisionDisplayType { get; set; }

	public ESunSpiritInteractType SunSpiritInteractType { get; set; }

	public EAnimalType AnimalType { get; set; }

	public ERegionType RegionType { get; set; }

	public ERaceType RaceType { get; set; }

	public EProfessionType ProfessionType { get; set; }

	public EGenderType GenderType { get; set; }

	public int CollectiblesDetectionId { get; set; }

	public uint NullMask { get; set; }

	public IEntityCategoryT()
	{
		MainType = EEntityMainType.Npc;
		EntityPlotBindingType = null;
		ControlMatchType = EControlMatchType.GrowSolution;
		MonsterMatchType = EMonsterMatchType.Normal;
		ItemFoundation = EItemFoundationMatchType.Branch;
		HideInFlowType = EHideInFlowType.None;
		ExploratoryDegree = 0;
		TraceMatchType = ETraceMatchType.None;
		DestructibleType = EDestructibleType.Rock;
		CollectType = ECollectType.Botany;
		TreasureChestStatType = ETreasureChestStatType.OneTime;
		NpcType = ENpcType.Common;
		BulletPenetrationType = EBulletPenetrationType.Penetrable;
		MechanismType = EMechanismType.Portal;
		InhaledItemType = EInhaledItemType.LonelyDollPollutant;
		PullStatueMatchType = EPullStatueMatchType.Statue;
		VehicleType = EVehicleType.Gongduola;
		FishingMechanismType = EFishingMechanismType.FishingPoint;
		HonamiStoryMapMarkType = EHonamiStoryMapMarkType.EvacuateMachine;
		DarkTideMarkId = 0;
		VisionDisplayType = EVisionDisplayType.MechanicalDeer;
		SunSpiritInteractType = ESunSpiritInteractType.RollingBall;
		AnimalType = EAnimalType.Cat;
		RegionType = ERegionType.Lahailuo;
		RaceType = ERaceType.Luoyizu;
		ProfessionType = EProfessionType.Teacher;
		GenderType = EGenderType.Male;
		CollectiblesDetectionId = 0;
		NullMask = 0u;
	}
}

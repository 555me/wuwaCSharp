using System;
using CSharpScript.Game.Module.SolarSchool;

namespace CSharpScript.Game.Module.ActivityCondition;

[Model(0)]
public class ActivityConditionModel : ModelBase
{
	private static ActivityConditionModel? _Instance;

	public static ActivityConditionModel Instance => _Instance;

	protected override bool OnInit()
	{
		RegisterFactories();
		return true;
	}

	protected override bool OnClear()
	{
		ActivityConditionCenter.Instance.ClearAll();
		return true;
	}

	private static void RegisterFactories()
	{
		RegisterFactory(EActivityConditionType.SolarSchoolConditionSecondAttrValue, () => new SolarSchoolConditionSecondAttrValue());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionBehaviorCount, () => new SolarSchoolConditionBehaviorCount());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionRoleFavorLevel, () => new SolarSchoolConditionRoleFavorLevel());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionRoleFavorValueFull, () => new SolarSchoolConditionRoleFavorValueFull());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionExamScore, () => new SolarSchoolConditionExamScore());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionRoleUnlocked, () => new SolarSchoolConditionRoleUnlocked());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionDateInRange, () => new SolarSchoolConditionDateInRange());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionDateReached, () => new SolarSchoolConditionDateReached());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionSpecialState, () => new SolarSchoolConditionSpecialState());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionSpecialFinishedCount, () => new SolarSchoolConditionSpecialFinishedCount());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionHasItem, () => new SolarSchoolConditionHasItem());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionRoundCount, () => new SolarSchoolConditionRoundCount());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionLocationUnlocked, () => new SolarSchoolConditionLocationUnlocked());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionWeekday, () => new SolarSchoolConditionWeekday());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionAtLocation, () => new SolarSchoolConditionAtLocation());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionAvgParam, () => new SolarSchoolConditionAvgParam());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionTodayInstance, () => new SolarSchoolConditionTodayInstance());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionEndingSelected, () => new SolarSchoolConditionEndingSelected());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionTired, () => new SolarSchoolConditionTired());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionTimeSlot, () => new SolarSchoolConditionTimeSlot());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionBehaviorUnlocked, () => new SolarSchoolConditionBehaviorUnlocked());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionInfluenceLevel, () => new SolarSchoolConditionInfluenceLevel());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionAttrCount, () => new SolarSchoolConditionAttrCount());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionShopPurchaseCount, () => new SolarSchoolConditionShopPurchaseCount());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionGiftCount, () => new SolarSchoolConditionGiftCount());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionQuestRewardClaimed, () => new SolarSchoolConditionQuestRewardClaimed());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionQuestNodeState, () => new SolarSchoolConditionQuestNodeState());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionItemCountRange, () => new SolarSchoolConditionItemCountRange());
		RegisterFactory(EActivityConditionType.SolarSchoolConditionEndingUnlocked, () => new SolarSchoolConditionEndingUnlocked());
	}

	private static void RegisterFactory(EActivityConditionType type, Func<ActivityConditionBase> factory)
	{
		ActivityConditionCenter.Instance.RegisterFactory(type, factory);
	}

	public static ActivityConditionModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ActivityConditionModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityConditionModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

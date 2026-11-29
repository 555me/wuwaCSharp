using System;
using System.Collections.Generic;
using Aki.Protocol;

public class SurvivorsRogueCommandFactory
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ESurvivorsRogueCommandType, Type> TypeCommandClassCtorMap = new Dictionary<ESurvivorsRogueCommandType, Type>
	{
		[ESurvivorsRogueCommandType.RewardGot] = typeof(SurvivorsRogueCommandRewardGot),
		[ESurvivorsRogueCommandType.RewardSelect] = typeof(SurvivorsRogueCommandRewardSelect),
		[ESurvivorsRogueCommandType.WeaponSelect] = typeof(SurvivorsRogueCommandWeaponSelect),
		[ESurvivorsRogueCommandType.Shop] = typeof(SurvivorsRogueCommandShop),
		[ESurvivorsRogueCommandType.Evolve] = typeof(SurvivorsRogueCommandEvolve),
		[ESurvivorsRogueCommandType.ResultSettle] = typeof(SurvivorsRogueCommandResultSettle),
		[ESurvivorsRogueCommandType.AdditionRewardGot] = typeof(SurvivorsRogueCommandAdditionRewardGot)
	};

	public static SurvivorsRogueCommandBase? Create(SurvivorsOpData data)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		ESurvivorsRogueCommandType? eSurvivorsRogueCommandType = null;
		switch (((object)data.DataCase/*cast due to constrained. prefix*/).ToString())
		{
		case "Proto_TokenAwardView":
			eSurvivorsRogueCommandType = ESurvivorsRogueCommandType.RewardGot;
			break;
		case "Proto_TokenSelectView":
			eSurvivorsRogueCommandType = ESurvivorsRogueCommandType.RewardSelect;
			break;
		case "Proto_WeaponSelectView":
			eSurvivorsRogueCommandType = ESurvivorsRogueCommandType.WeaponSelect;
			break;
		case "Proto_ShopView":
			eSurvivorsRogueCommandType = ESurvivorsRogueCommandType.Shop;
			break;
		case "Proto_EvolveView":
			eSurvivorsRogueCommandType = ESurvivorsRogueCommandType.Evolve;
			break;
		case "Proto_ResultView":
			eSurvivorsRogueCommandType = ESurvivorsRogueCommandType.ResultSettle;
			break;
		case "Proto_RoleOrWeaponUpView":
			eSurvivorsRogueCommandType = ESurvivorsRogueCommandType.AdditionRewardGot;
			break;
		}
		if (!eSurvivorsRogueCommandType.HasValue)
		{
			return null;
		}
		return (SurvivorsRogueCommandBase)Activator.CreateInstance(TypeCommandClassCtorMap[eSurvivorsRogueCommandType.Value], eSurvivorsRogueCommandType.Value);
	}
}

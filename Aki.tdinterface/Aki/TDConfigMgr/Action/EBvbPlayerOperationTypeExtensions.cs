using System;

namespace Aki.TDConfigMgr.Action;

public static class EBvbPlayerOperationTypeExtensions
{
	public static string ToEnumString(this EBvbPlayerOperationType value)
	{
		return value switch
		{
			EBvbPlayerOperationType.BvbDeploy => "BvbDeploy", 
			EBvbPlayerOperationType.BvbEvolution => "BvbEvolution", 
			EBvbPlayerOperationType.BvbChangeHandCard => "BvbChangeHandCard", 
			EBvbPlayerOperationType.BvbChangeBoardCard => "BvbChangeBoardCard", 
			EBvbPlayerOperationType.BvbRecycleHandCard => "BvbRecycleHandCard", 
			EBvbPlayerOperationType.BvbRecycleBoardCard => "BvbRecycleBoardCard", 
			EBvbPlayerOperationType.BvbEndTurn => "BvbEndTurn", 
			EBvbPlayerOperationType.BvbUseItemCardSkill => "BvbUseItemCardSkill", 
			EBvbPlayerOperationType.BvbUseFieldCardSkill => "BvbUseFieldCardSkill", 
			EBvbPlayerOperationType.BvbSelectCard => "BvbSelectCard", 
			_ => value.ToString(), 
		};
	}

	public static EBvbPlayerOperationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBvbPlayerOperationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBvbPlayerOperationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBvbPlayerOperationType.BvbDeploy;
			return false;
		}
		switch (name)
		{
		case "BvbDeploy":
			value = EBvbPlayerOperationType.BvbDeploy;
			return true;
		case "BvbEvolution":
			value = EBvbPlayerOperationType.BvbEvolution;
			return true;
		case "BvbChangeHandCard":
			value = EBvbPlayerOperationType.BvbChangeHandCard;
			return true;
		case "BvbChangeBoardCard":
			value = EBvbPlayerOperationType.BvbChangeBoardCard;
			return true;
		case "BvbRecycleHandCard":
			value = EBvbPlayerOperationType.BvbRecycleHandCard;
			return true;
		case "BvbRecycleBoardCard":
			value = EBvbPlayerOperationType.BvbRecycleBoardCard;
			return true;
		case "BvbEndTurn":
			value = EBvbPlayerOperationType.BvbEndTurn;
			return true;
		case "BvbUseItemCardSkill":
			value = EBvbPlayerOperationType.BvbUseItemCardSkill;
			return true;
		case "BvbUseFieldCardSkill":
			value = EBvbPlayerOperationType.BvbUseFieldCardSkill;
			return true;
		case "BvbSelectCard":
			value = EBvbPlayerOperationType.BvbSelectCard;
			return true;
		default:
			value = EBvbPlayerOperationType.BvbDeploy;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[10] { "BvbDeploy", "BvbEvolution", "BvbChangeHandCard", "BvbChangeBoardCard", "BvbRecycleHandCard", "BvbRecycleBoardCard", "BvbEndTurn", "BvbUseItemCardSkill", "BvbUseFieldCardSkill", "BvbSelectCard" };
	}

	public static EBvbPlayerOperationType[] GetValues()
	{
		return new EBvbPlayerOperationType[10]
		{
			EBvbPlayerOperationType.BvbDeploy,
			EBvbPlayerOperationType.BvbEvolution,
			EBvbPlayerOperationType.BvbChangeHandCard,
			EBvbPlayerOperationType.BvbChangeBoardCard,
			EBvbPlayerOperationType.BvbRecycleHandCard,
			EBvbPlayerOperationType.BvbRecycleBoardCard,
			EBvbPlayerOperationType.BvbEndTurn,
			EBvbPlayerOperationType.BvbUseItemCardSkill,
			EBvbPlayerOperationType.BvbUseFieldCardSkill,
			EBvbPlayerOperationType.BvbSelectCard
		};
	}

	public static string[] GetNames()
	{
		return new string[10] { "BvbDeploy", "BvbEvolution", "BvbChangeHandCard", "BvbChangeBoardCard", "BvbRecycleHandCard", "BvbRecycleBoardCard", "BvbEndTurn", "BvbUseItemCardSkill", "BvbUseFieldCardSkill", "BvbSelectCard" };
	}
}

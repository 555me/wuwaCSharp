using System;

namespace Aki.TDConfigMgr.Component;

public static class EJigsawCompleteConditionExtensions
{
	public static string ToEnumString(this EJigsawCompleteCondition value)
	{
		return value switch
		{
			EJigsawCompleteCondition.ActivateAllCorrectPiece => "ActivateAllCorrectPiece", 
			EJigsawCompleteCondition.ActivateSpecifiedPiece => "ActivateSpecifiedPiece", 
			EJigsawCompleteCondition.PutInTheSpecifiedPiece => "PutInTheSpecifiedPiece", 
			EJigsawCompleteCondition.ActivateRenjuPiece => "ActivateRenjuPiece", 
			_ => value.ToString(), 
		};
	}

	public static EJigsawCompleteCondition FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EJigsawCompleteCondition 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EJigsawCompleteCondition value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EJigsawCompleteCondition.ActivateAllCorrectPiece;
			return false;
		}
		switch (name)
		{
		case "ActivateAllCorrectPiece":
			value = EJigsawCompleteCondition.ActivateAllCorrectPiece;
			return true;
		case "ActivateSpecifiedPiece":
			value = EJigsawCompleteCondition.ActivateSpecifiedPiece;
			return true;
		case "PutInTheSpecifiedPiece":
			value = EJigsawCompleteCondition.PutInTheSpecifiedPiece;
			return true;
		case "ActivateRenjuPiece":
			value = EJigsawCompleteCondition.ActivateRenjuPiece;
			return true;
		default:
			value = EJigsawCompleteCondition.ActivateAllCorrectPiece;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "ActivateAllCorrectPiece", "ActivateSpecifiedPiece", "PutInTheSpecifiedPiece", "ActivateRenjuPiece" };
	}

	public static EJigsawCompleteCondition[] GetValues()
	{
		return new EJigsawCompleteCondition[4]
		{
			EJigsawCompleteCondition.ActivateAllCorrectPiece,
			EJigsawCompleteCondition.ActivateSpecifiedPiece,
			EJigsawCompleteCondition.PutInTheSpecifiedPiece,
			EJigsawCompleteCondition.ActivateRenjuPiece
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "ActivateAllCorrectPiece", "ActivateSpecifiedPiece", "PutInTheSpecifiedPiece", "ActivateRenjuPiece" };
	}
}

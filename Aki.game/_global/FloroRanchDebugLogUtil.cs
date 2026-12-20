using Aki.Protocol;

public class FloroRanchDebugLogUtil
{
	public static void LogDayStart()
	{
	}

	public static void LogBuffActionInfo(FloroRanchEntityBase casterEntity, FloroRanchEntityBase targetEntity, FRUnitOperateBuffAction buff)
	{
	}

	public static void LogEatActionInfo(FloroRanchEntityBase casterEntity, FloroRanchEntityBase targetEntity)
	{
	}

	public static void LogEvolveActionInfo(FloroRanchEntityBase targetEntity, FloroRanchCardDataComponent cardDataComponent)
	{
	}

	public static void LogTagActionInfo(FloroRanchEntityBase casterEntity, FRDebugActionInfo tagAction)
	{
	}

	public static void LogFusionStartActionInfo(FloroRanchEntityBase casterEntity, FRMixAction fusionActionData)
	{
	}

	public static void LogFusionEndActionInfo(FRMixAction fusionActionData)
	{
	}

	public static void LogResourceChangeActionInfo(FloroRanchEntityBase casterEntity, FRUnitResourcesChangeAction changeData)
	{
	}

	public static void LogWageSettleActionInfo(FRUnitResourcesChangeAction changeData)
	{
	}

	private static string GetCurrencyDebugName(FRUnitResourcesChangeType type)
	{
		return "";
	}

	public static void LogToyLevelUpActionInfo(FloroRanchEntityBase entity, int lastLevel, int newLevel)
	{
	}

	public static void LogStageTributeChangeActionInfo(long newTarget)
	{
	}

	public static void LogSelfDefineValueActionInfo(FloroRanchEntityBase entity, long n, long m, long p)
	{
	}

	public static void LogSacrificeActionInfo(FloroRanchEntityBase casterEntity)
	{
	}

	public static void LogEntityChangeActionInfo(FloroRanchEntityBase casterEntity, FRUnitOperate opType, FloroRanchPlayUnit changeData)
	{
	}

	private static string GetEntityChangeTypeDebugName(FRUnitOperate opType)
	{
		return "";
	}

	private static void Log(string info)
	{
	}
}

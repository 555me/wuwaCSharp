using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TVisibleConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVisibleCondition)typeId switch
		{
			TVisibleCondition.IClock => IClockVerify.Verify(verifier, tablePos), 
			TVisibleCondition.ICompareVar => ICompareVarVerify.Verify(verifier, tablePos), 
			TVisibleCondition.IPreChildQuest => IPreChildQuestVerify.Verify(verifier, tablePos), 
			TVisibleCondition.IPreQuest => IPreQuestVerify.Verify(verifier, tablePos), 
			TVisibleCondition.ISeasonAndWeather => ISeasonAndWeatherVerify.Verify(verifier, tablePos), 
			TVisibleCondition.ITargetEntityInvisible => ITargetEntityInvisibleVerify.Verify(verifier, tablePos), 
			TVisibleCondition.ITimePeriod => ITimePeriodVerify.Verify(verifier, tablePos), 
			TVisibleCondition.IWeather => IWeatherVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IVisibleCondition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVisibleCondition_Union)typeId switch
		{
			IVisibleCondition_Union.IVisibleCondition => IVisibleConditionVerify.Verify(verifier, tablePos), 
			IVisibleCondition_Union.IWeather => IWeatherVerify.Verify(verifier, tablePos), 
			IVisibleCondition_Union.ITimePeriod => ITimePeriodVerify.Verify(verifier, tablePos), 
			IVisibleCondition_Union.IPreQuest => IPreQuestVerify.Verify(verifier, tablePos), 
			IVisibleCondition_Union.IPreChildQuest => IPreChildQuestVerify.Verify(verifier, tablePos), 
			IVisibleCondition_Union.IClock => IClockVerify.Verify(verifier, tablePos), 
			IVisibleCondition_Union.ICompareVar => ICompareVarVerify.Verify(verifier, tablePos), 
			IVisibleCondition_Union.ITargetEntityInvisible => ITargetEntityInvisibleVerify.Verify(verifier, tablePos), 
			IVisibleCondition_Union.ISeasonAndWeather => ISeasonAndWeatherVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

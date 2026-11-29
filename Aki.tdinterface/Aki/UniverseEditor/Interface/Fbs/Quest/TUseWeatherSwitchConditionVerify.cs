using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TUseWeatherSwitchConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TUseWeatherSwitchCondition)typeId switch
		{
			TUseWeatherSwitchCondition.IUseWeatherSwitchConditionAnyWeather => IUseWeatherSwitchConditionAnyWeatherVerify.Verify(verifier, tablePos), 
			TUseWeatherSwitchCondition.IUseWeatherSwitchConditionSpecifiedWeather => IUseWeatherSwitchConditionSpecifiedWeatherVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

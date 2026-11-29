using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IUseWeatherSwitchConditionBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IUseWeatherSwitchConditionBase_Union)typeId switch
		{
			IUseWeatherSwitchConditionBase_Union.IUseWeatherSwitchConditionBase => IUseWeatherSwitchConditionBaseVerify.Verify(verifier, tablePos), 
			IUseWeatherSwitchConditionBase_Union.IUseWeatherSwitchConditionSpecifiedWeather => IUseWeatherSwitchConditionSpecifiedWeatherVerify.Verify(verifier, tablePos), 
			IUseWeatherSwitchConditionBase_Union.IUseWeatherSwitchConditionAnyWeather => IUseWeatherSwitchConditionAnyWeatherVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}

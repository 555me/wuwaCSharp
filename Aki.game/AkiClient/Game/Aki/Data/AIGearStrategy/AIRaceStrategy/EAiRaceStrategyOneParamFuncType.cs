using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.AIGearStrategy.AIRaceStrategy;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/AIGearStrategy/AIRaceStrategy/EAiRaceStrategyOneParamFuncType.EAiRaceStrategyOneParamFuncType")]
public enum EAiRaceStrategyOneParamFuncType : byte
{
	Constant,
	Linear,
	Quadratic,
	Comparison,
	EAiRaceStrategyOneParamFuncType_MAX
}

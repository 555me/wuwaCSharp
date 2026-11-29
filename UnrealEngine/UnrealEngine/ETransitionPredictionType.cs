using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/SMSystem.ETransitionPredictionType")]
public enum ETransitionPredictionType
{
	Prediction_Server,
	Prediction_Autonomous,
	Prediction_Simulated,
	Prediction_MAX
}

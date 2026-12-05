using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EVelocityCurveType.EVelocityCurveType")]
public enum EVelocityCurveType : byte
{
	None,
	Convex,
	LinearityDown,
	Concave,
	EVelocityCurveType_MAX
}

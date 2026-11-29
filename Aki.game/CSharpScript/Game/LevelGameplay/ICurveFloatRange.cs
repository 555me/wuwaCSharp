using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay;

public interface ICurveFloatRange
{
	UCurveFloat? CurveFloat { get; set; }

	EEasingType EasingType { get; set; }

	ECurveSourceType SourceType { get; set; }

	float FromMin { get; set; }

	float FromMax { get; set; }

	float ToMin { get; set; }

	float ToMax { get; set; }
}

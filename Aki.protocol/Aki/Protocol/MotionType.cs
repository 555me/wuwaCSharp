using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MotionType
{
	[OriginalName("Spurt")]
	Spurt,
	[OriginalName("Pullback")]
	Pullback,
	[OriginalName("BeLand")]
	BeLand,
	[OriginalName("MotionJump")]
	MotionJump,
	[OriginalName("AirSprint")]
	AirSprint,
	[OriginalName("BackFlip")]
	BackFlip,
	[OriginalName("StepAcross")]
	StepAcross,
	[OriginalName("ClimbTop")]
	ClimbTop,
	[OriginalName("LimitDodge")]
	LimitDodge,
	[OriginalName("CounterAttack")]
	CounterAttack
}

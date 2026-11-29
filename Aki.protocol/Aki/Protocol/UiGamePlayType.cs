using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum UiGamePlayType
{
	[OriginalName("Cipher")]
	Cipher,
	[OriginalName("SignalBreak")]
	SignalBreak,
	[OriginalName("SundialPuzzle")]
	SundialPuzzle,
	[OriginalName("MorseCode")]
	MorseCode,
	[OriginalName("SignalDevice")]
	SignalDevice,
	[OriginalName("LifePoint")]
	LifePoint,
	[OriginalName("Reigns")]
	Reigns,
	[OriginalName("TraceTracing")]
	TraceTracing,
	[OriginalName("GolemCrack")]
	GolemCrack,
	[OriginalName("SheriffInference")]
	SheriffInference,
	[OriginalName("WriteLetter")]
	WriteLetter,
	[OriginalName("InstrumentQte")]
	InstrumentQte,
	[OriginalName("RideFlyingCar")]
	RideFlyingCar
}

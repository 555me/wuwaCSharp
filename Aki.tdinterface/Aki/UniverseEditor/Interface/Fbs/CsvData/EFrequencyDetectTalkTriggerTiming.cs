namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public enum EFrequencyDetectTalkTriggerTiming : byte
{
	AiStartPaint,
	AiEndPaint,
	PlayerStartPaint,
	PlayerEndPaint,
	PlayerOutOfRange,
	PlayerPaintWrongAiLine,
	PlayerIdleTimeout,
	AllTrackPainted
}

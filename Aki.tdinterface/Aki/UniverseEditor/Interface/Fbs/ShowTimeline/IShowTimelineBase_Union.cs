namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public enum IShowTimelineBase_Union : byte
{
	NONE,
	IShowTimelineBase,
	IShowTimelineCheckpoint,
	IShowTimelineInput,
	IShowTimelineAction,
	IShowTimelineBuff,
	IShowTimelineGuide
}

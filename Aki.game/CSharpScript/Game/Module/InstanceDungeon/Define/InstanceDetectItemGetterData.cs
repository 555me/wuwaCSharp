namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDetectItemGetterData : IInstanceDetectItemGetterData
{
	public TInstanceSubtitleTextIdGetter? SubtitleTextIdGetter { get; set; }

	public TInstanceSubtitleArgsGetter? SubtitleArgsGetter { get; set; }

	public TInstanceCheckFinishedGetter? CheckFinishedGetter { get; set; }
}

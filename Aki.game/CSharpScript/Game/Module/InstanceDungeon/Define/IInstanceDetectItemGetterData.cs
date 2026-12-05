namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public interface IInstanceDetectItemGetterData
{
	TInstanceSubtitleTextIdGetter? SubtitleTextIdGetter { get; set; }

	TInstanceSubtitleArgsGetter? SubtitleArgsGetter { get; set; }

	TInstanceCheckFinishedGetter? CheckFinishedGetter { get; set; }
}

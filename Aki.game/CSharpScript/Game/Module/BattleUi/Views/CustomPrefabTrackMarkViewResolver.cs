using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class CustomPrefabTrackMarkViewResolver : ITrackMarkViewResolver
{
	private const string SoundWavePrefabPath = "/Game/Aki/UI/UIResources/UiFight/Prefabs/UiItem_SoundWave.UiItem_SoundWave";

	public TrackedMark? TryCreate(ITrackData trackData)
	{
		if (!(trackData.MarkViewConfig is TrackMarkViewConfig_CustomPrefab trackMarkViewConfig_CustomPrefab))
		{
			return null;
		}
		if (trackMarkViewConfig_CustomPrefab.PrefabPath == "/Game/Aki/UI/UIResources/UiFight/Prefabs/UiItem_SoundWave.UiItem_SoundWave")
		{
			return new TrackedMarkForSoundWave(trackData, trackMarkViewConfig_CustomPrefab);
		}
		Log.Instance.Error((ELogModule)59, (ELogAuthor)87, "配置了未实现的自定义追踪UI预制体，回退默认表现", new ReadOnlySpan<(string, object)>(("PrefabPath", (object)trackMarkViewConfig_CustomPrefab.PrefabPath)));
		return null;
	}
}

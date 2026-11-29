using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IIntervalSplineSpawnAudioConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IIntervalSplineSpawnAudioConfigBase Instance;

	public virtual EIntervalSplineSpawnAudioConfigType Type => (EIntervalSplineSpawnAudioConfigType)Instance.Type;

	public static IIntervalSplineSpawnAudioConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IIntervalSplineSpawnAudioConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IIntervalSplineSpawnAudioConfigBase
		{
			Instance = instance.Value
		};
	}
}

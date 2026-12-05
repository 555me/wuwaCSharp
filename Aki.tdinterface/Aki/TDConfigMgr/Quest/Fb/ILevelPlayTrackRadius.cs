using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ILevelPlayTrackRadius
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ILevelPlayTrackRadius Instance;

	public virtual int TrackRadius => Instance.TrackRadius;

	public static ILevelPlayTrackRadius Create(Aki.UniverseEditor.Interface.Fbs.Quest.ILevelPlayTrackRadius? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILevelPlayTrackRadius
		{
			Instance = instance.Value
		};
	}
}

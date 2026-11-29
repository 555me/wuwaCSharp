using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDisableSceneMusic
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDisableSceneMusic Instance;

	public virtual float? EndDelayTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.EndDelayTime;
		}
	}

	public static IDisableSceneMusic Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDisableSceneMusic? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableSceneMusic
		{
			Instance = instance.Value
		};
	}
}

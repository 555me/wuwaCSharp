using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2CustomFovRange
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2CustomFovRange Instance;

	public virtual int MinFov => Instance.MinFov;

	public virtual int MaxFov => Instance.MaxFov;

	public static ITakePhoto2CustomFovRange Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2CustomFovRange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2CustomFovRange
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveScConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveScConfig Instance;

	public virtual int ScId => Instance.ScId;

	public virtual float DelayTime => Instance.DelayTime;

	public static ILiveScConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveScConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveScConfig
		{
			Instance = instance.Value
		};
	}
}

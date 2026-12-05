using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableLevelPlayConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableLevelPlayConfig Instance;

	public virtual int LevelPlayId => Instance.LevelPlayId;

	public virtual bool Enable => Instance.Enable;

	public static IEnableLevelPlayConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableLevelPlayConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableLevelPlayConfig
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBaseTime
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBaseTime Instance;

	public virtual int Hour => Instance.Hour;

	public virtual int Minute => Instance.Minute;

	public static IBaseTime Create(Aki.UniverseEditor.Interface.Fbs.Action.IBaseTime? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBaseTime
		{
			Instance = instance.Value
		};
	}
}

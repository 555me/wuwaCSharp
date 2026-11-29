using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFixedTime
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFixedTime Instance;

	public virtual int Hour => Instance.Hour;

	public virtual int Minutes => Instance.Minutes;

	public static IFixedTime Create(Aki.UniverseEditor.Interface.Fbs.Action.IFixedTime? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFixedTime
		{
			Instance = instance.Value
		};
	}
}

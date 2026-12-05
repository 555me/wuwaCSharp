using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IThrowMotion
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IThrowMotion Instance;

	public virtual EThrowMotion Type => (EThrowMotion)Instance.Type;

	public static IThrowMotion Create(Aki.UniverseEditor.Interface.Fbs.Component.IThrowMotion? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IThrowMotion
		{
			Instance = instance.Value
		};
	}
}

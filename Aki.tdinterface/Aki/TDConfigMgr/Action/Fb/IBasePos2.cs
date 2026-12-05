using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBasePos2
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBasePos2 Instance;

	public virtual EPos2 Type => (EPos2)Instance.Type;

	public static IBasePos2 Create(Aki.UniverseEditor.Interface.Fbs.Action.IBasePos2? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBasePos2
		{
			Instance = instance.Value
		};
	}
}

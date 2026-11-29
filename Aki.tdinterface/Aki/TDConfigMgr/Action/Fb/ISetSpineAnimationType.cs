using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetSpineAnimationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetSpineAnimationType Instance;

	public virtual ESetSpineAnimation Type => (ESetSpineAnimation)Instance.Type;

	public static ISetSpineAnimationType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetSpineAnimationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetSpineAnimationType
		{
			Instance = instance.Value
		};
	}
}

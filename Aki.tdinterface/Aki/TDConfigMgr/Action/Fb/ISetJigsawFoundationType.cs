using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetJigsawFoundationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetJigsawFoundationType Instance;

	public virtual ESetJigsawFoundationType Type => (ESetJigsawFoundationType)Instance.Type;

	public static ISetJigsawFoundationType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetJigsawFoundationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetJigsawFoundationType
		{
			Instance = instance.Value
		};
	}
}

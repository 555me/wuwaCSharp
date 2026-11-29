using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INewSplineMoveType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INewSplineMoveType Instance;

	public virtual ENewSplineMoveType Type => (ENewSplineMoveType)Instance.Type;

	public static INewSplineMoveType Create(Aki.UniverseEditor.Interface.Fbs.Action.INewSplineMoveType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INewSplineMoveType
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IElementalBoxTargetPosTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IElementalBoxTargetPosTypeBase Instance;

	public virtual EElementalBoxTargetPosType Type => (EElementalBoxTargetPosType)Instance.Type;

	public static IElementalBoxTargetPosTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IElementalBoxTargetPosTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IElementalBoxTargetPosTypeBase
		{
			Instance = instance.Value
		};
	}
}

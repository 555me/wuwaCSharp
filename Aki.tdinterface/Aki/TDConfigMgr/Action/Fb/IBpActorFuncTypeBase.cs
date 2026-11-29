using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBpActorFuncTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBpActorFuncTypeBase Instance;

	public virtual EBpActorFuncType Type => (EBpActorFuncType)Instance.Type;

	public static IBpActorFuncTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IBpActorFuncTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBpActorFuncTypeBase
		{
			Instance = instance.Value
		};
	}
}

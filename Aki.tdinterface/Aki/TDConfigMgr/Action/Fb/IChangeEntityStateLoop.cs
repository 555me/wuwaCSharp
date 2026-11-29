using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IChangeEntityStateLoop : ChangeEntityState
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IChangeEntityStateLoop Instance;

	public override EChangeEntityState Type => (EChangeEntityState)Instance.Type;

	public override int EntityId => Instance.EntityId;

	public virtual ELoopStateType Circulation => (ELoopStateType)Instance.Circulation;

	public static IChangeEntityStateLoop Create(Aki.UniverseEditor.Interface.Fbs.Action.IChangeEntityStateLoop? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChangeEntityStateLoop
		{
			Instance = instance.Value
		};
	}
}

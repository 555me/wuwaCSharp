using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IChangeEntityStateDirectly : ChangeEntityState
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IChangeEntityStateDirectly Instance;

	public override EChangeEntityState Type => (EChangeEntityState)Instance.Type;

	public override int EntityId => Instance.EntityId;

	public virtual string State => Instance.State;

	public virtual bool? DelayChange
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayChange;
		}
	}

	public static IChangeEntityStateDirectly Create(Aki.UniverseEditor.Interface.Fbs.Action.IChangeEntityStateDirectly? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChangeEntityStateDirectly
		{
			Instance = instance.Value
		};
	}
}

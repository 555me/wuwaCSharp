using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPostAkEventTargeted : IPostAkEventType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPostAkEventTargeted Instance;

	public override EPostAkEvent Type => (EPostAkEvent)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual string AkEvent => Instance.AkEvent;

	public virtual bool? PersistWhenEntityDestroyed
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.PersistWhenEntityDestroyed;
		}
	}

	public static IPostAkEventTargeted Create(Aki.UniverseEditor.Interface.Fbs.Action.IPostAkEventTargeted? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPostAkEventTargeted
		{
			Instance = instance.Value
		};
	}
}

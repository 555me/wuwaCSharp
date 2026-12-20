namespace Aki.TDConfigMgr.Action;

public class IPostAkEventTargeted_SetValue
{
	public EPostAkEvent Type;

	public int EntityId;

	public string AkEvent;

	public bool? PersistWhenEntityDestroyed;
}

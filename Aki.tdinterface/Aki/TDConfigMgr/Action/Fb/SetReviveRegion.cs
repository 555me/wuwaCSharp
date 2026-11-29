using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetReviveRegion : ActionParams
{
	private ISetReviveRegion Instance;

	public virtual ESetReviveType SetReviveType => (ESetReviveType)Instance.SetReviveType;

	public virtual int ReviveId => Instance.ReviveId;

	public static SetReviveRegion Create(ISetReviveRegion? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetReviveRegion
		{
			Instance = instance.Value
		};
	}
}

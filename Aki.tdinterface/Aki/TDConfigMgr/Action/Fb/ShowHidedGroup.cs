using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ShowHidedGroup : ActionParams
{
	private IShowHidedGroup Instance;

	public virtual string GroupKey => Instance.GroupKey;

	public virtual bool DelayShow => Instance.DelayShow;

	public static ShowHidedGroup Create(IShowHidedGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ShowHidedGroup
		{
			Instance = instance.Value
		};
	}
}

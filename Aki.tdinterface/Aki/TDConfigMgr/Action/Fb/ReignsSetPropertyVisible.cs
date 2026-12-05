using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ReignsSetPropertyVisible : ActionParams
{
	private IReignsSetPropertyVisible Instance;

	public virtual int PropertyId => Instance.PropertyId;

	public virtual bool IsVisible => Instance.IsVisible;

	public static ReignsSetPropertyVisible Create(IReignsSetPropertyVisible? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ReignsSetPropertyVisible
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class Log : ActionParams
{
	private ILog Instance;

	public virtual string Level => Instance.Level;

	public virtual string Content => Instance.Content;

	public static Log Create(ILog? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new Log
		{
			Instance = instance.Value
		};
	}
}

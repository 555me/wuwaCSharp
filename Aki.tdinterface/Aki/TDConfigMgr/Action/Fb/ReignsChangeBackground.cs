using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ReignsChangeBackground : ActionParams
{
	private IReignsChangeBackground Instance;

	public virtual string Background => Instance.Background;

	public virtual EReignsBackgroundChangeMode ChangeMode => (EReignsBackgroundChangeMode)Instance.ChangeMode;

	public static ReignsChangeBackground Create(IReignsChangeBackground? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ReignsChangeBackground
		{
			Instance = instance.Value
		};
	}
}

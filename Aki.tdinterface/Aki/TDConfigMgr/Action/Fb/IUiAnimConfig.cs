using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IUiAnimConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IUiAnimConfig Instance;

	public virtual string? UiStartAnimName => Instance.UiStartAnimName;

	public virtual string? UiEndAnimName => Instance.UiEndAnimName;

	public static IUiAnimConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IUiAnimConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUiAnimConfig
		{
			Instance = instance.Value
		};
	}
}

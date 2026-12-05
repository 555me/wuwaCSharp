using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMarkMainStateTextTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMarkMainStateTextTarget Instance;

	public virtual string? TidTargetName => Instance.TidTargetName;

	public virtual string? EdTidTargetName => null;

	public static IMarkMainStateTextTarget Create(Aki.UniverseEditor.Interface.Fbs.Component.IMarkMainStateTextTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMarkMainStateTextTarget
		{
			Instance = instance.Value
		};
	}
}

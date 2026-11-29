using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActionMontage
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActionMontage Instance;

	public virtual EActionMontageType MontageType => (EActionMontageType)Instance.MontageType;

	public virtual string Path => Instance.Path;

	public static IActionMontage Create(Aki.UniverseEditor.Interface.Fbs.Action.IActionMontage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActionMontage
		{
			Instance = instance.Value
		};
	}
}

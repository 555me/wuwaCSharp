using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILookAtTargetBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILookAtTargetBase Instance;

	public virtual ELookAtTargetType Type => (ELookAtTargetType)Instance.Type;

	public static ILookAtTargetBase Create(Aki.UniverseEditor.Interface.Fbs.Component.ILookAtTargetBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILookAtTargetBase
		{
			Instance = instance.Value
		};
	}
}

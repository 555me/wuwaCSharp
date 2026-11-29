using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INumberVar
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INumberVar Instance;

	public virtual string Name => Instance.Name;

	public virtual float Value => Instance.Value;

	public static INumberVar Create(Aki.UniverseEditor.Interface.Fbs.Action.INumberVar? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INumberVar
		{
			Instance = instance.Value
		};
	}
}

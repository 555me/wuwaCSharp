using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITurntableControlType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITurntableControlType Instance;

	public virtual EControllerType Type => (EControllerType)Instance.Type;

	public virtual int RotationSpeed => Instance.RotationSpeed;

	public static ITurntableControlType Create(Aki.UniverseEditor.Interface.Fbs.Component.ITurntableControlType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITurntableControlType
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractScreenDetectShapeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractScreenDetectShapeBase Instance;

	public virtual EInteractScreenDetectShape Type => (EInteractScreenDetectShape)Instance.Type;

	public static IInteractScreenDetectShapeBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractScreenDetectShapeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractScreenDetectShapeBase
		{
			Instance = instance.Value
		};
	}
}

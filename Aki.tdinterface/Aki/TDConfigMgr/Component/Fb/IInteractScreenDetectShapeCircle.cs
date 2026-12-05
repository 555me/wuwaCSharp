using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractScreenDetectShapeCircle : IInteractScreenDetectShapeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractScreenDetectShapeCircle Instance;

	public override EInteractScreenDetectShape Type => (EInteractScreenDetectShape)Instance.Type;

	public virtual float RadiusRatio => Instance.RadiusRatio;

	public static IInteractScreenDetectShapeCircle Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractScreenDetectShapeCircle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractScreenDetectShapeCircle
		{
			Instance = instance.Value
		};
	}
}

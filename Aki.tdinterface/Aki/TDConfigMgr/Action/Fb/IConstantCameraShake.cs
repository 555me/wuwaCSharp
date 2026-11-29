using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IConstantCameraShake : ICameraShakeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IConstantCameraShake Instance;

	public override ECameraShakeType Type => (ECameraShakeType)Instance.Type;

	public static IConstantCameraShake Create(Aki.UniverseEditor.Interface.Fbs.Action.IConstantCameraShake? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IConstantCameraShake
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILinearOverRangeCameraShake : ICameraShakeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILinearOverRangeCameraShake Instance;

	public override ECameraShakeType Type => (ECameraShakeType)Instance.Type;

	public virtual int CenterEntityId => Instance.CenterEntityId;

	public virtual int MinRange => Instance.MinRange;

	public virtual int MaxRange => Instance.MaxRange;

	public static ILinearOverRangeCameraShake Create(Aki.UniverseEditor.Interface.Fbs.Action.ILinearOverRangeCameraShake? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILinearOverRangeCameraShake
		{
			Instance = instance.Value
		};
	}
}

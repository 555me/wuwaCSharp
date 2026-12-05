using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDeadEyeEffectConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDeadEyeEffectConfig Instance;

	public virtual string FilterEffect => Instance.FilterEffect;

	public virtual string? TargetIdleMaterialDa => Instance.TargetIdleMaterialDa;

	public virtual string? TargetLockedMaterialDa => Instance.TargetLockedMaterialDa;

	public static IDeadEyeEffectConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IDeadEyeEffectConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDeadEyeEffectConfig
		{
			Instance = instance.Value
		};
	}
}

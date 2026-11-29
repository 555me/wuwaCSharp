using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IModifyTipText : IInteractEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IModifyTipText Instance;

	public override EInteractEffectType Type => (EInteractEffectType)Instance.Type;

	public override float? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

	public virtual string TipText => Instance.TipText;

	public static IModifyTipText Create(Aki.UniverseEditor.Interface.Fbs.Action.IModifyTipText? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IModifyTipText
		{
			Instance = instance.Value
		};
	}
}

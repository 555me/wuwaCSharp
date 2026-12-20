using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFrequencyPaint : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFrequencyPaint Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual bool? HideCloseButton
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.HideCloseButton;
		}
	}

	public static IFrequencyPaint Create(Aki.UniverseEditor.Interface.Fbs.Action.IFrequencyPaint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFrequencyPaint
		{
			Instance = instance.Value
		};
	}
}

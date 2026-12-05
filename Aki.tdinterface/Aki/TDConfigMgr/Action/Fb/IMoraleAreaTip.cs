using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMoraleAreaTip : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMoraleAreaTip Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidAreaNameText => Instance.TidAreaNameText;

	public virtual string TidRecommendText => Instance.TidRecommendText;

	public virtual EMoraleAreaType AreaType => (EMoraleAreaType)Instance.AreaType;

	public virtual EMoraleUiType? UiType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EMoraleUiType)Instance.UiType;
		}
	}

	public virtual string? EdTidAreaNameText => null;

	public virtual string? EdTidRecommendText => null;

	public static IMoraleAreaTip Create(Aki.UniverseEditor.Interface.Fbs.Action.IMoraleAreaTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMoraleAreaTip
		{
			Instance = instance.Value
		};
	}
}

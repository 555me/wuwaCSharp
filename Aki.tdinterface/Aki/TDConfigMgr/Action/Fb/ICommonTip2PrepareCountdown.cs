using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTip2PrepareCountdown : ICommonTip2Type
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTip2PrepareCountdown Instance;

	public override ECommonTip2Type Type => (ECommonTip2Type)Instance.Type;

	public virtual int CountDownNum => Instance.CountDownNum;

	public virtual string TidCountDownTxt => Instance.TidCountDownTxt;

	public virtual ECountDownUiStyle? UiStyle
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (ECountDownUiStyle)Instance.UiStyle;
		}
	}

	public virtual bool? IsBlockPlayer
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsBlockPlayer;
		}
	}

	public virtual string? EdTidCountDownTxt => null;

	public static ICommonTip2PrepareCountdown Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTip2PrepareCountdown? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTip2PrepareCountdown
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITextStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITextStyle Instance;

	private Aki.TDConfigMgr.Action.ICenterTextShowType _ShowAnimCache;

	private bool _ShowAnimInited;

	public virtual Aki.TDConfigMgr.Action.ICenterTextShowType ShowAnim
	{
		get
		{
			if (_ShowAnimInited)
			{
				return _ShowAnimCache;
			}
			_ShowAnimInited = true;
			_ShowAnimCache = ActionReadHelper.ReadITextStyle_ShowAnim(Instance);
			return _ShowAnimCache;
		}
	}

	public virtual EFontSize? FontSize
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EFontSize)Instance.FontSize;
		}
	}

	public virtual ETextAlign? TextAlign
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return (ETextAlign)Instance.TextAlign;
		}
	}

	public virtual ETextHorizontal? TextHorizontal
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return (ETextHorizontal)Instance.TextHorizontal;
		}
	}

	public static ITextStyle Create(Aki.UniverseEditor.Interface.Fbs.Action.ITextStyle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITextStyle
		{
			Instance = instance.Value
		};
	}
}

using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITextStyle
{
	protected Aki.TDConfigMgr.Action.Fb.ITextStyle? FbInstance;

	protected ITextStyle_SetValue? PocoInterface;

	public virtual ICenterTextShowType? ShowAnim
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowAnim;
			}
			return PocoInterface?.ShowAnim;
		}
		set
		{
			GetOrCreatePoco().ShowAnim = value;
		}
	}

	public virtual EFontSize? FontSize
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FontSize;
			}
			return PocoInterface?.FontSize;
		}
		set
		{
			GetOrCreatePoco().FontSize = value;
		}
	}

	public virtual ETextAlign? TextAlign
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TextAlign;
			}
			return PocoInterface?.TextAlign;
		}
		set
		{
			GetOrCreatePoco().TextAlign = value;
		}
	}

	public virtual ETextHorizontal? TextHorizontal
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TextHorizontal;
			}
			return PocoInterface?.TextHorizontal;
		}
		set
		{
			GetOrCreatePoco().TextHorizontal = value;
		}
	}

	private ITextStyle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITextStyle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITextStyle_SetValue());
	}

	public static ITextStyle Create(Aki.TDConfigMgr.Action.Fb.ITextStyle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITextStyle
		{
			FbInstance = instance
		};
	}

	public static ITextStyle CreateFromSetValue(ITextStyle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITextStyle
		{
			PocoInterface = value
		};
	}

	public ITextStyle_SetValue ToSetValue()
	{
		return new ITextStyle_SetValue
		{
			ShowAnim = ShowAnim,
			FontSize = FontSize,
			TextAlign = TextAlign,
			TextHorizontal = TextHorizontal
		};
	}
}

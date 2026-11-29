using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ShowCenterText : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ShowCenterText? FbInstance;

	protected ShowCenterText_SetValue? PocoInterface;

	private ITextStyle _TextStyleCache;

	private bool _TextStyleInited;

	public virtual int TextId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TextId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TextId;
		}
		set
		{
			GetOrCreatePoco().TextId = value;
		}
	}

	public virtual string? TidCenterText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidCenterText;
			}
			return PocoInterface?.TidCenterText;
		}
		set
		{
			GetOrCreatePoco().TidCenterText = value;
		}
	}

	public virtual string? PlotLineKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlotLineKey;
			}
			return PocoInterface?.PlotLineKey;
		}
		set
		{
			GetOrCreatePoco().PlotLineKey = value;
		}
	}

	public virtual float? TotalTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TotalTime;
			}
			return PocoInterface?.TotalTime;
		}
		set
		{
			GetOrCreatePoco().TotalTime = value;
		}
	}

	public virtual ITextStyle? TextStyle
	{
		get
		{
			if (_TextStyleInited)
			{
				return _TextStyleCache;
			}
			_TextStyleInited = true;
			if (FbInstance != null)
			{
				_TextStyleCache = ITextStyle.Create(FbInstance.TextStyle);
			}
			else
			{
				_TextStyleCache = PocoInterface?.TextStyle;
			}
			return _TextStyleCache;
		}
		set
		{
			GetOrCreatePoco().TextStyle = value;
			_TextStyleInited = false;
		}
	}

	public virtual string? BgImageId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BgImageId;
			}
			return PocoInterface?.BgImageId;
		}
		set
		{
			GetOrCreatePoco().BgImageId = value;
		}
	}

	public virtual bool? IsMulLine
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsMulLine;
			}
			return PocoInterface?.IsMulLine;
		}
		set
		{
			GetOrCreatePoco().IsMulLine = value;
		}
	}

	public virtual bool? IsManualNext
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsManualNext;
			}
			return PocoInterface?.IsManualNext;
		}
		set
		{
			GetOrCreatePoco().IsManualNext = value;
		}
	}

	public virtual bool? IsCancelAutoLine
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsCancelAutoLine;
			}
			return PocoInterface?.IsCancelAutoLine;
		}
		set
		{
			GetOrCreatePoco().IsCancelAutoLine = value;
		}
	}

	private ShowCenterText_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ShowCenterText 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ShowCenterText_SetValue());
	}

	public static ShowCenterText Create(Aki.TDConfigMgr.Action.Fb.ShowCenterText? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ShowCenterText
		{
			FbInstance = instance
		};
	}

	public static ShowCenterText CreateFromSetValue(ShowCenterText_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ShowCenterText
		{
			PocoInterface = value
		};
	}

	public ShowCenterText_SetValue ToSetValue()
	{
		return new ShowCenterText_SetValue
		{
			TextId = TextId,
			TidCenterText = TidCenterText,
			PlotLineKey = PlotLineKey,
			TotalTime = TotalTime,
			TextStyle = TextStyle,
			BgImageId = BgImageId,
			IsMulLine = IsMulLine,
			IsManualNext = IsManualNext,
			IsCancelAutoLine = IsCancelAutoLine
		};
	}
}

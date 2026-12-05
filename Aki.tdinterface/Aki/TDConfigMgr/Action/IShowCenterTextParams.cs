using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IShowCenterTextParams
{
	protected Aki.TDConfigMgr.Action.Fb.IShowCenterTextParams? FbInstance;

	protected IShowCenterTextParams_SetValue? PocoInterface;

	private ITextStyle _TextStyleCache;

	private bool _TextStyleInited;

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

	private IShowCenterTextParams_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowCenterTextParams 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowCenterTextParams_SetValue());
	}

	public static IShowCenterTextParams Create(Aki.TDConfigMgr.Action.Fb.IShowCenterTextParams? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowCenterTextParams
		{
			FbInstance = instance
		};
	}

	public static IShowCenterTextParams CreateFromSetValue(IShowCenterTextParams_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowCenterTextParams
		{
			PocoInterface = value
		};
	}

	public IShowCenterTextParams_SetValue ToSetValue()
	{
		return new IShowCenterTextParams_SetValue
		{
			TotalTime = TotalTime,
			TextStyle = TextStyle,
			BgImageId = BgImageId,
			IsMulLine = IsMulLine,
			IsManualNext = IsManualNext,
			IsCancelAutoLine = IsCancelAutoLine
		};
	}
}

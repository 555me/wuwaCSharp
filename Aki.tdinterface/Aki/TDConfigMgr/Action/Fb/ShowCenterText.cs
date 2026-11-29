using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ShowCenterText : ActionParams
{
	private IShowCenterText Instance;

	private ITextStyle? _TextStyleCache;

	private bool _TextStyleInited;

	public virtual int TextId => Instance.TextId;

	public virtual string? TidCenterText => Instance.TidCenterText;

	public virtual string? PlotLineKey => Instance.PlotLineKey;

	public virtual float? TotalTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.TotalTime;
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
			_TextStyleCache = ITextStyle.Create(Instance.TextStyle);
			return _TextStyleCache;
		}
	}

	public virtual string? BgImageId => Instance.BgImageId;

	public virtual bool? IsMulLine
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsMulLine;
		}
	}

	public virtual bool? IsManualNext
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsManualNext;
		}
	}

	public virtual bool? IsCancelAutoLine
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.IsCancelAutoLine;
		}
	}

	public static ShowCenterText Create(IShowCenterText? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ShowCenterText
		{
			Instance = instance.Value
		};
	}
}

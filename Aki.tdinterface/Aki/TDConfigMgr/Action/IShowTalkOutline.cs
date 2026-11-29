using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IShowTalkOutline
{
	protected Aki.TDConfigMgr.Action.Fb.IShowTalkOutline? FbInstance;

	protected IShowTalkOutline_SetValue? PocoInterface;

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

	public virtual string? TidOutline
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidOutline;
			}
			return PocoInterface?.TidOutline;
		}
		set
		{
			GetOrCreatePoco().TidOutline = value;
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

	private IShowTalkOutline_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowTalkOutline 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowTalkOutline_SetValue());
	}

	public static IShowTalkOutline Create(Aki.TDConfigMgr.Action.Fb.IShowTalkOutline? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowTalkOutline
		{
			FbInstance = instance
		};
	}

	public static IShowTalkOutline CreateFromSetValue(IShowTalkOutline_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowTalkOutline
		{
			PocoInterface = value
		};
	}

	public IShowTalkOutline_SetValue ToSetValue()
	{
		return new IShowTalkOutline_SetValue
		{
			TextId = TextId,
			TidOutline = TidOutline,
			PlotLineKey = PlotLineKey
		};
	}
}

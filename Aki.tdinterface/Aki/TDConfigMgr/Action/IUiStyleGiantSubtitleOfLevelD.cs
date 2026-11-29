using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IUiStyleGiantSubtitleOfLevelD : IUiStyleBaseOfLevelD
{
	protected new Aki.TDConfigMgr.Action.Fb.IUiStyleGiantSubtitleOfLevelD? FbInstance;

	protected new IUiStyleGiantSubtitleOfLevelD_SetValue? PocoInterface;

	public override EUiStyleTypeOfLevelD Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EUiStyleTypeOfLevelD.GiantSubtitle;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual EGiantSubtitleStyle Style
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Style;
			}
			if (PocoInterface == null)
			{
				return EGiantSubtitleStyle.Neutral;
			}
			return PocoInterface.Style;
		}
		set
		{
			GetOrCreatePoco().Style = value;
		}
	}

	private IUiStyleGiantSubtitleOfLevelD_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUiStyleGiantSubtitleOfLevelD 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUiStyleGiantSubtitleOfLevelD_SetValue());
	}

	public static IUiStyleGiantSubtitleOfLevelD Create(Aki.TDConfigMgr.Action.Fb.IUiStyleGiantSubtitleOfLevelD? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUiStyleGiantSubtitleOfLevelD
		{
			FbInstance = instance
		};
	}

	public static IUiStyleGiantSubtitleOfLevelD CreateFromSetValue(IUiStyleGiantSubtitleOfLevelD_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUiStyleGiantSubtitleOfLevelD
		{
			PocoInterface = value
		};
	}

	public new IUiStyleGiantSubtitleOfLevelD_SetValue ToSetValue()
	{
		return new IUiStyleGiantSubtitleOfLevelD_SetValue
		{
			Type = Type,
			Style = Style
		};
	}
}

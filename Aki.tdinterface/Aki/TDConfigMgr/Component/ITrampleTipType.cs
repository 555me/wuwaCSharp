using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITrampleTipType
{
	protected Aki.TDConfigMgr.Component.Fb.ITrampleTipType? FbInstance;

	protected ITrampleTipType_SetValue? PocoInterface;

	public virtual ETrampleTipType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETrampleTipType.CountDownTextTip;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITrampleTipType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ITrampleTipType_SetValue());
	}

	public static ITrampleTipType Create(Aki.TDConfigMgr.Component.Fb.ITrampleTipType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrampleTipType
		{
			FbInstance = instance
		};
	}

	public static ITrampleTipType CreateFromSetValue(ITrampleTipType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrampleTipType
		{
			PocoInterface = value
		};
	}

	public ITrampleTipType_SetValue ToSetValue()
	{
		return new ITrampleTipType_SetValue
		{
			Type = Type
		};
	}
}

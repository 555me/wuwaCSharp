using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkItemStyle
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkItemStyle? FbInstance;

	protected ITalkItemStyle_SetValue? PocoInterface;

	public virtual ETalkItemStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkItemStyle.InnerVoice;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITalkItemStyle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkItemStyle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkItemStyle_SetValue());
	}

	public static ITalkItemStyle Create(Aki.TDConfigMgr.Action.Fb.ITalkItemStyle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkItemStyle
		{
			FbInstance = instance
		};
	}

	public static ITalkItemStyle CreateFromSetValue(ITalkItemStyle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkItemStyle
		{
			PocoInterface = value
		};
	}

	public ITalkItemStyle_SetValue ToSetValue()
	{
		return new ITalkItemStyle_SetValue
		{
			Type = Type
		};
	}
}

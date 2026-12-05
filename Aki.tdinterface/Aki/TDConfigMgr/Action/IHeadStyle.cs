using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHeadStyle
{
	protected Aki.TDConfigMgr.Action.Fb.IHeadStyle? FbInstance;

	protected IHeadStyle_SetValue? PocoInterface;

	public virtual EHeadStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHeadStyle.Normal;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IHeadStyle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHeadStyle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHeadStyle_SetValue());
	}

	public static IHeadStyle Create(Aki.TDConfigMgr.Action.Fb.IHeadStyle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHeadStyle
		{
			FbInstance = instance
		};
	}

	public static IHeadStyle CreateFromSetValue(IHeadStyle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHeadStyle
		{
			PocoInterface = value
		};
	}

	public IHeadStyle_SetValue ToSetValue()
	{
		return new IHeadStyle_SetValue
		{
			Type = Type
		};
	}
}

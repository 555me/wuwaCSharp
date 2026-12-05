using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGroupAiMode
{
	protected Aki.TDConfigMgr.Component.Fb.IGroupAiMode? FbInstance;

	protected IGroupAiMode_SetValue? PocoInterface;

	public virtual EGroupAiMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGroupAiMode.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IGroupAiMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGroupAiMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGroupAiMode_SetValue());
	}

	public static IGroupAiMode Create(Aki.TDConfigMgr.Component.Fb.IGroupAiMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGroupAiMode
		{
			FbInstance = instance
		};
	}

	public static IGroupAiMode CreateFromSetValue(IGroupAiMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGroupAiMode
		{
			PocoInterface = value
		};
	}

	public IGroupAiMode_SetValue ToSetValue()
	{
		return new IGroupAiMode_SetValue
		{
			Type = Type
		};
	}
}

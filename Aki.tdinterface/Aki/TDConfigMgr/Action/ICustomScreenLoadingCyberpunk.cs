using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICustomScreenLoadingCyberpunk : ICustomScreenLoadingTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ICustomScreenLoadingCyberpunk? FbInstance;

	protected new ICustomScreenLoadingCyberpunk_SetValue? PocoInterface;

	public override ECustomScreenLoading Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECustomScreenLoading.Cyberpunk;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICustomScreenLoadingCyberpunk_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomScreenLoadingCyberpunk 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomScreenLoadingCyberpunk_SetValue());
	}

	public static ICustomScreenLoadingCyberpunk Create(Aki.TDConfigMgr.Action.Fb.ICustomScreenLoadingCyberpunk? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomScreenLoadingCyberpunk
		{
			FbInstance = instance
		};
	}

	public static ICustomScreenLoadingCyberpunk CreateFromSetValue(ICustomScreenLoadingCyberpunk_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomScreenLoadingCyberpunk
		{
			PocoInterface = value
		};
	}

	public new ICustomScreenLoadingCyberpunk_SetValue ToSetValue()
	{
		return new ICustomScreenLoadingCyberpunk_SetValue
		{
			Type = Type
		};
	}
}

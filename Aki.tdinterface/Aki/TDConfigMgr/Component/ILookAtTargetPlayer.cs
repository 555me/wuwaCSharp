using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILookAtTargetPlayer : ILookAtTargetBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ILookAtTargetPlayer? FbInstance;

	protected new ILookAtTargetPlayer_SetValue? PocoInterface;

	public override ELookAtTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELookAtTargetType.Entity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILookAtTargetPlayer_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILookAtTargetPlayer 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILookAtTargetPlayer_SetValue());
	}

	public static ILookAtTargetPlayer Create(Aki.TDConfigMgr.Component.Fb.ILookAtTargetPlayer? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILookAtTargetPlayer
		{
			FbInstance = instance
		};
	}

	public static ILookAtTargetPlayer CreateFromSetValue(ILookAtTargetPlayer_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILookAtTargetPlayer
		{
			PocoInterface = value
		};
	}

	public new ILookAtTargetPlayer_SetValue ToSetValue()
	{
		return new ILookAtTargetPlayer_SetValue
		{
			Type = Type
		};
	}
}

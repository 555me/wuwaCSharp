using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHookFetchMoveUniform : IHookFetchMoveModeBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IHookFetchMoveUniform? FbInstance;

	protected new IHookFetchMoveUniform_SetValue? PocoInterface;

	public override EHookFetchMoveMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHookFetchMoveMode.Uniform;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float Speed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Speed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Speed;
		}
		set
		{
			GetOrCreatePoco().Speed = value;
		}
	}

	private IHookFetchMoveUniform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHookFetchMoveUniform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHookFetchMoveUniform_SetValue());
	}

	public static IHookFetchMoveUniform Create(Aki.TDConfigMgr.Component.Fb.IHookFetchMoveUniform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHookFetchMoveUniform
		{
			FbInstance = instance
		};
	}

	public static IHookFetchMoveUniform CreateFromSetValue(IHookFetchMoveUniform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHookFetchMoveUniform
		{
			PocoInterface = value
		};
	}

	public new IHookFetchMoveUniform_SetValue ToSetValue()
	{
		return new IHookFetchMoveUniform_SetValue
		{
			Type = Type,
			Speed = Speed
		};
	}
}

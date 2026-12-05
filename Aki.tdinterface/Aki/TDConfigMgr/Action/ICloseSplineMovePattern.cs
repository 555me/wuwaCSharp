using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICloseSplineMovePattern
{
	protected Aki.TDConfigMgr.Action.Fb.ICloseSplineMovePattern? FbInstance;

	protected ICloseSplineMovePattern_SetValue? PocoInterface;

	public virtual ESplineMovePattern Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineMovePattern.PathLine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float? GravitySwitchAngularVelocity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GravitySwitchAngularVelocity;
			}
			return PocoInterface?.GravitySwitchAngularVelocity;
		}
		set
		{
			GetOrCreatePoco().GravitySwitchAngularVelocity = value;
		}
	}

	private ICloseSplineMovePattern_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICloseSplineMovePattern 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICloseSplineMovePattern_SetValue());
	}

	public static ICloseSplineMovePattern Create(Aki.TDConfigMgr.Action.Fb.ICloseSplineMovePattern? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICloseSplineMovePattern
		{
			FbInstance = instance
		};
	}

	public static ICloseSplineMovePattern CreateFromSetValue(ICloseSplineMovePattern_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICloseSplineMovePattern
		{
			PocoInterface = value
		};
	}

	public ICloseSplineMovePattern_SetValue ToSetValue()
	{
		return new ICloseSplineMovePattern_SetValue
		{
			Type = Type,
			GravitySwitchAngularVelocity = GravitySwitchAngularVelocity
		};
	}
}

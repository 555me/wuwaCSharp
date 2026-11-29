using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILimitPlayerMove : ILimitPlayerOption
{
	protected new Aki.TDConfigMgr.Action.Fb.ILimitPlayerMove? FbInstance;

	protected new ILimitPlayerMove_SetValue? PocoInterface;

	public override ELimitPlayOperation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELimitPlayOperation.AllowCamera;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool? IsOnlyForward
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsOnlyForward;
			}
			return PocoInterface?.IsOnlyForward;
		}
		set
		{
			GetOrCreatePoco().IsOnlyForward = value;
		}
	}

	private ILimitPlayerMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILimitPlayerMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILimitPlayerMove_SetValue());
	}

	public static ILimitPlayerMove Create(Aki.TDConfigMgr.Action.Fb.ILimitPlayerMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILimitPlayerMove
		{
			FbInstance = instance
		};
	}

	public static ILimitPlayerMove CreateFromSetValue(ILimitPlayerMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILimitPlayerMove
		{
			PocoInterface = value
		};
	}

	public new ILimitPlayerMove_SetValue ToSetValue()
	{
		return new ILimitPlayerMove_SetValue
		{
			Type = Type,
			IsOnlyForward = IsOnlyForward
		};
	}
}

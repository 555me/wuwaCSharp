using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInhaledChangeSelfState : IInhaledPerResultType
{
	protected new Aki.TDConfigMgr.Component.Fb.IInhaledChangeSelfState? FbInstance;

	protected new IInhaledChangeSelfState_SetValue? PocoInterface;

	public override EInhaledPerResultType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInhaledPerResultType.DestroySelf;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string ChangeSelfState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ChangeSelfState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ChangeSelfState;
		}
		set
		{
			GetOrCreatePoco().ChangeSelfState = value;
		}
	}

	private IInhaledChangeSelfState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInhaledChangeSelfState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInhaledChangeSelfState_SetValue());
	}

	public static IInhaledChangeSelfState Create(Aki.TDConfigMgr.Component.Fb.IInhaledChangeSelfState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInhaledChangeSelfState
		{
			FbInstance = instance
		};
	}

	public static IInhaledChangeSelfState CreateFromSetValue(IInhaledChangeSelfState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInhaledChangeSelfState
		{
			PocoInterface = value
		};
	}

	public new IInhaledChangeSelfState_SetValue ToSetValue()
	{
		return new IInhaledChangeSelfState_SetValue
		{
			Type = Type,
			ChangeSelfState = ChangeSelfState
		};
	}
}

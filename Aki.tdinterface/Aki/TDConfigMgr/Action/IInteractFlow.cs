using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IInteractFlow : IInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IInteractFlow? FbInstance;

	protected new IInteractFlow_SetValue? PocoInterface;

	private PlayFlow _FlowCache;

	private bool _FlowInited;

	public override EInteractOption Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractOption.Flow;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual PlayFlow Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			if (FbInstance != null)
			{
				_FlowCache = PlayFlow.Create(FbInstance.Flow);
			}
			else
			{
				_FlowCache = PocoInterface?.Flow;
			}
			return _FlowCache;
		}
		set
		{
			GetOrCreatePoco().Flow = value;
			_FlowInited = false;
		}
	}

	private IInteractFlow_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractFlow 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractFlow_SetValue());
	}

	public static IInteractFlow Create(Aki.TDConfigMgr.Action.Fb.IInteractFlow? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractFlow
		{
			FbInstance = instance
		};
	}

	public static IInteractFlow CreateFromSetValue(IInteractFlow_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractFlow
		{
			PocoInterface = value
		};
	}

	public new IInteractFlow_SetValue ToSetValue()
	{
		return new IInteractFlow_SetValue
		{
			Type = Type,
			Flow = Flow
		};
	}
}

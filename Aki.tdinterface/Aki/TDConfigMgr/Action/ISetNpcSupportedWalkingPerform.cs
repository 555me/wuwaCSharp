using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetNpcSupportedWalkingPerform : ISetNpcGroupPerformType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetNpcSupportedWalkingPerform? FbInstance;

	protected new ISetNpcSupportedWalkingPerform_SetValue? PocoInterface;

	private IPlayerInitiator _InitiatorCache;

	private bool _InitiatorInited;

	public override ENpcGroupPerformType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcGroupPerformType.HandInHand;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IPlayerInitiator Initiator
	{
		get
		{
			if (_InitiatorInited)
			{
				return _InitiatorCache;
			}
			_InitiatorInited = true;
			if (FbInstance != null)
			{
				_InitiatorCache = IPlayerInitiator.Create(FbInstance.Initiator);
			}
			else
			{
				_InitiatorCache = PocoInterface?.Initiator;
			}
			return _InitiatorCache;
		}
		set
		{
			GetOrCreatePoco().Initiator = value;
			_InitiatorInited = false;
		}
	}

	public virtual int Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	private ISetNpcSupportedWalkingPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetNpcSupportedWalkingPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetNpcSupportedWalkingPerform_SetValue());
	}

	public static ISetNpcSupportedWalkingPerform Create(Aki.TDConfigMgr.Action.Fb.ISetNpcSupportedWalkingPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetNpcSupportedWalkingPerform
		{
			FbInstance = instance
		};
	}

	public static ISetNpcSupportedWalkingPerform CreateFromSetValue(ISetNpcSupportedWalkingPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetNpcSupportedWalkingPerform
		{
			PocoInterface = value
		};
	}

	public new ISetNpcSupportedWalkingPerform_SetValue ToSetValue()
	{
		return new ISetNpcSupportedWalkingPerform_SetValue
		{
			Type = Type,
			Initiator = Initiator,
			Target = Target
		};
	}
}

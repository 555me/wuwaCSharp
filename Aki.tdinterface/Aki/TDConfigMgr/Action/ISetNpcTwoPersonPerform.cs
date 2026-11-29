using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetNpcTwoPersonPerform : ISetNpcGroupPerformType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetNpcTwoPersonPerform? FbInstance;

	protected new ISetNpcTwoPersonPerform_SetValue? PocoInterface;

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

	public virtual string GroupPerformMark
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GroupPerformMark;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.GroupPerformMark;
		}
		set
		{
			GetOrCreatePoco().GroupPerformMark = value;
		}
	}

	public virtual ENpcGroupPerformNpcType NpcType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NpcType;
			}
			if (PocoInterface == null)
			{
				return ENpcGroupPerformNpcType.LevelBCommonMale;
			}
			return PocoInterface.NpcType;
		}
		set
		{
			GetOrCreatePoco().NpcType = value;
		}
	}

	public virtual EWaitInteractNpcMontageWaitType? WaitInteractNpcType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WaitInteractNpcType;
			}
			return PocoInterface?.WaitInteractNpcType;
		}
		set
		{
			GetOrCreatePoco().WaitInteractNpcType = value;
		}
	}

	private ISetNpcTwoPersonPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetNpcTwoPersonPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetNpcTwoPersonPerform_SetValue());
	}

	public static ISetNpcTwoPersonPerform Create(Aki.TDConfigMgr.Action.Fb.ISetNpcTwoPersonPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetNpcTwoPersonPerform
		{
			FbInstance = instance
		};
	}

	public static ISetNpcTwoPersonPerform CreateFromSetValue(ISetNpcTwoPersonPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetNpcTwoPersonPerform
		{
			PocoInterface = value
		};
	}

	public new ISetNpcTwoPersonPerform_SetValue ToSetValue()
	{
		return new ISetNpcTwoPersonPerform_SetValue
		{
			Type = Type,
			Initiator = Initiator,
			Target = Target,
			GroupPerformMark = GroupPerformMark,
			NpcType = NpcType,
			WaitInteractNpcType = WaitInteractNpcType
		};
	}
}

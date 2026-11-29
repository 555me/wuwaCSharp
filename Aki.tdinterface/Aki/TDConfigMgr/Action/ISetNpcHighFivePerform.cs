using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetNpcHighFivePerform : ISetNpcGroupPerformType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetNpcHighFivePerform? FbInstance;

	protected new ISetNpcHighFivePerform_SetValue? PocoInterface;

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

	private ISetNpcHighFivePerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetNpcHighFivePerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetNpcHighFivePerform_SetValue());
	}

	public static ISetNpcHighFivePerform Create(Aki.TDConfigMgr.Action.Fb.ISetNpcHighFivePerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetNpcHighFivePerform
		{
			FbInstance = instance
		};
	}

	public static ISetNpcHighFivePerform CreateFromSetValue(ISetNpcHighFivePerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetNpcHighFivePerform
		{
			PocoInterface = value
		};
	}

	public new ISetNpcHighFivePerform_SetValue ToSetValue()
	{
		return new ISetNpcHighFivePerform_SetValue
		{
			Type = Type,
			Initiator = Initiator,
			Target = Target,
			NpcType = NpcType
		};
	}
}

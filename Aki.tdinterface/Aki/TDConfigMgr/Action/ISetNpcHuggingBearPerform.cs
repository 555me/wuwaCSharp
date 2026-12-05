using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetNpcHuggingBearPerform : ISetNpcGroupPerformType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetNpcHuggingBearPerform? FbInstance;

	protected new ISetNpcHuggingBearPerform_SetValue? PocoInterface;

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

	private ISetNpcHuggingBearPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetNpcHuggingBearPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetNpcHuggingBearPerform_SetValue());
	}

	public static ISetNpcHuggingBearPerform Create(Aki.TDConfigMgr.Action.Fb.ISetNpcHuggingBearPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetNpcHuggingBearPerform
		{
			FbInstance = instance
		};
	}

	public static ISetNpcHuggingBearPerform CreateFromSetValue(ISetNpcHuggingBearPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetNpcHuggingBearPerform
		{
			PocoInterface = value
		};
	}

	public new ISetNpcHuggingBearPerform_SetValue ToSetValue()
	{
		return new ISetNpcHuggingBearPerform_SetValue
		{
			Type = Type,
			Initiator = Initiator,
			Target = Target,
			NpcType = NpcType
		};
	}
}

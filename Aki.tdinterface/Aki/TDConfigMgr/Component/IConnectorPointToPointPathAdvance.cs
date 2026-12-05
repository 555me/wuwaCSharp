using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IConnectorPointToPointPathAdvance : IConnectorLogicType
{
	protected new Aki.TDConfigMgr.Component.Fb.IConnectorPointToPointPathAdvance? FbInstance;

	protected new IConnectorPointToPointPathAdvance_SetValue? PocoInterface;

	private IConnectorEffectConfig _EffectConfigCache;

	private bool _EffectConfigInited;

	private IConnectorPathAdvanceInitiator _InitiatorCache;

	private bool _InitiatorInited;

	private IConnectorPathAdvanceReceiver _ReceiverCache;

	private bool _ReceiverInited;

	public override EConnectorLogicType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EConnectorLogicType.Range;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override IConnectorEffectConfig EffectConfig
	{
		get
		{
			if (_EffectConfigInited)
			{
				return _EffectConfigCache;
			}
			_EffectConfigInited = true;
			if (FbInstance != null)
			{
				_EffectConfigCache = IConnectorEffectConfig.Create(FbInstance.EffectConfig);
			}
			else
			{
				_EffectConfigCache = PocoInterface?.EffectConfig;
			}
			return _EffectConfigCache;
		}
		set
		{
			GetOrCreatePoco().EffectConfig = value;
			_EffectConfigInited = false;
		}
	}

	public virtual IConnectorPathAdvanceInitiator? Initiator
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
				_InitiatorCache = IConnectorPathAdvanceInitiator.Create(FbInstance.Initiator);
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

	public virtual IConnectorPathAdvanceReceiver? Receiver
	{
		get
		{
			if (_ReceiverInited)
			{
				return _ReceiverCache;
			}
			_ReceiverInited = true;
			if (FbInstance != null)
			{
				_ReceiverCache = IConnectorPathAdvanceReceiver.Create(FbInstance.Receiver);
			}
			else
			{
				_ReceiverCache = PocoInterface?.Receiver;
			}
			return _ReceiverCache;
		}
		set
		{
			GetOrCreatePoco().Receiver = value;
			_ReceiverInited = false;
		}
	}

	private IConnectorPointToPointPathAdvance_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IConnectorPointToPointPathAdvance 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IConnectorPointToPointPathAdvance_SetValue());
	}

	public static IConnectorPointToPointPathAdvance Create(Aki.TDConfigMgr.Component.Fb.IConnectorPointToPointPathAdvance? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IConnectorPointToPointPathAdvance
		{
			FbInstance = instance
		};
	}

	public static IConnectorPointToPointPathAdvance CreateFromSetValue(IConnectorPointToPointPathAdvance_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IConnectorPointToPointPathAdvance
		{
			PocoInterface = value
		};
	}

	public new IConnectorPointToPointPathAdvance_SetValue ToSetValue()
	{
		return new IConnectorPointToPointPathAdvance_SetValue
		{
			Type = Type,
			EffectConfig = EffectConfig,
			Initiator = Initiator,
			Receiver = Receiver
		};
	}
}

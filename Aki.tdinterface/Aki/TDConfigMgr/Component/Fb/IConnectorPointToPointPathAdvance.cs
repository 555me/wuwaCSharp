using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IConnectorPointToPointPathAdvance : IConnectorLogicType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IConnectorPointToPointPathAdvance Instance;

	private IConnectorEffectConfig? _EffectConfigCache;

	private bool _EffectConfigInited;

	private IConnectorPathAdvanceInitiator? _InitiatorCache;

	private bool _InitiatorInited;

	private IConnectorPathAdvanceReceiver? _ReceiverCache;

	private bool _ReceiverInited;

	public override EConnectorLogicType Type => (EConnectorLogicType)Instance.Type;

	public override IConnectorEffectConfig EffectConfig
	{
		get
		{
			if (_EffectConfigInited)
			{
				return _EffectConfigCache;
			}
			_EffectConfigInited = true;
			_EffectConfigCache = IConnectorEffectConfig.Create(Instance.EffectConfig);
			return _EffectConfigCache;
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
			_InitiatorCache = IConnectorPathAdvanceInitiator.Create(Instance.Initiator);
			return _InitiatorCache;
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
			_ReceiverCache = IConnectorPathAdvanceReceiver.Create(Instance.Receiver);
			return _ReceiverCache;
		}
	}

	public static IConnectorPointToPointPathAdvance Create(Aki.UniverseEditor.Interface.Fbs.Component.IConnectorPointToPointPathAdvance? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IConnectorPointToPointPathAdvance
		{
			Instance = instance.Value
		};
	}
}

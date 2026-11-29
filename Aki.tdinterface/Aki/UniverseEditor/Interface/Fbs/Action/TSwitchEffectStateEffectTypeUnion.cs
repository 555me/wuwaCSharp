using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSwitchEffectStateEffectTypeUnion
{
	public TSwitchEffectStateEffectType Type { get; set; }

	public object Value { get; set; }

	public TSwitchEffectStateEffectTypeUnion()
	{
		Type = TSwitchEffectStateEffectType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISwitchScreenEffectStateT AsISwitchScreenEffectState()
	{
		return As<ISwitchScreenEffectStateT>();
	}

	public static TSwitchEffectStateEffectTypeUnion FromISwitchScreenEffectState(ISwitchScreenEffectStateT _iswitchscreeneffectstate)
	{
		return new TSwitchEffectStateEffectTypeUnion
		{
			Type = TSwitchEffectStateEffectType.ISwitchScreenEffectState,
			Value = _iswitchscreeneffectstate
		};
	}

	public ISwitchTrailChainEffectStateT AsISwitchTrailChainEffectState()
	{
		return As<ISwitchTrailChainEffectStateT>();
	}

	public static TSwitchEffectStateEffectTypeUnion FromISwitchTrailChainEffectState(ISwitchTrailChainEffectStateT _iswitchtrailchaineffectstate)
	{
		return new TSwitchEffectStateEffectTypeUnion
		{
			Type = TSwitchEffectStateEffectType.ISwitchTrailChainEffectState,
			Value = _iswitchtrailchaineffectstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSwitchEffectStateEffectTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSwitchEffectStateEffectType.ISwitchScreenEffectState => ISwitchScreenEffectState.Pack(builder, _o.AsISwitchScreenEffectState()).Value, 
			TSwitchEffectStateEffectType.ISwitchTrailChainEffectState => ISwitchTrailChainEffectState.Pack(builder, _o.AsISwitchTrailChainEffectState()).Value, 
			_ => 0, 
		};
	}
}

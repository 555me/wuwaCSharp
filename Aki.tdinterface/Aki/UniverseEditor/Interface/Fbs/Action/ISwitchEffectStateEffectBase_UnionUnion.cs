using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwitchEffectStateEffectBase_UnionUnion
{
	public ISwitchEffectStateEffectBase_Union Type { get; set; }

	public object Value { get; set; }

	public ISwitchEffectStateEffectBase_UnionUnion()
	{
		Type = ISwitchEffectStateEffectBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISwitchEffectStateEffectBaseT AsISwitchEffectStateEffectBase()
	{
		return As<ISwitchEffectStateEffectBaseT>();
	}

	public static ISwitchEffectStateEffectBase_UnionUnion FromISwitchEffectStateEffectBase(ISwitchEffectStateEffectBaseT _iswitcheffectstateeffectbase)
	{
		return new ISwitchEffectStateEffectBase_UnionUnion
		{
			Type = ISwitchEffectStateEffectBase_Union.ISwitchEffectStateEffectBase,
			Value = _iswitcheffectstateeffectbase
		};
	}

	public ISwitchScreenEffectStateT AsISwitchScreenEffectState()
	{
		return As<ISwitchScreenEffectStateT>();
	}

	public static ISwitchEffectStateEffectBase_UnionUnion FromISwitchScreenEffectState(ISwitchScreenEffectStateT _iswitchscreeneffectstate)
	{
		return new ISwitchEffectStateEffectBase_UnionUnion
		{
			Type = ISwitchEffectStateEffectBase_Union.ISwitchScreenEffectState,
			Value = _iswitchscreeneffectstate
		};
	}

	public ISwitchTrailChainEffectStateT AsISwitchTrailChainEffectState()
	{
		return As<ISwitchTrailChainEffectStateT>();
	}

	public static ISwitchEffectStateEffectBase_UnionUnion FromISwitchTrailChainEffectState(ISwitchTrailChainEffectStateT _iswitchtrailchaineffectstate)
	{
		return new ISwitchEffectStateEffectBase_UnionUnion
		{
			Type = ISwitchEffectStateEffectBase_Union.ISwitchTrailChainEffectState,
			Value = _iswitchtrailchaineffectstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISwitchEffectStateEffectBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISwitchEffectStateEffectBase_Union.ISwitchEffectStateEffectBase => ISwitchEffectStateEffectBase.Pack(builder, _o.AsISwitchEffectStateEffectBase()).Value, 
			ISwitchEffectStateEffectBase_Union.ISwitchScreenEffectState => ISwitchScreenEffectState.Pack(builder, _o.AsISwitchScreenEffectState()).Value, 
			ISwitchEffectStateEffectBase_Union.ISwitchTrailChainEffectState => ISwitchTrailChainEffectState.Pack(builder, _o.AsISwitchTrailChainEffectState()).Value, 
			_ => 0, 
		};
	}
}

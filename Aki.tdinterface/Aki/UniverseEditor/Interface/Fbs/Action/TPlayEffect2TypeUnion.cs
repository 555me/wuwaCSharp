using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TPlayEffect2TypeUnion
{
	public TPlayEffect2Type Type { get; set; }

	public object Value { get; set; }

	public TPlayEffect2TypeUnion()
	{
		Type = TPlayEffect2Type.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPlayCommonEffectT AsIPlayCommonEffect()
	{
		return As<IPlayCommonEffectT>();
	}

	public static TPlayEffect2TypeUnion FromIPlayCommonEffect(IPlayCommonEffectT _iplaycommoneffect)
	{
		return new TPlayEffect2TypeUnion
		{
			Type = TPlayEffect2Type.IPlayCommonEffect,
			Value = _iplaycommoneffect
		};
	}

	public IPlayDissolveEffectT AsIPlayDissolveEffect()
	{
		return As<IPlayDissolveEffectT>();
	}

	public static TPlayEffect2TypeUnion FromIPlayDissolveEffect(IPlayDissolveEffectT _iplaydissolveeffect)
	{
		return new TPlayEffect2TypeUnion
		{
			Type = TPlayEffect2Type.IPlayDissolveEffect,
			Value = _iplaydissolveeffect
		};
	}

	public IPlayMpcEffectT AsIPlayMpcEffect()
	{
		return As<IPlayMpcEffectT>();
	}

	public static TPlayEffect2TypeUnion FromIPlayMpcEffect(IPlayMpcEffectT _iplaympceffect)
	{
		return new TPlayEffect2TypeUnion
		{
			Type = TPlayEffect2Type.IPlayMpcEffect,
			Value = _iplaympceffect
		};
	}

	public IPlayScreenEffectT AsIPlayScreenEffect()
	{
		return As<IPlayScreenEffectT>();
	}

	public static TPlayEffect2TypeUnion FromIPlayScreenEffect(IPlayScreenEffectT _iplayscreeneffect)
	{
		return new TPlayEffect2TypeUnion
		{
			Type = TPlayEffect2Type.IPlayScreenEffect,
			Value = _iplayscreeneffect
		};
	}

	public ISwitchEffectStateT AsISwitchEffectState()
	{
		return As<ISwitchEffectStateT>();
	}

	public static TPlayEffect2TypeUnion FromISwitchEffectState(ISwitchEffectStateT _iswitcheffectstate)
	{
		return new TPlayEffect2TypeUnion
		{
			Type = TPlayEffect2Type.ISwitchEffectState,
			Value = _iswitcheffectstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPlayEffect2TypeUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPlayEffect2Type.IPlayCommonEffect => IPlayCommonEffect.Pack(builder, _o.AsIPlayCommonEffect()).Value, 
			TPlayEffect2Type.IPlayDissolveEffect => IPlayDissolveEffect.Pack(builder, _o.AsIPlayDissolveEffect()).Value, 
			TPlayEffect2Type.IPlayMpcEffect => IPlayMpcEffect.Pack(builder, _o.AsIPlayMpcEffect()).Value, 
			TPlayEffect2Type.IPlayScreenEffect => IPlayScreenEffect.Pack(builder, _o.AsIPlayScreenEffect()).Value, 
			TPlayEffect2Type.ISwitchEffectState => ISwitchEffectState.Pack(builder, _o.AsISwitchEffectState()).Value, 
			_ => 0, 
		};
	}
}

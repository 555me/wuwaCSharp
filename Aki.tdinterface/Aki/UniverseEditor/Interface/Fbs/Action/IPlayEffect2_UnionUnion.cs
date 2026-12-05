using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayEffect2_UnionUnion
{
	public IPlayEffect2_Union Type { get; set; }

	public object Value { get; set; }

	public IPlayEffect2_UnionUnion()
	{
		Type = IPlayEffect2_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPlayEffect2T AsIPlayEffect2()
	{
		return As<IPlayEffect2T>();
	}

	public static IPlayEffect2_UnionUnion FromIPlayEffect2(IPlayEffect2T _iplayeffect2)
	{
		return new IPlayEffect2_UnionUnion
		{
			Type = IPlayEffect2_Union.IPlayEffect2,
			Value = _iplayeffect2
		};
	}

	public IPlayCommonEffectT AsIPlayCommonEffect()
	{
		return As<IPlayCommonEffectT>();
	}

	public static IPlayEffect2_UnionUnion FromIPlayCommonEffect(IPlayCommonEffectT _iplaycommoneffect)
	{
		return new IPlayEffect2_UnionUnion
		{
			Type = IPlayEffect2_Union.IPlayCommonEffect,
			Value = _iplaycommoneffect
		};
	}

	public IPlayScreenEffectT AsIPlayScreenEffect()
	{
		return As<IPlayScreenEffectT>();
	}

	public static IPlayEffect2_UnionUnion FromIPlayScreenEffect(IPlayScreenEffectT _iplayscreeneffect)
	{
		return new IPlayEffect2_UnionUnion
		{
			Type = IPlayEffect2_Union.IPlayScreenEffect,
			Value = _iplayscreeneffect
		};
	}

	public ISwitchEffectStateT AsISwitchEffectState()
	{
		return As<ISwitchEffectStateT>();
	}

	public static IPlayEffect2_UnionUnion FromISwitchEffectState(ISwitchEffectStateT _iswitcheffectstate)
	{
		return new IPlayEffect2_UnionUnion
		{
			Type = IPlayEffect2_Union.ISwitchEffectState,
			Value = _iswitcheffectstate
		};
	}

	public IPlayDissolveEffectT AsIPlayDissolveEffect()
	{
		return As<IPlayDissolveEffectT>();
	}

	public static IPlayEffect2_UnionUnion FromIPlayDissolveEffect(IPlayDissolveEffectT _iplaydissolveeffect)
	{
		return new IPlayEffect2_UnionUnion
		{
			Type = IPlayEffect2_Union.IPlayDissolveEffect,
			Value = _iplaydissolveeffect
		};
	}

	public IPlayMpcEffectT AsIPlayMpcEffect()
	{
		return As<IPlayMpcEffectT>();
	}

	public static IPlayEffect2_UnionUnion FromIPlayMpcEffect(IPlayMpcEffectT _iplaympceffect)
	{
		return new IPlayEffect2_UnionUnion
		{
			Type = IPlayEffect2_Union.IPlayMpcEffect,
			Value = _iplaympceffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPlayEffect2_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPlayEffect2_Union.IPlayEffect2 => IPlayEffect2.Pack(builder, _o.AsIPlayEffect2()).Value, 
			IPlayEffect2_Union.IPlayCommonEffect => IPlayCommonEffect.Pack(builder, _o.AsIPlayCommonEffect()).Value, 
			IPlayEffect2_Union.IPlayScreenEffect => IPlayScreenEffect.Pack(builder, _o.AsIPlayScreenEffect()).Value, 
			IPlayEffect2_Union.ISwitchEffectState => ISwitchEffectState.Pack(builder, _o.AsISwitchEffectState()).Value, 
			IPlayEffect2_Union.IPlayDissolveEffect => IPlayDissolveEffect.Pack(builder, _o.AsIPlayDissolveEffect()).Value, 
			IPlayEffect2_Union.IPlayMpcEffect => IPlayMpcEffect.Pack(builder, _o.AsIPlayMpcEffect()).Value, 
			_ => 0, 
		};
	}
}

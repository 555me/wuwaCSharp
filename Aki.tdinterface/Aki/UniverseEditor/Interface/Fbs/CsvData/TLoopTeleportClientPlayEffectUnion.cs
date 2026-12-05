using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class TLoopTeleportClientPlayEffectUnion
{
	public TLoopTeleportClientPlayEffect Type { get; set; }

	public object Value { get; set; }

	public TLoopTeleportClientPlayEffectUnion()
	{
		Type = TLoopTeleportClientPlayEffect.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILoopTeleportClientMpcEffectT AsILoopTeleportClientMpcEffect()
	{
		return As<ILoopTeleportClientMpcEffectT>();
	}

	public static TLoopTeleportClientPlayEffectUnion FromILoopTeleportClientMpcEffect(ILoopTeleportClientMpcEffectT _iloopteleportclientmpceffect)
	{
		return new TLoopTeleportClientPlayEffectUnion
		{
			Type = TLoopTeleportClientPlayEffect.ILoopTeleportClientMpcEffect,
			Value = _iloopteleportclientmpceffect
		};
	}

	public ILoopTeleportClientScreenEffectT AsILoopTeleportClientScreenEffect()
	{
		return As<ILoopTeleportClientScreenEffectT>();
	}

	public static TLoopTeleportClientPlayEffectUnion FromILoopTeleportClientScreenEffect(ILoopTeleportClientScreenEffectT _iloopteleportclientscreeneffect)
	{
		return new TLoopTeleportClientPlayEffectUnion
		{
			Type = TLoopTeleportClientPlayEffect.ILoopTeleportClientScreenEffect,
			Value = _iloopteleportclientscreeneffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLoopTeleportClientPlayEffectUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLoopTeleportClientPlayEffect.ILoopTeleportClientMpcEffect => ILoopTeleportClientMpcEffect.Pack(builder, _o.AsILoopTeleportClientMpcEffect()).Value, 
			TLoopTeleportClientPlayEffect.ILoopTeleportClientScreenEffect => ILoopTeleportClientScreenEffect.Pack(builder, _o.AsILoopTeleportClientScreenEffect()).Value, 
			_ => 0, 
		};
	}
}

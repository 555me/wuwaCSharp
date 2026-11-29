using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ILoopTeleportClientPlayEffectBase_UnionUnion
{
	public ILoopTeleportClientPlayEffectBase_Union Type { get; set; }

	public object Value { get; set; }

	public ILoopTeleportClientPlayEffectBase_UnionUnion()
	{
		Type = ILoopTeleportClientPlayEffectBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILoopTeleportClientPlayEffectBaseT AsILoopTeleportClientPlayEffectBase()
	{
		return As<ILoopTeleportClientPlayEffectBaseT>();
	}

	public static ILoopTeleportClientPlayEffectBase_UnionUnion FromILoopTeleportClientPlayEffectBase(ILoopTeleportClientPlayEffectBaseT _iloopteleportclientplayeffectbase)
	{
		return new ILoopTeleportClientPlayEffectBase_UnionUnion
		{
			Type = ILoopTeleportClientPlayEffectBase_Union.ILoopTeleportClientPlayEffectBase,
			Value = _iloopteleportclientplayeffectbase
		};
	}

	public ILoopTeleportClientScreenEffectT AsILoopTeleportClientScreenEffect()
	{
		return As<ILoopTeleportClientScreenEffectT>();
	}

	public static ILoopTeleportClientPlayEffectBase_UnionUnion FromILoopTeleportClientScreenEffect(ILoopTeleportClientScreenEffectT _iloopteleportclientscreeneffect)
	{
		return new ILoopTeleportClientPlayEffectBase_UnionUnion
		{
			Type = ILoopTeleportClientPlayEffectBase_Union.ILoopTeleportClientScreenEffect,
			Value = _iloopteleportclientscreeneffect
		};
	}

	public ILoopTeleportClientMpcEffectT AsILoopTeleportClientMpcEffect()
	{
		return As<ILoopTeleportClientMpcEffectT>();
	}

	public static ILoopTeleportClientPlayEffectBase_UnionUnion FromILoopTeleportClientMpcEffect(ILoopTeleportClientMpcEffectT _iloopteleportclientmpceffect)
	{
		return new ILoopTeleportClientPlayEffectBase_UnionUnion
		{
			Type = ILoopTeleportClientPlayEffectBase_Union.ILoopTeleportClientMpcEffect,
			Value = _iloopteleportclientmpceffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILoopTeleportClientPlayEffectBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILoopTeleportClientPlayEffectBase_Union.ILoopTeleportClientPlayEffectBase => ILoopTeleportClientPlayEffectBase.Pack(builder, _o.AsILoopTeleportClientPlayEffectBase()).Value, 
			ILoopTeleportClientPlayEffectBase_Union.ILoopTeleportClientScreenEffect => ILoopTeleportClientScreenEffect.Pack(builder, _o.AsILoopTeleportClientScreenEffect()).Value, 
			ILoopTeleportClientPlayEffectBase_Union.ILoopTeleportClientMpcEffect => ILoopTeleportClientMpcEffect.Pack(builder, _o.AsILoopTeleportClientMpcEffect()).Value, 
			_ => 0, 
		};
	}
}

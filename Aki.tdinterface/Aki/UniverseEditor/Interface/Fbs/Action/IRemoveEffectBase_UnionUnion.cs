using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemoveEffectBase_UnionUnion
{
	public IRemoveEffectBase_Union Type { get; set; }

	public object Value { get; set; }

	public IRemoveEffectBase_UnionUnion()
	{
		Type = IRemoveEffectBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRemoveEffectBaseT AsIRemoveEffectBase()
	{
		return As<IRemoveEffectBaseT>();
	}

	public static IRemoveEffectBase_UnionUnion FromIRemoveEffectBase(IRemoveEffectBaseT _iremoveeffectbase)
	{
		return new IRemoveEffectBase_UnionUnion
		{
			Type = IRemoveEffectBase_Union.IRemoveEffectBase,
			Value = _iremoveeffectbase
		};
	}

	public IRemoveScreenEffectT AsIRemoveScreenEffect()
	{
		return As<IRemoveScreenEffectT>();
	}

	public static IRemoveEffectBase_UnionUnion FromIRemoveScreenEffect(IRemoveScreenEffectT _iremovescreeneffect)
	{
		return new IRemoveEffectBase_UnionUnion
		{
			Type = IRemoveEffectBase_Union.IRemoveScreenEffect,
			Value = _iremovescreeneffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRemoveEffectBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRemoveEffectBase_Union.IRemoveEffectBase => IRemoveEffectBase.Pack(builder, _o.AsIRemoveEffectBase()).Value, 
			IRemoveEffectBase_Union.IRemoveScreenEffect => IRemoveScreenEffect.Pack(builder, _o.AsIRemoveScreenEffect()).Value, 
			_ => 0, 
		};
	}
}

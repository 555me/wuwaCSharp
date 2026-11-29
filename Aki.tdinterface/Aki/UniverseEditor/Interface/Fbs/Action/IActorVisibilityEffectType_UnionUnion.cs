using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorVisibilityEffectType_UnionUnion
{
	public IActorVisibilityEffectType_Union Type { get; set; }

	public object Value { get; set; }

	public IActorVisibilityEffectType_UnionUnion()
	{
		Type = IActorVisibilityEffectType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActorVisibilityEffectTypeT AsIActorVisibilityEffectType()
	{
		return As<IActorVisibilityEffectTypeT>();
	}

	public static IActorVisibilityEffectType_UnionUnion FromIActorVisibilityEffectType(IActorVisibilityEffectTypeT _iactorvisibilityeffecttype)
	{
		return new IActorVisibilityEffectType_UnionUnion
		{
			Type = IActorVisibilityEffectType_Union.IActorVisibilityEffectType,
			Value = _iactorvisibilityeffecttype
		};
	}

	public IActorVisibilityEffectDefaultT AsIActorVisibilityEffectDefault()
	{
		return As<IActorVisibilityEffectDefaultT>();
	}

	public static IActorVisibilityEffectType_UnionUnion FromIActorVisibilityEffectDefault(IActorVisibilityEffectDefaultT _iactorvisibilityeffectdefault)
	{
		return new IActorVisibilityEffectType_UnionUnion
		{
			Type = IActorVisibilityEffectType_Union.IActorVisibilityEffectDefault,
			Value = _iactorvisibilityeffectdefault
		};
	}

	public static int Pack(FlatBufferBuilder builder, IActorVisibilityEffectType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IActorVisibilityEffectType_Union.IActorVisibilityEffectType => IActorVisibilityEffectType.Pack(builder, _o.AsIActorVisibilityEffectType()).Value, 
			IActorVisibilityEffectType_Union.IActorVisibilityEffectDefault => IActorVisibilityEffectDefault.Pack(builder, _o.AsIActorVisibilityEffectDefault()).Value, 
			_ => 0, 
		};
	}
}

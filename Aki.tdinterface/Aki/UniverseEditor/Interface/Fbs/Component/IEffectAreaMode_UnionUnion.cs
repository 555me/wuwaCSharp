using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEffectAreaMode_UnionUnion
{
	public IEffectAreaMode_Union Type { get; set; }

	public object Value { get; set; }

	public IEffectAreaMode_UnionUnion()
	{
		Type = IEffectAreaMode_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEffectAreaModeT AsIEffectAreaMode()
	{
		return As<IEffectAreaModeT>();
	}

	public static IEffectAreaMode_UnionUnion FromIEffectAreaMode(IEffectAreaModeT _ieffectareamode)
	{
		return new IEffectAreaMode_UnionUnion
		{
			Type = IEffectAreaMode_Union.IEffectAreaMode,
			Value = _ieffectareamode
		};
	}

	public IBuffAreaT AsIBuffArea()
	{
		return As<IBuffAreaT>();
	}

	public static IEffectAreaMode_UnionUnion FromIBuffArea(IBuffAreaT _ibuffarea)
	{
		return new IEffectAreaMode_UnionUnion
		{
			Type = IEffectAreaMode_Union.IBuffArea,
			Value = _ibuffarea
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEffectAreaMode_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEffectAreaMode_Union.IEffectAreaMode => IEffectAreaMode.Pack(builder, _o.AsIEffectAreaMode()).Value, 
			IEffectAreaMode_Union.IBuffArea => IBuffArea.Pack(builder, _o.AsIBuffArea()).Value, 
			_ => 0, 
		};
	}
}

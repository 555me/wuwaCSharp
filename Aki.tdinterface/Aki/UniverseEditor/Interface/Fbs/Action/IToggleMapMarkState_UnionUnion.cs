using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleMapMarkState_UnionUnion
{
	public IToggleMapMarkState_Union Type { get; set; }

	public object Value { get; set; }

	public IToggleMapMarkState_UnionUnion()
	{
		Type = IToggleMapMarkState_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IToggleMapMarkStateT AsIToggleMapMarkState()
	{
		return As<IToggleMapMarkStateT>();
	}

	public static IToggleMapMarkState_UnionUnion FromIToggleMapMarkState(IToggleMapMarkStateT _itogglemapmarkstate)
	{
		return new IToggleMapMarkState_UnionUnion
		{
			Type = IToggleMapMarkState_Union.IToggleMapMarkState,
			Value = _itogglemapmarkstate
		};
	}

	public IShowMapMarkT AsIShowMapMark()
	{
		return As<IShowMapMarkT>();
	}

	public static IToggleMapMarkState_UnionUnion FromIShowMapMark(IShowMapMarkT _ishowmapmark)
	{
		return new IToggleMapMarkState_UnionUnion
		{
			Type = IToggleMapMarkState_Union.IShowMapMark,
			Value = _ishowmapmark
		};
	}

	public IHideMapMarkT AsIHideMapMark()
	{
		return As<IHideMapMarkT>();
	}

	public static IToggleMapMarkState_UnionUnion FromIHideMapMark(IHideMapMarkT _ihidemapmark)
	{
		return new IToggleMapMarkState_UnionUnion
		{
			Type = IToggleMapMarkState_Union.IHideMapMark,
			Value = _ihidemapmark
		};
	}

	public IDisableMapMarkT AsIDisableMapMark()
	{
		return As<IDisableMapMarkT>();
	}

	public static IToggleMapMarkState_UnionUnion FromIDisableMapMark(IDisableMapMarkT _idisablemapmark)
	{
		return new IToggleMapMarkState_UnionUnion
		{
			Type = IToggleMapMarkState_Union.IDisableMapMark,
			Value = _idisablemapmark
		};
	}

	public static int Pack(FlatBufferBuilder builder, IToggleMapMarkState_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IToggleMapMarkState_Union.IToggleMapMarkState => IToggleMapMarkState.Pack(builder, _o.AsIToggleMapMarkState()).Value, 
			IToggleMapMarkState_Union.IShowMapMark => IShowMapMark.Pack(builder, _o.AsIShowMapMark()).Value, 
			IToggleMapMarkState_Union.IHideMapMark => IHideMapMark.Pack(builder, _o.AsIHideMapMark()).Value, 
			IToggleMapMarkState_Union.IDisableMapMark => IDisableMapMark.Pack(builder, _o.AsIDisableMapMark()).Value, 
			_ => 0, 
		};
	}
}

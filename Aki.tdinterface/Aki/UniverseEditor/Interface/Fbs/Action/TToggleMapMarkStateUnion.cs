using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TToggleMapMarkStateUnion
{
	public TToggleMapMarkState Type { get; set; }

	public object Value { get; set; }

	public TToggleMapMarkStateUnion()
	{
		Type = TToggleMapMarkState.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDisableMapMarkT AsIDisableMapMark()
	{
		return As<IDisableMapMarkT>();
	}

	public static TToggleMapMarkStateUnion FromIDisableMapMark(IDisableMapMarkT _idisablemapmark)
	{
		return new TToggleMapMarkStateUnion
		{
			Type = TToggleMapMarkState.IDisableMapMark,
			Value = _idisablemapmark
		};
	}

	public IHideMapMarkT AsIHideMapMark()
	{
		return As<IHideMapMarkT>();
	}

	public static TToggleMapMarkStateUnion FromIHideMapMark(IHideMapMarkT _ihidemapmark)
	{
		return new TToggleMapMarkStateUnion
		{
			Type = TToggleMapMarkState.IHideMapMark,
			Value = _ihidemapmark
		};
	}

	public IShowMapMarkT AsIShowMapMark()
	{
		return As<IShowMapMarkT>();
	}

	public static TToggleMapMarkStateUnion FromIShowMapMark(IShowMapMarkT _ishowmapmark)
	{
		return new TToggleMapMarkStateUnion
		{
			Type = TToggleMapMarkState.IShowMapMark,
			Value = _ishowmapmark
		};
	}

	public static int Pack(FlatBufferBuilder builder, TToggleMapMarkStateUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TToggleMapMarkState.IDisableMapMark => IDisableMapMark.Pack(builder, _o.AsIDisableMapMark()).Value, 
			TToggleMapMarkState.IHideMapMark => IHideMapMark.Pack(builder, _o.AsIHideMapMark()).Value, 
			TToggleMapMarkState.IShowMapMark => IShowMapMark.Pack(builder, _o.AsIShowMapMark()).Value, 
			_ => 0, 
		};
	}
}

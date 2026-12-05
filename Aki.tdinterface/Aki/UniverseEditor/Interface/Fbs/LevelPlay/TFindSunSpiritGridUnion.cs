using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TFindSunSpiritGridUnion
{
	public TFindSunSpiritGrid Type { get; set; }

	public object Value { get; set; }

	public TFindSunSpiritGridUnion()
	{
		Type = TFindSunSpiritGrid.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFindSunSpiritGridBeginFloorT AsIFindSunSpiritGridBeginFloor()
	{
		return As<IFindSunSpiritGridBeginFloorT>();
	}

	public static TFindSunSpiritGridUnion FromIFindSunSpiritGridBeginFloor(IFindSunSpiritGridBeginFloorT _ifindsunspiritgridbeginfloor)
	{
		return new TFindSunSpiritGridUnion
		{
			Type = TFindSunSpiritGrid.IFindSunSpiritGridBeginFloor,
			Value = _ifindsunspiritgridbeginfloor
		};
	}

	public IFindSunSpiritGridEmptyT AsIFindSunSpiritGridEmpty()
	{
		return As<IFindSunSpiritGridEmptyT>();
	}

	public static TFindSunSpiritGridUnion FromIFindSunSpiritGridEmpty(IFindSunSpiritGridEmptyT _ifindsunspiritgridempty)
	{
		return new TFindSunSpiritGridUnion
		{
			Type = TFindSunSpiritGrid.IFindSunSpiritGridEmpty,
			Value = _ifindsunspiritgridempty
		};
	}

	public IFindSunSpiritGridEndFloorT AsIFindSunSpiritGridEndFloor()
	{
		return As<IFindSunSpiritGridEndFloorT>();
	}

	public static TFindSunSpiritGridUnion FromIFindSunSpiritGridEndFloor(IFindSunSpiritGridEndFloorT _ifindsunspiritgridendfloor)
	{
		return new TFindSunSpiritGridUnion
		{
			Type = TFindSunSpiritGrid.IFindSunSpiritGridEndFloor,
			Value = _ifindsunspiritgridendfloor
		};
	}

	public IFindSunSpiritGridMutableFloorT AsIFindSunSpiritGridMutableFloor()
	{
		return As<IFindSunSpiritGridMutableFloorT>();
	}

	public static TFindSunSpiritGridUnion FromIFindSunSpiritGridMutableFloor(IFindSunSpiritGridMutableFloorT _ifindsunspiritgridmutablefloor)
	{
		return new TFindSunSpiritGridUnion
		{
			Type = TFindSunSpiritGrid.IFindSunSpiritGridMutableFloor,
			Value = _ifindsunspiritgridmutablefloor
		};
	}

	public IFindSunSpiritGridNormalFloorT AsIFindSunSpiritGridNormalFloor()
	{
		return As<IFindSunSpiritGridNormalFloorT>();
	}

	public static TFindSunSpiritGridUnion FromIFindSunSpiritGridNormalFloor(IFindSunSpiritGridNormalFloorT _ifindsunspiritgridnormalfloor)
	{
		return new TFindSunSpiritGridUnion
		{
			Type = TFindSunSpiritGrid.IFindSunSpiritGridNormalFloor,
			Value = _ifindsunspiritgridnormalfloor
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFindSunSpiritGridUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFindSunSpiritGrid.IFindSunSpiritGridBeginFloor => IFindSunSpiritGridBeginFloor.Pack(builder, _o.AsIFindSunSpiritGridBeginFloor()).Value, 
			TFindSunSpiritGrid.IFindSunSpiritGridEmpty => IFindSunSpiritGridEmpty.Pack(builder, _o.AsIFindSunSpiritGridEmpty()).Value, 
			TFindSunSpiritGrid.IFindSunSpiritGridEndFloor => IFindSunSpiritGridEndFloor.Pack(builder, _o.AsIFindSunSpiritGridEndFloor()).Value, 
			TFindSunSpiritGrid.IFindSunSpiritGridMutableFloor => IFindSunSpiritGridMutableFloor.Pack(builder, _o.AsIFindSunSpiritGridMutableFloor()).Value, 
			TFindSunSpiritGrid.IFindSunSpiritGridNormalFloor => IFindSunSpiritGridNormalFloor.Pack(builder, _o.AsIFindSunSpiritGridNormalFloor()).Value, 
			_ => 0, 
		};
	}
}

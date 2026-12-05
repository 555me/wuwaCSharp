using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IFindSunSpiritGridBase_UnionUnion
{
	public IFindSunSpiritGridBase_Union Type { get; set; }

	public object Value { get; set; }

	public IFindSunSpiritGridBase_UnionUnion()
	{
		Type = IFindSunSpiritGridBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFindSunSpiritGridBaseT AsIFindSunSpiritGridBase()
	{
		return As<IFindSunSpiritGridBaseT>();
	}

	public static IFindSunSpiritGridBase_UnionUnion FromIFindSunSpiritGridBase(IFindSunSpiritGridBaseT _ifindsunspiritgridbase)
	{
		return new IFindSunSpiritGridBase_UnionUnion
		{
			Type = IFindSunSpiritGridBase_Union.IFindSunSpiritGridBase,
			Value = _ifindsunspiritgridbase
		};
	}

	public IFindSunSpiritGridEmptyT AsIFindSunSpiritGridEmpty()
	{
		return As<IFindSunSpiritGridEmptyT>();
	}

	public static IFindSunSpiritGridBase_UnionUnion FromIFindSunSpiritGridEmpty(IFindSunSpiritGridEmptyT _ifindsunspiritgridempty)
	{
		return new IFindSunSpiritGridBase_UnionUnion
		{
			Type = IFindSunSpiritGridBase_Union.IFindSunSpiritGridEmpty,
			Value = _ifindsunspiritgridempty
		};
	}

	public IFindSunSpiritGridNormalFloorT AsIFindSunSpiritGridNormalFloor()
	{
		return As<IFindSunSpiritGridNormalFloorT>();
	}

	public static IFindSunSpiritGridBase_UnionUnion FromIFindSunSpiritGridNormalFloor(IFindSunSpiritGridNormalFloorT _ifindsunspiritgridnormalfloor)
	{
		return new IFindSunSpiritGridBase_UnionUnion
		{
			Type = IFindSunSpiritGridBase_Union.IFindSunSpiritGridNormalFloor,
			Value = _ifindsunspiritgridnormalfloor
		};
	}

	public IFindSunSpiritGridMutableFloorT AsIFindSunSpiritGridMutableFloor()
	{
		return As<IFindSunSpiritGridMutableFloorT>();
	}

	public static IFindSunSpiritGridBase_UnionUnion FromIFindSunSpiritGridMutableFloor(IFindSunSpiritGridMutableFloorT _ifindsunspiritgridmutablefloor)
	{
		return new IFindSunSpiritGridBase_UnionUnion
		{
			Type = IFindSunSpiritGridBase_Union.IFindSunSpiritGridMutableFloor,
			Value = _ifindsunspiritgridmutablefloor
		};
	}

	public IFindSunSpiritGridBeginFloorT AsIFindSunSpiritGridBeginFloor()
	{
		return As<IFindSunSpiritGridBeginFloorT>();
	}

	public static IFindSunSpiritGridBase_UnionUnion FromIFindSunSpiritGridBeginFloor(IFindSunSpiritGridBeginFloorT _ifindsunspiritgridbeginfloor)
	{
		return new IFindSunSpiritGridBase_UnionUnion
		{
			Type = IFindSunSpiritGridBase_Union.IFindSunSpiritGridBeginFloor,
			Value = _ifindsunspiritgridbeginfloor
		};
	}

	public IFindSunSpiritGridEndFloorT AsIFindSunSpiritGridEndFloor()
	{
		return As<IFindSunSpiritGridEndFloorT>();
	}

	public static IFindSunSpiritGridBase_UnionUnion FromIFindSunSpiritGridEndFloor(IFindSunSpiritGridEndFloorT _ifindsunspiritgridendfloor)
	{
		return new IFindSunSpiritGridBase_UnionUnion
		{
			Type = IFindSunSpiritGridBase_Union.IFindSunSpiritGridEndFloor,
			Value = _ifindsunspiritgridendfloor
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFindSunSpiritGridBase_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFindSunSpiritGridBase_Union.IFindSunSpiritGridBase => IFindSunSpiritGridBase.Pack(builder, _o.AsIFindSunSpiritGridBase()).Value, 
			IFindSunSpiritGridBase_Union.IFindSunSpiritGridEmpty => IFindSunSpiritGridEmpty.Pack(builder, _o.AsIFindSunSpiritGridEmpty()).Value, 
			IFindSunSpiritGridBase_Union.IFindSunSpiritGridNormalFloor => IFindSunSpiritGridNormalFloor.Pack(builder, _o.AsIFindSunSpiritGridNormalFloor()).Value, 
			IFindSunSpiritGridBase_Union.IFindSunSpiritGridMutableFloor => IFindSunSpiritGridMutableFloor.Pack(builder, _o.AsIFindSunSpiritGridMutableFloor()).Value, 
			IFindSunSpiritGridBase_Union.IFindSunSpiritGridBeginFloor => IFindSunSpiritGridBeginFloor.Pack(builder, _o.AsIFindSunSpiritGridBeginFloor()).Value, 
			IFindSunSpiritGridBase_Union.IFindSunSpiritGridEndFloor => IFindSunSpiritGridEndFloor.Pack(builder, _o.AsIFindSunSpiritGridEndFloor()).Value, 
			_ => 0, 
		};
	}
}

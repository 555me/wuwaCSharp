using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckJigsawType_UnionUnion
{
	public ICheckJigsawType_Union Type { get; set; }

	public object Value { get; set; }

	public ICheckJigsawType_UnionUnion()
	{
		Type = ICheckJigsawType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckJigsawTypeT AsICheckJigsawType()
	{
		return As<ICheckJigsawTypeT>();
	}

	public static ICheckJigsawType_UnionUnion FromICheckJigsawType(ICheckJigsawTypeT _icheckjigsawtype)
	{
		return new ICheckJigsawType_UnionUnion
		{
			Type = ICheckJigsawType_Union.ICheckJigsawType,
			Value = _icheckjigsawtype
		};
	}

	public ICheckJigsawItemPlaceIndexT AsICheckJigsawItemPlaceIndex()
	{
		return As<ICheckJigsawItemPlaceIndexT>();
	}

	public static ICheckJigsawType_UnionUnion FromICheckJigsawItemPlaceIndex(ICheckJigsawItemPlaceIndexT _icheckjigsawitemplaceindex)
	{
		return new ICheckJigsawType_UnionUnion
		{
			Type = ICheckJigsawType_Union.ICheckJigsawItemPlaceIndex,
			Value = _icheckjigsawitemplaceindex
		};
	}

	public ICheckJigsawItemMoveT AsICheckJigsawItemMove()
	{
		return As<ICheckJigsawItemMoveT>();
	}

	public static ICheckJigsawType_UnionUnion FromICheckJigsawItemMove(ICheckJigsawItemMoveT _icheckjigsawitemmove)
	{
		return new ICheckJigsawType_UnionUnion
		{
			Type = ICheckJigsawType_Union.ICheckJigsawItemMove,
			Value = _icheckjigsawitemmove
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICheckJigsawType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICheckJigsawType_Union.ICheckJigsawType => ICheckJigsawType.Pack(builder, _o.AsICheckJigsawType()).Value, 
			ICheckJigsawType_Union.ICheckJigsawItemPlaceIndex => ICheckJigsawItemPlaceIndex.Pack(builder, _o.AsICheckJigsawItemPlaceIndex()).Value, 
			ICheckJigsawType_Union.ICheckJigsawItemMove => ICheckJigsawItemMove.Pack(builder, _o.AsICheckJigsawItemMove()).Value, 
			_ => 0, 
		};
	}
}

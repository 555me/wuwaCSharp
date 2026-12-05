using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TCheckJigsawInfoUnion
{
	public TCheckJigsawInfo Type { get; set; }

	public object Value { get; set; }

	public TCheckJigsawInfoUnion()
	{
		Type = TCheckJigsawInfo.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckJigsawItemMoveT AsICheckJigsawItemMove()
	{
		return As<ICheckJigsawItemMoveT>();
	}

	public static TCheckJigsawInfoUnion FromICheckJigsawItemMove(ICheckJigsawItemMoveT _icheckjigsawitemmove)
	{
		return new TCheckJigsawInfoUnion
		{
			Type = TCheckJigsawInfo.ICheckJigsawItemMove,
			Value = _icheckjigsawitemmove
		};
	}

	public ICheckJigsawItemPlaceIndexT AsICheckJigsawItemPlaceIndex()
	{
		return As<ICheckJigsawItemPlaceIndexT>();
	}

	public static TCheckJigsawInfoUnion FromICheckJigsawItemPlaceIndex(ICheckJigsawItemPlaceIndexT _icheckjigsawitemplaceindex)
	{
		return new TCheckJigsawInfoUnion
		{
			Type = TCheckJigsawInfo.ICheckJigsawItemPlaceIndex,
			Value = _icheckjigsawitemplaceindex
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCheckJigsawInfoUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCheckJigsawInfo.ICheckJigsawItemMove => ICheckJigsawItemMove.Pack(builder, _o.AsICheckJigsawItemMove()).Value, 
			TCheckJigsawInfo.ICheckJigsawItemPlaceIndex => ICheckJigsawItemPlaceIndex.Pack(builder, _o.AsICheckJigsawItemPlaceIndex()).Value, 
			_ => 0, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class THandBookProgressOptionUnion
{
	public THandBookProgressOption Type { get; set; }

	public object Value { get; set; }

	public THandBookProgressOptionUnion()
	{
		Type = THandBookProgressOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHandBookGrantEmojiOptionT AsIHandBookGrantEmojiOption()
	{
		return As<IHandBookGrantEmojiOptionT>();
	}

	public static THandBookProgressOptionUnion FromIHandBookGrantEmojiOption(IHandBookGrantEmojiOptionT _ihandbookgrantemojioption)
	{
		return new THandBookProgressOptionUnion
		{
			Type = THandBookProgressOption.IHandBookGrantEmojiOption,
			Value = _ihandbookgrantemojioption
		};
	}

	public IHandBookRollbackEmojiOptionT AsIHandBookRollbackEmojiOption()
	{
		return As<IHandBookRollbackEmojiOptionT>();
	}

	public static THandBookProgressOptionUnion FromIHandBookRollbackEmojiOption(IHandBookRollbackEmojiOptionT _ihandbookrollbackemojioption)
	{
		return new THandBookProgressOptionUnion
		{
			Type = THandBookProgressOption.IHandBookRollbackEmojiOption,
			Value = _ihandbookrollbackemojioption
		};
	}

	public static int Pack(FlatBufferBuilder builder, THandBookProgressOptionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			THandBookProgressOption.IHandBookGrantEmojiOption => IHandBookGrantEmojiOption.Pack(builder, _o.AsIHandBookGrantEmojiOption()).Value, 
			THandBookProgressOption.IHandBookRollbackEmojiOption => IHandBookRollbackEmojiOption.Pack(builder, _o.AsIHandBookRollbackEmojiOption()).Value, 
			_ => 0, 
		};
	}
}

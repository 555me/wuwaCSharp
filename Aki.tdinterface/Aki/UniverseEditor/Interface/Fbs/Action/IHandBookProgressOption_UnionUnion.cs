using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHandBookProgressOption_UnionUnion
{
	public IHandBookProgressOption_Union Type { get; set; }

	public object Value { get; set; }

	public IHandBookProgressOption_UnionUnion()
	{
		Type = IHandBookProgressOption_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHandBookProgressOptionT AsIHandBookProgressOption()
	{
		return As<IHandBookProgressOptionT>();
	}

	public static IHandBookProgressOption_UnionUnion FromIHandBookProgressOption(IHandBookProgressOptionT _ihandbookprogressoption)
	{
		return new IHandBookProgressOption_UnionUnion
		{
			Type = IHandBookProgressOption_Union.IHandBookProgressOption,
			Value = _ihandbookprogressoption
		};
	}

	public IHandBookGrantEmojiOptionT AsIHandBookGrantEmojiOption()
	{
		return As<IHandBookGrantEmojiOptionT>();
	}

	public static IHandBookProgressOption_UnionUnion FromIHandBookGrantEmojiOption(IHandBookGrantEmojiOptionT _ihandbookgrantemojioption)
	{
		return new IHandBookProgressOption_UnionUnion
		{
			Type = IHandBookProgressOption_Union.IHandBookGrantEmojiOption,
			Value = _ihandbookgrantemojioption
		};
	}

	public IHandBookRollbackEmojiOptionT AsIHandBookRollbackEmojiOption()
	{
		return As<IHandBookRollbackEmojiOptionT>();
	}

	public static IHandBookProgressOption_UnionUnion FromIHandBookRollbackEmojiOption(IHandBookRollbackEmojiOptionT _ihandbookrollbackemojioption)
	{
		return new IHandBookProgressOption_UnionUnion
		{
			Type = IHandBookProgressOption_Union.IHandBookRollbackEmojiOption,
			Value = _ihandbookrollbackemojioption
		};
	}

	public static int Pack(FlatBufferBuilder builder, IHandBookProgressOption_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IHandBookProgressOption_Union.IHandBookProgressOption => IHandBookProgressOption.Pack(builder, _o.AsIHandBookProgressOption()).Value, 
			IHandBookProgressOption_Union.IHandBookGrantEmojiOption => IHandBookGrantEmojiOption.Pack(builder, _o.AsIHandBookGrantEmojiOption()).Value, 
			IHandBookProgressOption_Union.IHandBookRollbackEmojiOption => IHandBookRollbackEmojiOption.Pack(builder, _o.AsIHandBookRollbackEmojiOption()).Value, 
			_ => 0, 
		};
	}
}

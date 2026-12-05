using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IInformationBoardType_UnionUnion
{
	public IInformationBoardType_Union Type { get; set; }

	public object Value { get; set; }

	public IInformationBoardType_UnionUnion()
	{
		Type = IInformationBoardType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInformationBoardTypeT AsIInformationBoardType()
	{
		return As<IInformationBoardTypeT>();
	}

	public static IInformationBoardType_UnionUnion FromIInformationBoardType(IInformationBoardTypeT _iinformationboardtype)
	{
		return new IInformationBoardType_UnionUnion
		{
			Type = IInformationBoardType_Union.IInformationBoardType,
			Value = _iinformationboardtype
		};
	}

	public IDangoAbyssInformationBoardT AsIDangoAbyssInformationBoard()
	{
		return As<IDangoAbyssInformationBoardT>();
	}

	public static IInformationBoardType_UnionUnion FromIDangoAbyssInformationBoard(IDangoAbyssInformationBoardT _idangoabyssinformationboard)
	{
		return new IInformationBoardType_UnionUnion
		{
			Type = IInformationBoardType_Union.IDangoAbyssInformationBoard,
			Value = _idangoabyssinformationboard
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInformationBoardType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInformationBoardType_Union.IInformationBoardType => IInformationBoardType.Pack(builder, _o.AsIInformationBoardType()).Value, 
			IInformationBoardType_Union.IDangoAbyssInformationBoard => IDangoAbyssInformationBoard.Pack(builder, _o.AsIDangoAbyssInformationBoard()).Value, 
			_ => 0, 
		};
	}
}

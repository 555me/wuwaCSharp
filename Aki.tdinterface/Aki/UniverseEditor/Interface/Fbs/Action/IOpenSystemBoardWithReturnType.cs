using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenSystemBoardWithReturnType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemType.Shop;
			}
			return (ESystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOpenSystemBoardWithReturnType GetRootAsIOpenSystemBoardWithReturnType(ByteBuffer _bb)
	{
		return GetRootAsIOpenSystemBoardWithReturnType(_bb, default);
	}

	public static IOpenSystemBoardWithReturnType GetRootAsIOpenSystemBoardWithReturnType(ByteBuffer _bb, IOpenSystemBoardWithReturnType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenSystemBoardWithReturnType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOpenSystemBoardWithReturnType> CreateIOpenSystemBoardWithReturnType(FlatBufferBuilder builder, ESystemType Type = ESystemType.Shop)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIOpenSystemBoardWithReturnType(builder);
	}

	public static void StartIOpenSystemBoardWithReturnType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IOpenSystemBoardWithReturnType> EndIOpenSystemBoardWithReturnType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenSystemBoardWithReturnType>(builder.EndTable());
	}

	public IOpenSystemBoardWithReturnTypeT UnPack()
	{
		IOpenSystemBoardWithReturnTypeT openSystemBoardWithReturnTypeT = new IOpenSystemBoardWithReturnTypeT();
		UnPackTo(openSystemBoardWithReturnTypeT);
		return openSystemBoardWithReturnTypeT;
	}

	public void UnPackTo(IOpenSystemBoardWithReturnTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IOpenSystemBoardWithReturnType> Pack(FlatBufferBuilder builder, IOpenSystemBoardWithReturnTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOpenSystemBoardWithReturnType(builder, _o.Type);
	}
}

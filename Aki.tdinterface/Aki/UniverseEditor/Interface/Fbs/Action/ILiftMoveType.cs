using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiftMoveType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiftMoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiftMoveType.Default;
			}
			return (ELiftMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiftMoveType GetRootAsILiftMoveType(ByteBuffer _bb)
	{
		return GetRootAsILiftMoveType(_bb, default);
	}

	public static ILiftMoveType GetRootAsILiftMoveType(ByteBuffer _bb, ILiftMoveType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiftMoveType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiftMoveType> CreateILiftMoveType(FlatBufferBuilder builder, ELiftMoveType Type = ELiftMoveType.Default)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILiftMoveType(builder);
	}

	public static void StartILiftMoveType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELiftMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILiftMoveType> EndILiftMoveType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiftMoveType>(builder.EndTable());
	}

	public ILiftMoveTypeT UnPack()
	{
		ILiftMoveTypeT liftMoveTypeT = new ILiftMoveTypeT();
		UnPackTo(liftMoveTypeT);
		return liftMoveTypeT;
	}

	public void UnPackTo(ILiftMoveTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILiftMoveType> Pack(FlatBufferBuilder builder, ILiftMoveTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiftMoveType(builder, _o.Type);
	}
}

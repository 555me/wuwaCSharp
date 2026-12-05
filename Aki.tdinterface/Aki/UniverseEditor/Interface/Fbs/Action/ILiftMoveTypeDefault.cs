using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiftMoveTypeDefault : IFlatbufferObject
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

	public static ILiftMoveTypeDefault GetRootAsILiftMoveTypeDefault(ByteBuffer _bb)
	{
		return GetRootAsILiftMoveTypeDefault(_bb, default);
	}

	public static ILiftMoveTypeDefault GetRootAsILiftMoveTypeDefault(ByteBuffer _bb, ILiftMoveTypeDefault obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiftMoveTypeDefault __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiftMoveTypeDefault> CreateILiftMoveTypeDefault(FlatBufferBuilder builder, ELiftMoveType Type = ELiftMoveType.Default)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILiftMoveTypeDefault(builder);
	}

	public static void StartILiftMoveTypeDefault(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELiftMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILiftMoveTypeDefault> EndILiftMoveTypeDefault(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiftMoveTypeDefault>(builder.EndTable());
	}

	public ILiftMoveTypeDefaultT UnPack()
	{
		ILiftMoveTypeDefaultT liftMoveTypeDefaultT = new ILiftMoveTypeDefaultT();
		UnPackTo(liftMoveTypeDefaultT);
		return liftMoveTypeDefaultT;
	}

	public void UnPackTo(ILiftMoveTypeDefaultT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILiftMoveTypeDefault> Pack(FlatBufferBuilder builder, ILiftMoveTypeDefaultT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiftMoveTypeDefault(builder, _o.Type);
	}
}

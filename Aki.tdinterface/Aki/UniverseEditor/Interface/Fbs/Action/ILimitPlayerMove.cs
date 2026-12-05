using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILimitPlayerMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELimitPlayOperation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELimitPlayOperation.AllowCamera;
			}
			return (ELimitPlayOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsOnlyForward
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILimitPlayerMove GetRootAsILimitPlayerMove(ByteBuffer _bb)
	{
		return GetRootAsILimitPlayerMove(_bb, default);
	}

	public static ILimitPlayerMove GetRootAsILimitPlayerMove(ByteBuffer _bb, ILimitPlayerMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILimitPlayerMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILimitPlayerMove> CreateILimitPlayerMove(FlatBufferBuilder builder, ELimitPlayOperation Type = ELimitPlayOperation.AllowCamera, bool IsOnlyForward = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddIsOnlyForward(builder, IsOnlyForward);
		AddType(builder, Type);
		return EndILimitPlayerMove(builder);
	}

	public static void StartILimitPlayerMove(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ELimitPlayOperation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsOnlyForward(FlatBufferBuilder builder, bool isOnlyForward)
	{
		builder.AddBool(1, isOnlyForward, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ILimitPlayerMove> EndILimitPlayerMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILimitPlayerMove>(builder.EndTable());
	}

	public ILimitPlayerMoveT UnPack()
	{
		ILimitPlayerMoveT limitPlayerMoveT = new ILimitPlayerMoveT();
		UnPackTo(limitPlayerMoveT);
		return limitPlayerMoveT;
	}

	public void UnPackTo(ILimitPlayerMoveT _o)
	{
		_o.Type = Type;
		_o.IsOnlyForward = IsOnlyForward;
		_o.NullMask = NullMask;
	}

	public static Offset<ILimitPlayerMove> Pack(FlatBufferBuilder builder, ILimitPlayerMoveT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILimitPlayerMove(builder, _o.Type, _o.IsOnlyForward, _o.NullMask);
	}
}

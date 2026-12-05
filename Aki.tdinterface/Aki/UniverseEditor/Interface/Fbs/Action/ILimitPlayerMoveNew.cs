using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILimitPlayerMoveNew : IFlatbufferObject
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

	public bool Forward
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

	public bool Back
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool Left
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool Right
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILimitPlayerMoveNew GetRootAsILimitPlayerMoveNew(ByteBuffer _bb)
	{
		return GetRootAsILimitPlayerMoveNew(_bb, default);
	}

	public static ILimitPlayerMoveNew GetRootAsILimitPlayerMoveNew(ByteBuffer _bb, ILimitPlayerMoveNew obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILimitPlayerMoveNew __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILimitPlayerMoveNew> CreateILimitPlayerMoveNew(FlatBufferBuilder builder, ELimitPlayOperation Type = ELimitPlayOperation.AllowCamera, bool Forward = false, bool Back = false, bool Left = false, bool Right = false)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddRight(builder, Right);
		AddLeft(builder, Left);
		AddBack(builder, Back);
		AddForward(builder, Forward);
		AddType(builder, Type);
		return EndILimitPlayerMoveNew(builder);
	}

	public static void StartILimitPlayerMoveNew(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ELimitPlayOperation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddForward(FlatBufferBuilder builder, bool forward)
	{
		builder.AddBool(1, forward, false);
	}

	public static void AddBack(FlatBufferBuilder builder, bool back)
	{
		builder.AddBool(2, back, false);
	}

	public static void AddLeft(FlatBufferBuilder builder, bool left)
	{
		builder.AddBool(3, left, false);
	}

	public static void AddRight(FlatBufferBuilder builder, bool right)
	{
		builder.AddBool(4, right, false);
	}

	public static Offset<ILimitPlayerMoveNew> EndILimitPlayerMoveNew(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILimitPlayerMoveNew>(builder.EndTable());
	}

	public ILimitPlayerMoveNewT UnPack()
	{
		ILimitPlayerMoveNewT limitPlayerMoveNewT = new ILimitPlayerMoveNewT();
		UnPackTo(limitPlayerMoveNewT);
		return limitPlayerMoveNewT;
	}

	public void UnPackTo(ILimitPlayerMoveNewT _o)
	{
		_o.Type = Type;
		_o.Forward = Forward;
		_o.Back = Back;
		_o.Left = Left;
		_o.Right = Right;
	}

	public static Offset<ILimitPlayerMoveNew> Pack(FlatBufferBuilder builder, ILimitPlayerMoveNewT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILimitPlayerMoveNew(builder, _o.Type, _o.Forward, _o.Back, _o.Left, _o.Right);
	}
}

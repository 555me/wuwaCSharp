using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlockItemLaserEmitter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERollBlockItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERollBlockItemType.BreakableObstacle;
			}
			return (ERollBlockItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ERollBlockLayType Direction
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ERollBlockLayType.Left;
			}
			return (ERollBlockLayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Length
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Height
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IRollBlockItemLaserEmitter GetRootAsIRollBlockItemLaserEmitter(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockItemLaserEmitter(_bb, default);
	}

	public static IRollBlockItemLaserEmitter GetRootAsIRollBlockItemLaserEmitter(ByteBuffer _bb, IRollBlockItemLaserEmitter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockItemLaserEmitter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRollBlockItemLaserEmitter> CreateIRollBlockItemLaserEmitter(FlatBufferBuilder builder, ERollBlockItemType Type = ERollBlockItemType.BreakableObstacle, ERollBlockLayType Direction = ERollBlockLayType.Left, int Length = 0, int Height = 0, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddHeight(builder, Height);
		AddLength(builder, Length);
		AddNullMask(builder, NullMask);
		AddDirection(builder, Direction);
		AddType(builder, Type);
		return EndIRollBlockItemLaserEmitter(builder);
	}

	public static void StartIRollBlockItemLaserEmitter(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ERollBlockItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDirection(FlatBufferBuilder builder, ERollBlockLayType direction)
	{
		builder.AddByte(1, (byte)direction, (byte)0);
	}

	public static void AddLength(FlatBufferBuilder builder, int length)
	{
		builder.AddInt(2, length, 0);
	}

	public static void AddHeight(FlatBufferBuilder builder, int height)
	{
		builder.AddInt(3, height, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IRollBlockItemLaserEmitter> EndIRollBlockItemLaserEmitter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockItemLaserEmitter>(builder.EndTable());
	}

	public IRollBlockItemLaserEmitterT UnPack()
	{
		IRollBlockItemLaserEmitterT rollBlockItemLaserEmitterT = new IRollBlockItemLaserEmitterT();
		UnPackTo(rollBlockItemLaserEmitterT);
		return rollBlockItemLaserEmitterT;
	}

	public void UnPackTo(IRollBlockItemLaserEmitterT _o)
	{
		_o.Type = Type;
		_o.Direction = Direction;
		_o.Length = Length;
		_o.Height = Height;
		_o.NullMask = NullMask;
	}

	public static Offset<IRollBlockItemLaserEmitter> Pack(FlatBufferBuilder builder, IRollBlockItemLaserEmitterT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRollBlockItemLaserEmitter(builder, _o.Type, _o.Direction, _o.Length, _o.Height, _o.NullMask);
	}
}

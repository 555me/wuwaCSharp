using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITetrisPlayModeEndless : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETetrisPlayMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETetrisPlayMode.Normal;
			}
			return (ETetrisPlayMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SpeedLevel
	{
		get
		{
			int num = __p.__offset(6);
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

	public static ITetrisPlayModeEndless GetRootAsITetrisPlayModeEndless(ByteBuffer _bb)
	{
		return GetRootAsITetrisPlayModeEndless(_bb, default);
	}

	public static ITetrisPlayModeEndless GetRootAsITetrisPlayModeEndless(ByteBuffer _bb, ITetrisPlayModeEndless obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITetrisPlayModeEndless __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITetrisPlayModeEndless> CreateITetrisPlayModeEndless(FlatBufferBuilder builder, ETetrisPlayMode Type = ETetrisPlayMode.Normal, int SpeedLevel = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSpeedLevel(builder, SpeedLevel);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndITetrisPlayModeEndless(builder);
	}

	public static void StartITetrisPlayModeEndless(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETetrisPlayMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpeedLevel(FlatBufferBuilder builder, int speedLevel)
	{
		builder.AddInt(1, speedLevel, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ITetrisPlayModeEndless> EndITetrisPlayModeEndless(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITetrisPlayModeEndless>(builder.EndTable());
	}

	public ITetrisPlayModeEndlessT UnPack()
	{
		ITetrisPlayModeEndlessT tetrisPlayModeEndlessT = new ITetrisPlayModeEndlessT();
		UnPackTo(tetrisPlayModeEndlessT);
		return tetrisPlayModeEndlessT;
	}

	public void UnPackTo(ITetrisPlayModeEndlessT _o)
	{
		_o.Type = Type;
		_o.SpeedLevel = SpeedLevel;
		_o.NullMask = NullMask;
	}

	public static Offset<ITetrisPlayModeEndless> Pack(FlatBufferBuilder builder, ITetrisPlayModeEndlessT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITetrisPlayModeEndless(builder, _o.Type, _o.SpeedLevel, _o.NullMask);
	}
}

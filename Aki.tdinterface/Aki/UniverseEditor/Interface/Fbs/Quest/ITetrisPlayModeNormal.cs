using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITetrisPlayModeNormal : IFlatbufferObject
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

	public int Time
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITetrisPlayModeNormal GetRootAsITetrisPlayModeNormal(ByteBuffer _bb)
	{
		return GetRootAsITetrisPlayModeNormal(_bb, default);
	}

	public static ITetrisPlayModeNormal GetRootAsITetrisPlayModeNormal(ByteBuffer _bb, ITetrisPlayModeNormal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITetrisPlayModeNormal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITetrisPlayModeNormal> CreateITetrisPlayModeNormal(FlatBufferBuilder builder, ETetrisPlayMode Type = ETetrisPlayMode.Normal, int Time = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTime(builder, Time);
		AddType(builder, Type);
		return EndITetrisPlayModeNormal(builder);
	}

	public static void StartITetrisPlayModeNormal(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETetrisPlayMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTime(FlatBufferBuilder builder, int time)
	{
		builder.AddInt(1, time, 0);
	}

	public static Offset<ITetrisPlayModeNormal> EndITetrisPlayModeNormal(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITetrisPlayModeNormal>(builder.EndTable());
	}

	public ITetrisPlayModeNormalT UnPack()
	{
		ITetrisPlayModeNormalT tetrisPlayModeNormalT = new ITetrisPlayModeNormalT();
		UnPackTo(tetrisPlayModeNormalT);
		return tetrisPlayModeNormalT;
	}

	public void UnPackTo(ITetrisPlayModeNormalT _o)
	{
		_o.Type = Type;
		_o.Time = Time;
	}

	public static Offset<ITetrisPlayModeNormal> Pack(FlatBufferBuilder builder, ITetrisPlayModeNormalT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITetrisPlayModeNormal(builder, _o.Type, _o.Time);
	}
}

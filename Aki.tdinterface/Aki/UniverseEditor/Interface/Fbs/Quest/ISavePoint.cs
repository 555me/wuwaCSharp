using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ISavePoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESaveConfig Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESaveConfig.SaveNew;
			}
			return (ESaveConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool RelinkRollback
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

	public IPositionRollbackConfig? PosRollbackCfg
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPositionRollbackConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ISavePoint GetRootAsISavePoint(ByteBuffer _bb)
	{
		return GetRootAsISavePoint(_bb, default);
	}

	public static ISavePoint GetRootAsISavePoint(ByteBuffer _bb, ISavePoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISavePoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISavePoint> CreateISavePoint(FlatBufferBuilder builder, ESaveConfig Type = ESaveConfig.SaveNew, bool RelinkRollback = false, Offset<IPositionRollbackConfig> PosRollbackCfgOffset = default(Offset<IPositionRollbackConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPosRollbackCfg(builder, PosRollbackCfgOffset);
		AddNullMask(builder, NullMask);
		AddRelinkRollback(builder, RelinkRollback);
		AddType(builder, Type);
		return EndISavePoint(builder);
	}

	public static void StartISavePoint(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ESaveConfig type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRelinkRollback(FlatBufferBuilder builder, bool relinkRollback)
	{
		builder.AddBool(1, relinkRollback, false);
	}

	public static void AddPosRollbackCfg(FlatBufferBuilder builder, Offset<IPositionRollbackConfig> posRollbackCfgOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, posRollbackCfgOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISavePoint> EndISavePoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISavePoint>(builder.EndTable());
	}

	public ISavePointT UnPack()
	{
		ISavePointT savePointT = new ISavePointT();
		UnPackTo(savePointT);
		return savePointT;
	}

	public void UnPackTo(ISavePointT _o)
	{
		_o.Type = Type;
		_o.RelinkRollback = RelinkRollback;
		_o.PosRollbackCfg = (PosRollbackCfg.HasValue ? PosRollbackCfg.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ISavePoint> Pack(FlatBufferBuilder builder, ISavePointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPositionRollbackConfig> posRollbackCfgOffset = ((_o.PosRollbackCfg == null) ? default(Offset<IPositionRollbackConfig>) : IPositionRollbackConfig.Pack(builder, _o.PosRollbackCfg));
		return CreateISavePoint(builder, _o.Type, _o.RelinkRollback, posRollbackCfgOffset, _o.NullMask);
	}
}

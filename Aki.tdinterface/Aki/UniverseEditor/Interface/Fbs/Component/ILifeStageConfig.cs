using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILifeStageConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float PerformDuration
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(6);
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

	public static ILifeStageConfig GetRootAsILifeStageConfig(ByteBuffer _bb)
	{
		return GetRootAsILifeStageConfig(_bb, default);
	}

	public static ILifeStageConfig GetRootAsILifeStageConfig(ByteBuffer _bb, ILifeStageConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILifeStageConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILifeStageConfig> CreateILifeStageConfig(FlatBufferBuilder builder, float PerformDuration = 0f, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPerformDuration(builder, PerformDuration);
		AddNullMask(builder, NullMask);
		return EndILifeStageConfig(builder);
	}

	public static void StartILifeStageConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPerformDuration(FlatBufferBuilder builder, float performDuration)
	{
		builder.AddFloat(0, performDuration, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<ILifeStageConfig> EndILifeStageConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILifeStageConfig>(builder.EndTable());
	}

	public ILifeStageConfigT UnPack()
	{
		ILifeStageConfigT lifeStageConfigT = new ILifeStageConfigT();
		UnPackTo(lifeStageConfigT);
		return lifeStageConfigT;
	}

	public void UnPackTo(ILifeStageConfigT _o)
	{
		_o.PerformDuration = PerformDuration;
		_o.NullMask = NullMask;
	}

	public static Offset<ILifeStageConfig> Pack(FlatBufferBuilder builder, ILifeStageConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILifeStageConfig(builder, _o.PerformDuration, _o.NullMask);
	}
}

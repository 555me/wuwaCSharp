using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILookAtPerformOverlapMontageConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float OverlapMontageLoopDuration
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

	public int OverlapMontageRepeatTimes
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

	public static ILookAtPerformOverlapMontageConfig GetRootAsILookAtPerformOverlapMontageConfig(ByteBuffer _bb)
	{
		return GetRootAsILookAtPerformOverlapMontageConfig(_bb, default);
	}

	public static ILookAtPerformOverlapMontageConfig GetRootAsILookAtPerformOverlapMontageConfig(ByteBuffer _bb, ILookAtPerformOverlapMontageConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILookAtPerformOverlapMontageConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILookAtPerformOverlapMontageConfig> CreateILookAtPerformOverlapMontageConfig(FlatBufferBuilder builder, float OverlapMontageLoopDuration = 0f, int OverlapMontageRepeatTimes = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddOverlapMontageRepeatTimes(builder, OverlapMontageRepeatTimes);
		AddOverlapMontageLoopDuration(builder, OverlapMontageLoopDuration);
		AddNullMask(builder, NullMask);
		return EndILookAtPerformOverlapMontageConfig(builder);
	}

	public static void StartILookAtPerformOverlapMontageConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddOverlapMontageLoopDuration(FlatBufferBuilder builder, float overlapMontageLoopDuration)
	{
		builder.AddFloat(0, overlapMontageLoopDuration, 0.0);
	}

	public static void AddOverlapMontageRepeatTimes(FlatBufferBuilder builder, int overlapMontageRepeatTimes)
	{
		builder.AddInt(1, overlapMontageRepeatTimes, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ILookAtPerformOverlapMontageConfig> EndILookAtPerformOverlapMontageConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILookAtPerformOverlapMontageConfig>(builder.EndTable());
	}

	public ILookAtPerformOverlapMontageConfigT UnPack()
	{
		ILookAtPerformOverlapMontageConfigT lookAtPerformOverlapMontageConfigT = new ILookAtPerformOverlapMontageConfigT();
		UnPackTo(lookAtPerformOverlapMontageConfigT);
		return lookAtPerformOverlapMontageConfigT;
	}

	public void UnPackTo(ILookAtPerformOverlapMontageConfigT _o)
	{
		_o.OverlapMontageLoopDuration = OverlapMontageLoopDuration;
		_o.OverlapMontageRepeatTimes = OverlapMontageRepeatTimes;
		_o.NullMask = NullMask;
	}

	public static Offset<ILookAtPerformOverlapMontageConfig> Pack(FlatBufferBuilder builder, ILookAtPerformOverlapMontageConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILookAtPerformOverlapMontageConfig(builder, _o.OverlapMontageLoopDuration, _o.OverlapMontageRepeatTimes, _o.NullMask);
	}
}

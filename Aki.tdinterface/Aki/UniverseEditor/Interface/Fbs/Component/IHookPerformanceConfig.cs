using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHookPerformanceConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public long HookEffectBuffId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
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

	public static IHookPerformanceConfig GetRootAsIHookPerformanceConfig(ByteBuffer _bb)
	{
		return GetRootAsIHookPerformanceConfig(_bb, default);
	}

	public static IHookPerformanceConfig GetRootAsIHookPerformanceConfig(ByteBuffer _bb, IHookPerformanceConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHookPerformanceConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHookPerformanceConfig> CreateIHookPerformanceConfig(FlatBufferBuilder builder, long HookEffectBuffId = 0L, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddHookEffectBuffId(builder, HookEffectBuffId);
		AddNullMask(builder, NullMask);
		return EndIHookPerformanceConfig(builder);
	}

	public static void StartIHookPerformanceConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddHookEffectBuffId(FlatBufferBuilder builder, long hookEffectBuffId)
	{
		builder.AddLong(0, hookEffectBuffId, 0L);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IHookPerformanceConfig> EndIHookPerformanceConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHookPerformanceConfig>(builder.EndTable());
	}

	public IHookPerformanceConfigT UnPack()
	{
		IHookPerformanceConfigT hookPerformanceConfigT = new IHookPerformanceConfigT();
		UnPackTo(hookPerformanceConfigT);
		return hookPerformanceConfigT;
	}

	public void UnPackTo(IHookPerformanceConfigT _o)
	{
		_o.HookEffectBuffId = HookEffectBuffId;
		_o.NullMask = NullMask;
	}

	public static Offset<IHookPerformanceConfig> Pack(FlatBufferBuilder builder, IHookPerformanceConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHookPerformanceConfig(builder, _o.HookEffectBuffId, _o.NullMask);
	}
}

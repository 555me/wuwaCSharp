using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.FixProcessor;

public struct IPerformanceModeSetting : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPerformanceMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPerformanceMode.High;
			}
			return (EPerformanceMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPerformanceModeSetting GetRootAsIPerformanceModeSetting(ByteBuffer _bb)
	{
		return GetRootAsIPerformanceModeSetting(_bb, default);
	}

	public static IPerformanceModeSetting GetRootAsIPerformanceModeSetting(ByteBuffer _bb, IPerformanceModeSetting obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformanceModeSetting __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPerformanceModeSetting> CreateIPerformanceModeSetting(FlatBufferBuilder builder, EPerformanceMode Type = EPerformanceMode.High)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPerformanceModeSetting(builder);
	}

	public static void StartIPerformanceModeSetting(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPerformanceMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPerformanceModeSetting> EndIPerformanceModeSetting(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPerformanceModeSetting>(builder.EndTable());
	}

	public IPerformanceModeSettingT UnPack()
	{
		IPerformanceModeSettingT performanceModeSettingT = new IPerformanceModeSettingT();
		UnPackTo(performanceModeSettingT);
		return performanceModeSettingT;
	}

	public void UnPackTo(IPerformanceModeSettingT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPerformanceModeSetting> Pack(FlatBufferBuilder builder, IPerformanceModeSettingT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPerformanceModeSetting(builder, _o.Type);
	}
}

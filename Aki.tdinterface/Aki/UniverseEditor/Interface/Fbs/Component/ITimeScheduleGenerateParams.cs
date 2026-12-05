using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimeScheduleGenerateParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETimeScheduleGenerateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETimeScheduleGenerateType.FixedIntervalRefresh;
			}
			return (ETimeScheduleGenerateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimeScheduleGenerateParams GetRootAsITimeScheduleGenerateParams(ByteBuffer _bb)
	{
		return GetRootAsITimeScheduleGenerateParams(_bb, default);
	}

	public static ITimeScheduleGenerateParams GetRootAsITimeScheduleGenerateParams(ByteBuffer _bb, ITimeScheduleGenerateParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeScheduleGenerateParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimeScheduleGenerateParams> CreateITimeScheduleGenerateParams(FlatBufferBuilder builder, ETimeScheduleGenerateType Type = ETimeScheduleGenerateType.FixedIntervalRefresh)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITimeScheduleGenerateParams(builder);
	}

	public static void StartITimeScheduleGenerateParams(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETimeScheduleGenerateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITimeScheduleGenerateParams> EndITimeScheduleGenerateParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeScheduleGenerateParams>(builder.EndTable());
	}

	public ITimeScheduleGenerateParamsT UnPack()
	{
		ITimeScheduleGenerateParamsT timeScheduleGenerateParamsT = new ITimeScheduleGenerateParamsT();
		UnPackTo(timeScheduleGenerateParamsT);
		return timeScheduleGenerateParamsT;
	}

	public void UnPackTo(ITimeScheduleGenerateParamsT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITimeScheduleGenerateParams> Pack(FlatBufferBuilder builder, ITimeScheduleGenerateParamsT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITimeScheduleGenerateParams(builder, _o.Type);
	}
}

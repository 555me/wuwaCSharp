using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimeScheduleRefreshPosition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETimeScheduleRefreshPositionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETimeScheduleRefreshPositionType.FixedPositions;
			}
			return (ETimeScheduleRefreshPositionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimeScheduleRefreshPosition GetRootAsITimeScheduleRefreshPosition(ByteBuffer _bb)
	{
		return GetRootAsITimeScheduleRefreshPosition(_bb, default);
	}

	public static ITimeScheduleRefreshPosition GetRootAsITimeScheduleRefreshPosition(ByteBuffer _bb, ITimeScheduleRefreshPosition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeScheduleRefreshPosition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimeScheduleRefreshPosition> CreateITimeScheduleRefreshPosition(FlatBufferBuilder builder, ETimeScheduleRefreshPositionType Type = ETimeScheduleRefreshPositionType.FixedPositions)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITimeScheduleRefreshPosition(builder);
	}

	public static void StartITimeScheduleRefreshPosition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETimeScheduleRefreshPositionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITimeScheduleRefreshPosition> EndITimeScheduleRefreshPosition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeScheduleRefreshPosition>(builder.EndTable());
	}

	public ITimeScheduleRefreshPositionT UnPack()
	{
		ITimeScheduleRefreshPositionT timeScheduleRefreshPositionT = new ITimeScheduleRefreshPositionT();
		UnPackTo(timeScheduleRefreshPositionT);
		return timeScheduleRefreshPositionT;
	}

	public void UnPackTo(ITimeScheduleRefreshPositionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITimeScheduleRefreshPosition> Pack(FlatBufferBuilder builder, ITimeScheduleRefreshPositionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITimeScheduleRefreshPosition(builder, _o.Type);
	}
}

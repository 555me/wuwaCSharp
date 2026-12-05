using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimeScheduleFixedIntervalRefresh : IFlatbufferObject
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

	public ITimeScheduleRefreshInterval? RefreshInterval
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITimeScheduleRefreshInterval).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int RefreshCount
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

	public ITimeScheduleFixedPositions? RefreshPosition
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ITimeScheduleFixedPositions).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimeScheduleFixedIntervalRefresh GetRootAsITimeScheduleFixedIntervalRefresh(ByteBuffer _bb)
	{
		return GetRootAsITimeScheduleFixedIntervalRefresh(_bb, default);
	}

	public static ITimeScheduleFixedIntervalRefresh GetRootAsITimeScheduleFixedIntervalRefresh(ByteBuffer _bb, ITimeScheduleFixedIntervalRefresh obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeScheduleFixedIntervalRefresh __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimeScheduleFixedIntervalRefresh> CreateITimeScheduleFixedIntervalRefresh(FlatBufferBuilder builder, ETimeScheduleGenerateType Type = ETimeScheduleGenerateType.FixedIntervalRefresh, Offset<ITimeScheduleRefreshInterval> RefreshIntervalOffset = default(Offset<ITimeScheduleRefreshInterval>), int RefreshCount = 0, Offset<ITimeScheduleFixedPositions> RefreshPositionOffset = default(Offset<ITimeScheduleFixedPositions>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddRefreshPosition(builder, RefreshPositionOffset);
		AddRefreshCount(builder, RefreshCount);
		AddRefreshInterval(builder, RefreshIntervalOffset);
		AddType(builder, Type);
		return EndITimeScheduleFixedIntervalRefresh(builder);
	}

	public static void StartITimeScheduleFixedIntervalRefresh(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ETimeScheduleGenerateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRefreshInterval(FlatBufferBuilder builder, Offset<ITimeScheduleRefreshInterval> refreshIntervalOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, refreshIntervalOffset.Value, 0);
	}

	public static void AddRefreshCount(FlatBufferBuilder builder, int refreshCount)
	{
		builder.AddInt(2, refreshCount, 0);
	}

	public static void AddRefreshPosition(FlatBufferBuilder builder, Offset<ITimeScheduleFixedPositions> refreshPositionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, refreshPositionOffset.Value, 0);
	}

	public static Offset<ITimeScheduleFixedIntervalRefresh> EndITimeScheduleFixedIntervalRefresh(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeScheduleFixedIntervalRefresh>(builder.EndTable());
	}

	public ITimeScheduleFixedIntervalRefreshT UnPack()
	{
		ITimeScheduleFixedIntervalRefreshT timeScheduleFixedIntervalRefreshT = new ITimeScheduleFixedIntervalRefreshT();
		UnPackTo(timeScheduleFixedIntervalRefreshT);
		return timeScheduleFixedIntervalRefreshT;
	}

	public void UnPackTo(ITimeScheduleFixedIntervalRefreshT _o)
	{
		_o.Type = Type;
		_o.RefreshInterval = (RefreshInterval.HasValue ? RefreshInterval.Value.UnPack() : null);
		_o.RefreshCount = RefreshCount;
		_o.RefreshPosition = (RefreshPosition.HasValue ? RefreshPosition.Value.UnPack() : null);
	}

	public static Offset<ITimeScheduleFixedIntervalRefresh> Pack(FlatBufferBuilder builder, ITimeScheduleFixedIntervalRefreshT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITimeScheduleRefreshInterval> refreshIntervalOffset = ((_o.RefreshInterval == null) ? default(Offset<ITimeScheduleRefreshInterval>) : ITimeScheduleRefreshInterval.Pack(builder, _o.RefreshInterval));
		Offset<ITimeScheduleFixedPositions> refreshPositionOffset = ((_o.RefreshPosition == null) ? default(Offset<ITimeScheduleFixedPositions>) : ITimeScheduleFixedPositions.Pack(builder, _o.RefreshPosition));
		return CreateITimeScheduleFixedIntervalRefresh(builder, _o.Type, refreshIntervalOffset, _o.RefreshCount, refreshPositionOffset);
	}
}

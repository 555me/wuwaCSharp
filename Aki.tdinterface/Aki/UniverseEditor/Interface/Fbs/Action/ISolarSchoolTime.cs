using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISolarSchoolTime : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVisualNovelDate? Date
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVisualNovelDate).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int PeriodId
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

	public static ISolarSchoolTime GetRootAsISolarSchoolTime(ByteBuffer _bb)
	{
		return GetRootAsISolarSchoolTime(_bb, default);
	}

	public static ISolarSchoolTime GetRootAsISolarSchoolTime(ByteBuffer _bb, ISolarSchoolTime obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISolarSchoolTime __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISolarSchoolTime> CreateISolarSchoolTime(FlatBufferBuilder builder, Offset<IVisualNovelDate> DateOffset = default(Offset<IVisualNovelDate>), int PeriodId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPeriodId(builder, PeriodId);
		AddDate(builder, DateOffset);
		return EndISolarSchoolTime(builder);
	}

	public static void StartISolarSchoolTime(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddDate(FlatBufferBuilder builder, Offset<IVisualNovelDate> dateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, dateOffset.Value, 0);
	}

	public static void AddPeriodId(FlatBufferBuilder builder, int periodId)
	{
		builder.AddInt(1, periodId, 0);
	}

	public static Offset<ISolarSchoolTime> EndISolarSchoolTime(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISolarSchoolTime>(builder.EndTable());
	}

	public ISolarSchoolTimeT UnPack()
	{
		ISolarSchoolTimeT solarSchoolTimeT = new ISolarSchoolTimeT();
		UnPackTo(solarSchoolTimeT);
		return solarSchoolTimeT;
	}

	public void UnPackTo(ISolarSchoolTimeT _o)
	{
		_o.Date = (Date.HasValue ? Date.Value.UnPack() : null);
		_o.PeriodId = PeriodId;
	}

	public static Offset<ISolarSchoolTime> Pack(FlatBufferBuilder builder, ISolarSchoolTimeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVisualNovelDate> dateOffset = ((_o.Date == null) ? default(Offset<IVisualNovelDate>) : IVisualNovelDate.Pack(builder, _o.Date));
		return CreateISolarSchoolTime(builder, dateOffset, _o.PeriodId);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAdjustTodTime : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Hour
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Min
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

	public bool ShowUi
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAdjustTodTime GetRootAsIAdjustTodTime(ByteBuffer _bb)
	{
		return GetRootAsIAdjustTodTime(_bb, default);
	}

	public static IAdjustTodTime GetRootAsIAdjustTodTime(ByteBuffer _bb, IAdjustTodTime obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAdjustTodTime __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAdjustTodTime> CreateIAdjustTodTime(FlatBufferBuilder builder, int Hour = 0, int Min = 0, bool ShowUi = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMin(builder, Min);
		AddHour(builder, Hour);
		AddShowUi(builder, ShowUi);
		return EndIAdjustTodTime(builder);
	}

	public static void StartIAdjustTodTime(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddHour(FlatBufferBuilder builder, int hour)
	{
		builder.AddInt(0, hour, 0);
	}

	public static void AddMin(FlatBufferBuilder builder, int min)
	{
		builder.AddInt(1, min, 0);
	}

	public static void AddShowUi(FlatBufferBuilder builder, bool showUi)
	{
		builder.AddBool(2, showUi, false);
	}

	public static Offset<IAdjustTodTime> EndIAdjustTodTime(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAdjustTodTime>(builder.EndTable());
	}

	public IAdjustTodTimeT UnPack()
	{
		IAdjustTodTimeT adjustTodTimeT = new IAdjustTodTimeT();
		UnPackTo(adjustTodTimeT);
		return adjustTodTimeT;
	}

	public void UnPackTo(IAdjustTodTimeT _o)
	{
		_o.Hour = Hour;
		_o.Min = Min;
		_o.ShowUi = ShowUi;
	}

	public static Offset<IAdjustTodTime> Pack(FlatBufferBuilder builder, IAdjustTodTimeT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAdjustTodTime(builder, _o.Hour, _o.Min, _o.ShowUi);
	}
}

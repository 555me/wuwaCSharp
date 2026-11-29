using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDarkTideNearbyTracking : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENearbyTrackingType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENearbyTrackingType.Icon;
			}
			return (ENearbyTrackingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ShowRange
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

	public int HideRange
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideNearbyTracking GetRootAsIDarkTideNearbyTracking(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideNearbyTracking(_bb, default);
	}

	public static IDarkTideNearbyTracking GetRootAsIDarkTideNearbyTracking(ByteBuffer _bb, IDarkTideNearbyTracking obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideNearbyTracking __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideNearbyTracking> CreateIDarkTideNearbyTracking(FlatBufferBuilder builder, ENearbyTrackingType Type = ENearbyTrackingType.Icon, int ShowRange = 0, int HideRange = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddHideRange(builder, HideRange);
		AddShowRange(builder, ShowRange);
		AddType(builder, Type);
		return EndIDarkTideNearbyTracking(builder);
	}

	public static void StartIDarkTideNearbyTracking(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ENearbyTrackingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddShowRange(FlatBufferBuilder builder, int showRange)
	{
		builder.AddInt(1, showRange, 0);
	}

	public static void AddHideRange(FlatBufferBuilder builder, int hideRange)
	{
		builder.AddInt(2, hideRange, 0);
	}

	public static Offset<IDarkTideNearbyTracking> EndIDarkTideNearbyTracking(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideNearbyTracking>(builder.EndTable());
	}

	public IDarkTideNearbyTrackingT UnPack()
	{
		IDarkTideNearbyTrackingT darkTideNearbyTrackingT = new IDarkTideNearbyTrackingT();
		UnPackTo(darkTideNearbyTrackingT);
		return darkTideNearbyTrackingT;
	}

	public void UnPackTo(IDarkTideNearbyTrackingT _o)
	{
		_o.Type = Type;
		_o.ShowRange = ShowRange;
		_o.HideRange = HideRange;
	}

	public static Offset<IDarkTideNearbyTracking> Pack(FlatBufferBuilder builder, IDarkTideNearbyTrackingT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideNearbyTracking(builder, _o.Type, _o.ShowRange, _o.HideRange);
	}
}

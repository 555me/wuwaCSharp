using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INearbyTracking : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INearbyTracking GetRootAsINearbyTracking(ByteBuffer _bb)
	{
		return GetRootAsINearbyTracking(_bb, default);
	}

	public static INearbyTracking GetRootAsINearbyTracking(ByteBuffer _bb, INearbyTracking obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INearbyTracking __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INearbyTracking> CreateINearbyTracking(FlatBufferBuilder builder, ENearbyTrackingType Type = ENearbyTrackingType.Icon)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndINearbyTracking(builder);
	}

	public static void StartINearbyTracking(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ENearbyTrackingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<INearbyTracking> EndINearbyTracking(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INearbyTracking>(builder.EndTable());
	}

	public INearbyTrackingT UnPack()
	{
		INearbyTrackingT nearbyTrackingT = new INearbyTrackingT();
		UnPackTo(nearbyTrackingT);
		return nearbyTrackingT;
	}

	public void UnPackTo(INearbyTrackingT _o)
	{
		_o.Type = Type;
	}

	public static Offset<INearbyTracking> Pack(FlatBufferBuilder builder, INearbyTrackingT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINearbyTracking(builder, _o.Type);
	}
}

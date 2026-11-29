using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INearbyTrackingComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsEnable
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsEnableWhileUnlock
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

	public bool IsEnbaleWhileHoming
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TNearbyTracking TrackingTypeType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TNearbyTracking.NONE;
			}
			return (TNearbyTracking)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static INearbyTrackingComponent GetRootAsINearbyTrackingComponent(ByteBuffer _bb)
	{
		return GetRootAsINearbyTrackingComponent(_bb, default);
	}

	public static INearbyTrackingComponent GetRootAsINearbyTrackingComponent(ByteBuffer _bb, INearbyTrackingComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INearbyTrackingComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TrackingType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAudioPointNearbyTracking TrackingTypeAsIAudioPointNearbyTracking()
	{
		return this.TrackingType<IAudioPointNearbyTracking>().Value;
	}

	public ICompassTracking TrackingTypeAsICompassTracking()
	{
		return this.TrackingType<ICompassTracking>().Value;
	}

	public IDarkTideNearbyTracking TrackingTypeAsIDarkTideNearbyTracking()
	{
		return this.TrackingType<IDarkTideNearbyTracking>().Value;
	}

	public IIconNearbyTracking TrackingTypeAsIIconNearbyTracking()
	{
		return this.TrackingType<IIconNearbyTracking>().Value;
	}

	public IStealthNearbyTracking TrackingTypeAsIStealthNearbyTracking()
	{
		return this.TrackingType<IStealthNearbyTracking>().Value;
	}

	public static Offset<INearbyTrackingComponent> CreateINearbyTrackingComponent(FlatBufferBuilder builder, bool Disabled = false, bool IsEnable = false, bool IsEnableWhileUnlock = false, bool IsEnbaleWhileHoming = false, TNearbyTracking TrackingType_type = TNearbyTracking.NONE, int TrackingTypeOffset = 0, byte NullMask = 0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddTrackingType(builder, TrackingTypeOffset);
		AddNullMask(builder, NullMask);
		AddTrackingTypeType(builder, TrackingType_type);
		AddIsEnbaleWhileHoming(builder, IsEnbaleWhileHoming);
		AddIsEnableWhileUnlock(builder, IsEnableWhileUnlock);
		AddIsEnable(builder, IsEnable);
		AddDisabled(builder, Disabled);
		return EndINearbyTrackingComponent(builder);
	}

	public static void StartINearbyTrackingComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddIsEnable(FlatBufferBuilder builder, bool isEnable)
	{
		builder.AddBool(1, isEnable, false);
	}

	public static void AddIsEnableWhileUnlock(FlatBufferBuilder builder, bool isEnableWhileUnlock)
	{
		builder.AddBool(2, isEnableWhileUnlock, false);
	}

	public static void AddIsEnbaleWhileHoming(FlatBufferBuilder builder, bool isEnbaleWhileHoming)
	{
		builder.AddBool(3, isEnbaleWhileHoming, false);
	}

	public static void AddTrackingTypeType(FlatBufferBuilder builder, TNearbyTracking trackingTypeType)
	{
		builder.AddByte(4, (byte)trackingTypeType, (byte)0);
	}

	public static void AddTrackingType(FlatBufferBuilder builder, int trackingTypeOffset)
	{
		builder.AddOffset(5, trackingTypeOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<INearbyTrackingComponent> EndINearbyTrackingComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INearbyTrackingComponent>(builder.EndTable());
	}

	public INearbyTrackingComponentT UnPack()
	{
		INearbyTrackingComponentT nearbyTrackingComponentT = new INearbyTrackingComponentT();
		UnPackTo(nearbyTrackingComponentT);
		return nearbyTrackingComponentT;
	}

	public void UnPackTo(INearbyTrackingComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.IsEnable = IsEnable;
		_o.IsEnableWhileUnlock = IsEnableWhileUnlock;
		_o.IsEnbaleWhileHoming = IsEnbaleWhileHoming;
		_o.TrackingType = new TNearbyTrackingUnion();
		_o.TrackingType.Type = TrackingTypeType;
		switch (TrackingTypeType)
		{
		case TNearbyTracking.IAudioPointNearbyTracking:
			_o.TrackingType.Value = (this.TrackingType<IAudioPointNearbyTracking>().HasValue ? this.TrackingType<IAudioPointNearbyTracking>().Value.UnPack() : null);
			break;
		case TNearbyTracking.ICompassTracking:
			_o.TrackingType.Value = (this.TrackingType<ICompassTracking>().HasValue ? this.TrackingType<ICompassTracking>().Value.UnPack() : null);
			break;
		case TNearbyTracking.IDarkTideNearbyTracking:
			_o.TrackingType.Value = (this.TrackingType<IDarkTideNearbyTracking>().HasValue ? this.TrackingType<IDarkTideNearbyTracking>().Value.UnPack() : null);
			break;
		case TNearbyTracking.IIconNearbyTracking:
			_o.TrackingType.Value = (this.TrackingType<IIconNearbyTracking>().HasValue ? this.TrackingType<IIconNearbyTracking>().Value.UnPack() : null);
			break;
		case TNearbyTracking.IStealthNearbyTracking:
			_o.TrackingType.Value = (this.TrackingType<IStealthNearbyTracking>().HasValue ? this.TrackingType<IStealthNearbyTracking>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<INearbyTrackingComponent> Pack(FlatBufferBuilder builder, INearbyTrackingComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TNearbyTracking trackingType_type = ((_o.TrackingType != null) ? _o.TrackingType.Type : TNearbyTracking.NONE);
		int trackingTypeOffset = ((_o.TrackingType != null) ? TNearbyTrackingUnion.Pack(builder, _o.TrackingType) : 0);
		return CreateINearbyTrackingComponent(builder, _o.Disabled, _o.IsEnable, _o.IsEnableWhileUnlock, _o.IsEnbaleWhileHoming, trackingType_type, trackingTypeOffset, _o.NullMask);
	}
}

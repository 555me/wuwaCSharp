using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAudioPointNearbyTracking : IFlatbufferObject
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

	public int NearRadius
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

	public int MiddleRadius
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

	public int FarRadius
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IAudioPointNearbyTracking GetRootAsIAudioPointNearbyTracking(ByteBuffer _bb)
	{
		return GetRootAsIAudioPointNearbyTracking(_bb, default);
	}

	public static IAudioPointNearbyTracking GetRootAsIAudioPointNearbyTracking(ByteBuffer _bb, IAudioPointNearbyTracking obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAudioPointNearbyTracking __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAudioPointNearbyTracking> CreateIAudioPointNearbyTracking(FlatBufferBuilder builder, ENearbyTrackingType Type = ENearbyTrackingType.Icon, int NearRadius = 0, int MiddleRadius = 0, int FarRadius = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddFarRadius(builder, FarRadius);
		AddMiddleRadius(builder, MiddleRadius);
		AddNearRadius(builder, NearRadius);
		AddType(builder, Type);
		return EndIAudioPointNearbyTracking(builder);
	}

	public static void StartIAudioPointNearbyTracking(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ENearbyTrackingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddNearRadius(FlatBufferBuilder builder, int nearRadius)
	{
		builder.AddInt(1, nearRadius, 0);
	}

	public static void AddMiddleRadius(FlatBufferBuilder builder, int middleRadius)
	{
		builder.AddInt(2, middleRadius, 0);
	}

	public static void AddFarRadius(FlatBufferBuilder builder, int farRadius)
	{
		builder.AddInt(3, farRadius, 0);
	}

	public static Offset<IAudioPointNearbyTracking> EndIAudioPointNearbyTracking(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAudioPointNearbyTracking>(builder.EndTable());
	}

	public IAudioPointNearbyTrackingT UnPack()
	{
		IAudioPointNearbyTrackingT audioPointNearbyTrackingT = new IAudioPointNearbyTrackingT();
		UnPackTo(audioPointNearbyTrackingT);
		return audioPointNearbyTrackingT;
	}

	public void UnPackTo(IAudioPointNearbyTrackingT _o)
	{
		_o.Type = Type;
		_o.NearRadius = NearRadius;
		_o.MiddleRadius = MiddleRadius;
		_o.FarRadius = FarRadius;
	}

	public static Offset<IAudioPointNearbyTracking> Pack(FlatBufferBuilder builder, IAudioPointNearbyTrackingT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAudioPointNearbyTracking(builder, _o.Type, _o.NearRadius, _o.MiddleRadius, _o.FarRadius);
	}
}

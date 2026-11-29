using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILocationSafetyComponent : IFlatbufferObject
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

	public EDetectionFrequency DetectionFrequency
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDetectionFrequency.Low;
			}
			return (EDetectionFrequency)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? SafeLocation
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ILocationSafetyComponent GetRootAsILocationSafetyComponent(ByteBuffer _bb)
	{
		return GetRootAsILocationSafetyComponent(_bb, default);
	}

	public static ILocationSafetyComponent GetRootAsILocationSafetyComponent(ByteBuffer _bb, ILocationSafetyComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILocationSafetyComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILocationSafetyComponent> CreateILocationSafetyComponent(FlatBufferBuilder builder, bool Disabled = false, EDetectionFrequency DetectionFrequency = EDetectionFrequency.Low, Offset<IVectorInfo> SafeLocationOffset = default(Offset<IVectorInfo>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSafeLocation(builder, SafeLocationOffset);
		AddNullMask(builder, NullMask);
		AddDetectionFrequency(builder, DetectionFrequency);
		AddDisabled(builder, Disabled);
		return EndILocationSafetyComponent(builder);
	}

	public static void StartILocationSafetyComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddDetectionFrequency(FlatBufferBuilder builder, EDetectionFrequency detectionFrequency)
	{
		builder.AddByte(1, (byte)detectionFrequency, (byte)0);
	}

	public static void AddSafeLocation(FlatBufferBuilder builder, Offset<IVectorInfo> safeLocationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, safeLocationOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ILocationSafetyComponent> EndILocationSafetyComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILocationSafetyComponent>(builder.EndTable());
	}

	public ILocationSafetyComponentT UnPack()
	{
		ILocationSafetyComponentT locationSafetyComponentT = new ILocationSafetyComponentT();
		UnPackTo(locationSafetyComponentT);
		return locationSafetyComponentT;
	}

	public void UnPackTo(ILocationSafetyComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.DetectionFrequency = DetectionFrequency;
		_o.SafeLocation = (SafeLocation.HasValue ? SafeLocation.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ILocationSafetyComponent> Pack(FlatBufferBuilder builder, ILocationSafetyComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> safeLocationOffset = ((_o.SafeLocation == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.SafeLocation));
		return CreateILocationSafetyComponent(builder, _o.Disabled, _o.DetectionFrequency, safeLocationOffset, _o.NullMask);
	}
}

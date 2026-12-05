using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMatchTargetChargingDevice : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EProgressBarControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EProgressBarControlType.CaptureStrategicPoint;
			}
			return (EProgressBarControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MaxValue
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

	public int InitValue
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

	public int ProgressPerformanceAttribute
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

	public IEntityMatch? Match
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityMatch).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int IncreaseSpeed
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DecreaseSpeed
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool RayCastCheck
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IVectorInfo? RayCastCenter
	{
		get
		{
			int num = __p.__offset(20);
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
			int num = __p.__offset(22);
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

	public static IMatchTargetChargingDevice GetRootAsIMatchTargetChargingDevice(ByteBuffer _bb)
	{
		return GetRootAsIMatchTargetChargingDevice(_bb, default);
	}

	public static IMatchTargetChargingDevice GetRootAsIMatchTargetChargingDevice(ByteBuffer _bb, IMatchTargetChargingDevice obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMatchTargetChargingDevice __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMatchTargetChargingDevice> CreateIMatchTargetChargingDevice(FlatBufferBuilder builder, EProgressBarControlType Type = EProgressBarControlType.CaptureStrategicPoint, int MaxValue = 0, int InitValue = 0, int ProgressPerformanceAttribute = 0, Offset<IEntityMatch> MatchOffset = default(Offset<IEntityMatch>), int IncreaseSpeed = 0, int DecreaseSpeed = 0, bool RayCastCheck = false, Offset<IVectorInfo> RayCastCenterOffset = default(Offset<IVectorInfo>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddRayCastCenter(builder, RayCastCenterOffset);
		AddDecreaseSpeed(builder, DecreaseSpeed);
		AddIncreaseSpeed(builder, IncreaseSpeed);
		AddMatch(builder, MatchOffset);
		AddProgressPerformanceAttribute(builder, ProgressPerformanceAttribute);
		AddInitValue(builder, InitValue);
		AddMaxValue(builder, MaxValue);
		AddNullMask(builder, NullMask);
		AddRayCastCheck(builder, RayCastCheck);
		AddType(builder, Type);
		return EndIMatchTargetChargingDevice(builder);
	}

	public static void StartIMatchTargetChargingDevice(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddType(FlatBufferBuilder builder, EProgressBarControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMaxValue(FlatBufferBuilder builder, int maxValue)
	{
		builder.AddInt(1, maxValue, 0);
	}

	public static void AddInitValue(FlatBufferBuilder builder, int initValue)
	{
		builder.AddInt(2, initValue, 0);
	}

	public static void AddProgressPerformanceAttribute(FlatBufferBuilder builder, int progressPerformanceAttribute)
	{
		builder.AddInt(3, progressPerformanceAttribute, 0);
	}

	public static void AddMatch(FlatBufferBuilder builder, Offset<IEntityMatch> matchOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, matchOffset.Value, 0);
	}

	public static void AddIncreaseSpeed(FlatBufferBuilder builder, int increaseSpeed)
	{
		builder.AddInt(5, increaseSpeed, 0);
	}

	public static void AddDecreaseSpeed(FlatBufferBuilder builder, int decreaseSpeed)
	{
		builder.AddInt(6, decreaseSpeed, 0);
	}

	public static void AddRayCastCheck(FlatBufferBuilder builder, bool rayCastCheck)
	{
		builder.AddBool(7, rayCastCheck, false);
	}

	public static void AddRayCastCenter(FlatBufferBuilder builder, Offset<IVectorInfo> rayCastCenterOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, rayCastCenterOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IMatchTargetChargingDevice> EndIMatchTargetChargingDevice(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMatchTargetChargingDevice>(builder.EndTable());
	}

	public IMatchTargetChargingDeviceT UnPack()
	{
		IMatchTargetChargingDeviceT matchTargetChargingDeviceT = new IMatchTargetChargingDeviceT();
		UnPackTo(matchTargetChargingDeviceT);
		return matchTargetChargingDeviceT;
	}

	public void UnPackTo(IMatchTargetChargingDeviceT _o)
	{
		_o.Type = Type;
		_o.MaxValue = MaxValue;
		_o.InitValue = InitValue;
		_o.ProgressPerformanceAttribute = ProgressPerformanceAttribute;
		_o.Match = (Match.HasValue ? Match.Value.UnPack() : null);
		_o.IncreaseSpeed = IncreaseSpeed;
		_o.DecreaseSpeed = DecreaseSpeed;
		_o.RayCastCheck = RayCastCheck;
		_o.RayCastCenter = (RayCastCenter.HasValue ? RayCastCenter.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IMatchTargetChargingDevice> Pack(FlatBufferBuilder builder, IMatchTargetChargingDeviceT _o)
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
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEntityMatch> matchOffset = ((_o.Match == null) ? default(Offset<IEntityMatch>) : IEntityMatch.Pack(builder, _o.Match));
		Offset<IVectorInfo> rayCastCenterOffset = ((_o.RayCastCenter == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RayCastCenter));
		return CreateIMatchTargetChargingDevice(builder, _o.Type, _o.MaxValue, _o.InitValue, _o.ProgressPerformanceAttribute, matchOffset, _o.IncreaseSpeed, _o.DecreaseSpeed, _o.RayCastCheck, rayCastCenterOffset, _o.NullMask);
	}
}

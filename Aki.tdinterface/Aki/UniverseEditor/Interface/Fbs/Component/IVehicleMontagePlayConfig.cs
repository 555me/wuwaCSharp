using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IVehicleMontagePlayConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float MinMontageSpeedFactor
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxMontageSpeedFactor
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MinVehicleSpeed
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxVehicleSpeed
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string TargetState
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVehicleMontagePlayConfig GetRootAsIVehicleMontagePlayConfig(ByteBuffer _bb)
	{
		return GetRootAsIVehicleMontagePlayConfig(_bb, default);
	}

	public static IVehicleMontagePlayConfig GetRootAsIVehicleMontagePlayConfig(ByteBuffer _bb, IVehicleMontagePlayConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleMontagePlayConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTargetStateBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTargetStateArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IVehicleMontagePlayConfig> CreateIVehicleMontagePlayConfig(FlatBufferBuilder builder, float MinMontageSpeedFactor = 0f, float MaxMontageSpeedFactor = 0f, float MinVehicleSpeed = 0f, float MaxVehicleSpeed = 0f, StringOffset TargetStateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTargetState(builder, TargetStateOffset);
		AddMaxVehicleSpeed(builder, MaxVehicleSpeed);
		AddMinVehicleSpeed(builder, MinVehicleSpeed);
		AddMaxMontageSpeedFactor(builder, MaxMontageSpeedFactor);
		AddMinMontageSpeedFactor(builder, MinMontageSpeedFactor);
		return EndIVehicleMontagePlayConfig(builder);
	}

	public static void StartIVehicleMontagePlayConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddMinMontageSpeedFactor(FlatBufferBuilder builder, float minMontageSpeedFactor)
	{
		builder.AddFloat(0, minMontageSpeedFactor, 0.0);
	}

	public static void AddMaxMontageSpeedFactor(FlatBufferBuilder builder, float maxMontageSpeedFactor)
	{
		builder.AddFloat(1, maxMontageSpeedFactor, 0.0);
	}

	public static void AddMinVehicleSpeed(FlatBufferBuilder builder, float minVehicleSpeed)
	{
		builder.AddFloat(2, minVehicleSpeed, 0.0);
	}

	public static void AddMaxVehicleSpeed(FlatBufferBuilder builder, float maxVehicleSpeed)
	{
		builder.AddFloat(3, maxVehicleSpeed, 0.0);
	}

	public static void AddTargetState(FlatBufferBuilder builder, StringOffset targetStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, targetStateOffset.Value, 0);
	}

	public static Offset<IVehicleMontagePlayConfig> EndIVehicleMontagePlayConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleMontagePlayConfig>(builder.EndTable());
	}

	public IVehicleMontagePlayConfigT UnPack()
	{
		IVehicleMontagePlayConfigT vehicleMontagePlayConfigT = new IVehicleMontagePlayConfigT();
		UnPackTo(vehicleMontagePlayConfigT);
		return vehicleMontagePlayConfigT;
	}

	public void UnPackTo(IVehicleMontagePlayConfigT _o)
	{
		_o.MinMontageSpeedFactor = MinMontageSpeedFactor;
		_o.MaxMontageSpeedFactor = MaxMontageSpeedFactor;
		_o.MinVehicleSpeed = MinVehicleSpeed;
		_o.MaxVehicleSpeed = MaxVehicleSpeed;
		_o.TargetState = TargetState;
	}

	public static Offset<IVehicleMontagePlayConfig> Pack(FlatBufferBuilder builder, IVehicleMontagePlayConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset targetStateOffset = ((_o.TargetState == null) ? default(StringOffset) : builder.CreateString(_o.TargetState));
		return CreateIVehicleMontagePlayConfig(builder, _o.MinMontageSpeedFactor, _o.MaxMontageSpeedFactor, _o.MinVehicleSpeed, _o.MaxVehicleSpeed, targetStateOffset);
	}
}

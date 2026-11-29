using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehiclePlayPassengerVoice : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGondolaVoiceTriggeredType TriggerType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGondolaVoiceTriggeredType.FindTreasure;
			}
			return (EGondolaVoiceTriggeredType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPlayVoicePassengersConfig? TriggerPassengers
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayVoicePassengersConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int TriggerParamsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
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

	public static IVehiclePlayPassengerVoice GetRootAsIVehiclePlayPassengerVoice(ByteBuffer _bb)
	{
		return GetRootAsIVehiclePlayPassengerVoice(_bb, default);
	}

	public static IVehiclePlayPassengerVoice GetRootAsIVehiclePlayPassengerVoice(ByteBuffer _bb, IVehiclePlayPassengerVoice obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehiclePlayPassengerVoice __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float TriggerParams(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetTriggerParamsBytes()
	{
		return __p.__vector_as_span<float>(8, 4);
	}

	public float[] GetTriggerParamsArray()
	{
		return __p.__vector_as_array<float>(8);
	}

	public static Offset<IVehiclePlayPassengerVoice> CreateIVehiclePlayPassengerVoice(FlatBufferBuilder builder, EGondolaVoiceTriggeredType TriggerType = EGondolaVoiceTriggeredType.FindTreasure, Offset<IPlayVoicePassengersConfig> TriggerPassengersOffset = default(Offset<IPlayVoicePassengersConfig>), VectorOffset TriggerParamsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTriggerParams(builder, TriggerParamsOffset);
		AddTriggerPassengers(builder, TriggerPassengersOffset);
		AddNullMask(builder, NullMask);
		AddTriggerType(builder, TriggerType);
		return EndIVehiclePlayPassengerVoice(builder);
	}

	public static void StartIVehiclePlayPassengerVoice(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddTriggerType(FlatBufferBuilder builder, EGondolaVoiceTriggeredType triggerType)
	{
		builder.AddByte(0, (byte)triggerType, (byte)0);
	}

	public static void AddTriggerPassengers(FlatBufferBuilder builder, Offset<IPlayVoicePassengersConfig> triggerPassengersOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, triggerPassengersOffset.Value, 0);
	}

	public static void AddTriggerParams(FlatBufferBuilder builder, VectorOffset triggerParamsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, triggerParamsOffset.Value, 0);
	}

	public static VectorOffset CreateTriggerParamsVector(FlatBufferBuilder builder, float[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddFloat(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerParamsVectorBlock(FlatBufferBuilder builder, float[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<float>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerParamsVectorBlock(FlatBufferBuilder builder, ArraySegment<float> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<float>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerParamsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<float>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTriggerParamsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IVehiclePlayPassengerVoice> EndIVehiclePlayPassengerVoice(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehiclePlayPassengerVoice>(builder.EndTable());
	}

	public IVehiclePlayPassengerVoiceT UnPack()
	{
		IVehiclePlayPassengerVoiceT vehiclePlayPassengerVoiceT = new IVehiclePlayPassengerVoiceT();
		UnPackTo(vehiclePlayPassengerVoiceT);
		return vehiclePlayPassengerVoiceT;
	}

	public void UnPackTo(IVehiclePlayPassengerVoiceT _o)
	{
		_o.TriggerType = TriggerType;
		_o.TriggerPassengers = (TriggerPassengers.HasValue ? TriggerPassengers.Value.UnPack() : null);
		_o.TriggerParams = new List<float>();
		for (int i = 0; i < TriggerParamsLength; i++)
		{
			_o.TriggerParams.Add(TriggerParams(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IVehiclePlayPassengerVoice> Pack(FlatBufferBuilder builder, IVehiclePlayPassengerVoiceT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlayVoicePassengersConfig> triggerPassengersOffset = ((_o.TriggerPassengers == null) ? default(Offset<IPlayVoicePassengersConfig>) : IPlayVoicePassengersConfig.Pack(builder, _o.TriggerPassengers));
		VectorOffset triggerParamsOffset = default;
		if (_o.TriggerParams != null)
		{
			float[] data = _o.TriggerParams.ToArray();
			triggerParamsOffset = CreateTriggerParamsVector(builder, data);
		}
		return CreateIVehiclePlayPassengerVoice(builder, _o.TriggerType, triggerPassengersOffset, triggerParamsOffset, _o.NullMask);
	}
}

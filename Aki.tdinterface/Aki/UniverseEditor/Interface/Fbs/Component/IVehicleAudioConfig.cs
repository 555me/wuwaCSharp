using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IVehicleAudioConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float MinVehicleSpeed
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

	public float MaxVehicleSpeed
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

	public string AudioEvent
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IVehicleAudioConfig GetRootAsIVehicleAudioConfig(ByteBuffer _bb)
	{
		return GetRootAsIVehicleAudioConfig(_bb, default);
	}

	public static IVehicleAudioConfig GetRootAsIVehicleAudioConfig(ByteBuffer _bb, IVehicleAudioConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleAudioConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAudioEventBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetAudioEventArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IVehicleAudioConfig> CreateIVehicleAudioConfig(FlatBufferBuilder builder, float MinVehicleSpeed = 0f, float MaxVehicleSpeed = 0f, StringOffset AudioEventOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAudioEvent(builder, AudioEventOffset);
		AddMaxVehicleSpeed(builder, MaxVehicleSpeed);
		AddMinVehicleSpeed(builder, MinVehicleSpeed);
		return EndIVehicleAudioConfig(builder);
	}

	public static void StartIVehicleAudioConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddMinVehicleSpeed(FlatBufferBuilder builder, float minVehicleSpeed)
	{
		builder.AddFloat(0, minVehicleSpeed, 0.0);
	}

	public static void AddMaxVehicleSpeed(FlatBufferBuilder builder, float maxVehicleSpeed)
	{
		builder.AddFloat(1, maxVehicleSpeed, 0.0);
	}

	public static void AddAudioEvent(FlatBufferBuilder builder, StringOffset audioEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, audioEventOffset.Value, 0);
	}

	public static Offset<IVehicleAudioConfig> EndIVehicleAudioConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleAudioConfig>(builder.EndTable());
	}

	public IVehicleAudioConfigT UnPack()
	{
		IVehicleAudioConfigT vehicleAudioConfigT = new IVehicleAudioConfigT();
		UnPackTo(vehicleAudioConfigT);
		return vehicleAudioConfigT;
	}

	public void UnPackTo(IVehicleAudioConfigT _o)
	{
		_o.MinVehicleSpeed = MinVehicleSpeed;
		_o.MaxVehicleSpeed = MaxVehicleSpeed;
		_o.AudioEvent = AudioEvent;
	}

	public static Offset<IVehicleAudioConfig> Pack(FlatBufferBuilder builder, IVehicleAudioConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset audioEventOffset = ((_o.AudioEvent == null) ? default(StringOffset) : builder.CreateString(_o.AudioEvent));
		return CreateIVehicleAudioConfig(builder, _o.MinVehicleSpeed, _o.MaxVehicleSpeed, audioEventOffset);
	}
}

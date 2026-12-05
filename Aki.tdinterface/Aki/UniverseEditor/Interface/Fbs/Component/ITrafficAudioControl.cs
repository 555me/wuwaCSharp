using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITrafficAudioControl : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAudioControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAudioControlType.Gramophone;
			}
			return (EAudioControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string EngineAudio
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BrakingAudio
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

	public string BrakingShortAudio
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string HornAudio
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

	public static ITrafficAudioControl GetRootAsITrafficAudioControl(ByteBuffer _bb)
	{
		return GetRootAsITrafficAudioControl(_bb, default);
	}

	public static ITrafficAudioControl GetRootAsITrafficAudioControl(ByteBuffer _bb, ITrafficAudioControl obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrafficAudioControl __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEngineAudioBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEngineAudioArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetBrakingAudioBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetBrakingAudioArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetBrakingShortAudioBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetBrakingShortAudioArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetHornAudioBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetHornAudioArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<ITrafficAudioControl> CreateITrafficAudioControl(FlatBufferBuilder builder, EAudioControlType Type = EAudioControlType.Gramophone, StringOffset EngineAudioOffset = default(StringOffset), StringOffset BrakingAudioOffset = default(StringOffset), StringOffset BrakingShortAudioOffset = default(StringOffset), StringOffset HornAudioOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddHornAudio(builder, HornAudioOffset);
		AddBrakingShortAudio(builder, BrakingShortAudioOffset);
		AddBrakingAudio(builder, BrakingAudioOffset);
		AddEngineAudio(builder, EngineAudioOffset);
		AddType(builder, Type);
		return EndITrafficAudioControl(builder);
	}

	public static void StartITrafficAudioControl(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EAudioControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEngineAudio(FlatBufferBuilder builder, StringOffset engineAudioOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, engineAudioOffset.Value, 0);
	}

	public static void AddBrakingAudio(FlatBufferBuilder builder, StringOffset brakingAudioOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, brakingAudioOffset.Value, 0);
	}

	public static void AddBrakingShortAudio(FlatBufferBuilder builder, StringOffset brakingShortAudioOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, brakingShortAudioOffset.Value, 0);
	}

	public static void AddHornAudio(FlatBufferBuilder builder, StringOffset hornAudioOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, hornAudioOffset.Value, 0);
	}

	public static Offset<ITrafficAudioControl> EndITrafficAudioControl(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrafficAudioControl>(builder.EndTable());
	}

	public ITrafficAudioControlT UnPack()
	{
		ITrafficAudioControlT trafficAudioControlT = new ITrafficAudioControlT();
		UnPackTo(trafficAudioControlT);
		return trafficAudioControlT;
	}

	public void UnPackTo(ITrafficAudioControlT _o)
	{
		_o.Type = Type;
		_o.EngineAudio = EngineAudio;
		_o.BrakingAudio = BrakingAudio;
		_o.BrakingShortAudio = BrakingShortAudio;
		_o.HornAudio = HornAudio;
	}

	public static Offset<ITrafficAudioControl> Pack(FlatBufferBuilder builder, ITrafficAudioControlT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset engineAudioOffset = ((_o.EngineAudio == null) ? default(StringOffset) : builder.CreateString(_o.EngineAudio));
		StringOffset brakingAudioOffset = ((_o.BrakingAudio == null) ? default(StringOffset) : builder.CreateString(_o.BrakingAudio));
		StringOffset brakingShortAudioOffset = ((_o.BrakingShortAudio == null) ? default(StringOffset) : builder.CreateString(_o.BrakingShortAudio));
		StringOffset hornAudioOffset = ((_o.HornAudio == null) ? default(StringOffset) : builder.CreateString(_o.HornAudio));
		return CreateITrafficAudioControl(builder, _o.Type, engineAudioOffset, brakingAudioOffset, brakingShortAudioOffset, hornAudioOffset);
	}
}

using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowerSeaEscape : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EndAreaEntityId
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

	public string ConfigDa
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

	public string SpreadingState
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

	public string PausedState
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

	public string ResetState
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IFlowerSeaEscape GetRootAsIFlowerSeaEscape(ByteBuffer _bb)
	{
		return GetRootAsIFlowerSeaEscape(_bb, default);
	}

	public static IFlowerSeaEscape GetRootAsIFlowerSeaEscape(ByteBuffer _bb, IFlowerSeaEscape obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowerSeaEscape __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetConfigDaBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetConfigDaArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetSpreadingStateBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSpreadingStateArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetPausedStateBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetPausedStateArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetResetStateBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetResetStateArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public static Offset<IFlowerSeaEscape> CreateIFlowerSeaEscape(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, int EndAreaEntityId = 0, StringOffset ConfigDaOffset = default(StringOffset), StringOffset SpreadingStateOffset = default(StringOffset), StringOffset PausedStateOffset = default(StringOffset), StringOffset ResetStateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddResetState(builder, ResetStateOffset);
		AddPausedState(builder, PausedStateOffset);
		AddSpreadingState(builder, SpreadingStateOffset);
		AddConfigDa(builder, ConfigDaOffset);
		AddEndAreaEntityId(builder, EndAreaEntityId);
		AddType(builder, Type);
		return EndIFlowerSeaEscape(builder);
	}

	public static void StartIFlowerSeaEscape(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEndAreaEntityId(FlatBufferBuilder builder, int endAreaEntityId)
	{
		builder.AddInt(1, endAreaEntityId, 0);
	}

	public static void AddConfigDa(FlatBufferBuilder builder, StringOffset configDaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, configDaOffset.Value, 0);
	}

	public static void AddSpreadingState(FlatBufferBuilder builder, StringOffset spreadingStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, spreadingStateOffset.Value, 0);
	}

	public static void AddPausedState(FlatBufferBuilder builder, StringOffset pausedStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, pausedStateOffset.Value, 0);
	}

	public static void AddResetState(FlatBufferBuilder builder, StringOffset resetStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, resetStateOffset.Value, 0);
	}

	public static Offset<IFlowerSeaEscape> EndIFlowerSeaEscape(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowerSeaEscape>(builder.EndTable());
	}

	public IFlowerSeaEscapeT UnPack()
	{
		IFlowerSeaEscapeT flowerSeaEscapeT = new IFlowerSeaEscapeT();
		UnPackTo(flowerSeaEscapeT);
		return flowerSeaEscapeT;
	}

	public void UnPackTo(IFlowerSeaEscapeT _o)
	{
		_o.Type = Type;
		_o.EndAreaEntityId = EndAreaEntityId;
		_o.ConfigDa = ConfigDa;
		_o.SpreadingState = SpreadingState;
		_o.PausedState = PausedState;
		_o.ResetState = ResetState;
	}

	public static Offset<IFlowerSeaEscape> Pack(FlatBufferBuilder builder, IFlowerSeaEscapeT _o)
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
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset configDaOffset = ((_o.ConfigDa == null) ? default(StringOffset) : builder.CreateString(_o.ConfigDa));
		StringOffset spreadingStateOffset = ((_o.SpreadingState == null) ? default(StringOffset) : builder.CreateString(_o.SpreadingState));
		StringOffset pausedStateOffset = ((_o.PausedState == null) ? default(StringOffset) : builder.CreateString(_o.PausedState));
		StringOffset resetStateOffset = ((_o.ResetState == null) ? default(StringOffset) : builder.CreateString(_o.ResetState));
		return CreateIFlowerSeaEscape(builder, _o.Type, _o.EndAreaEntityId, configDaOffset, spreadingStateOffset, pausedStateOffset, resetStateOffset);
	}
}

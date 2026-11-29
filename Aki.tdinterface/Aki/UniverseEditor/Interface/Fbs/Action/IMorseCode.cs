using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMorseCode : IFlatbufferObject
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

	public string MorseCodeId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMorseCode GetRootAsIMorseCode(ByteBuffer _bb)
	{
		return GetRootAsIMorseCode(_bb, default);
	}

	public static IMorseCode GetRootAsIMorseCode(ByteBuffer _bb, IMorseCode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMorseCode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMorseCodeIdBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMorseCodeIdArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IMorseCode> CreateIMorseCode(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, StringOffset MorseCodeIdOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMorseCodeId(builder, MorseCodeIdOffset);
		AddType(builder, Type);
		return EndIMorseCode(builder);
	}

	public static void StartIMorseCode(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMorseCodeId(FlatBufferBuilder builder, StringOffset morseCodeIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, morseCodeIdOffset.Value, 0);
	}

	public static Offset<IMorseCode> EndIMorseCode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMorseCode>(builder.EndTable());
	}

	public IMorseCodeT UnPack()
	{
		IMorseCodeT morseCodeT = new IMorseCodeT();
		UnPackTo(morseCodeT);
		return morseCodeT;
	}

	public void UnPackTo(IMorseCodeT _o)
	{
		_o.Type = Type;
		_o.MorseCodeId = MorseCodeId;
	}

	public static Offset<IMorseCode> Pack(FlatBufferBuilder builder, IMorseCodeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset morseCodeIdOffset = ((_o.MorseCodeId == null) ? default(StringOffset) : builder.CreateString(_o.MorseCodeId));
		return CreateIMorseCode(builder, _o.Type, morseCodeIdOffset);
	}
}

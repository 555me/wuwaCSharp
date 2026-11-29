using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBlackBoardString : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBlackBoardType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBlackBoardType.Boolean;
			}
			return (EBlackBoardType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Key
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

	public string Value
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

	public static IBlackBoardString GetRootAsIBlackBoardString(ByteBuffer _bb)
	{
		return GetRootAsIBlackBoardString(_bb, default);
	}

	public static IBlackBoardString GetRootAsIBlackBoardString(ByteBuffer _bb, IBlackBoardString obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBlackBoardString __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetValueBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetValueArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IBlackBoardString> CreateIBlackBoardString(FlatBufferBuilder builder, EBlackBoardType Type = EBlackBoardType.Boolean, StringOffset KeyOffset = default(StringOffset), StringOffset ValueOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddValue(builder, ValueOffset);
		AddKey(builder, KeyOffset);
		AddType(builder, Type);
		return EndIBlackBoardString(builder);
	}

	public static void StartIBlackBoardString(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EBlackBoardType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, keyOffset.Value, 0);
	}

	public static void AddValue(FlatBufferBuilder builder, StringOffset valueOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, valueOffset.Value, 0);
	}

	public static Offset<IBlackBoardString> EndIBlackBoardString(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBlackBoardString>(builder.EndTable());
	}

	public IBlackBoardStringT UnPack()
	{
		IBlackBoardStringT blackBoardStringT = new IBlackBoardStringT();
		UnPackTo(blackBoardStringT);
		return blackBoardStringT;
	}

	public void UnPackTo(IBlackBoardStringT _o)
	{
		_o.Type = Type;
		_o.Key = Key;
		_o.Value = Value;
	}

	public static Offset<IBlackBoardString> Pack(FlatBufferBuilder builder, IBlackBoardStringT _o)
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		StringOffset valueOffset = ((_o.Value == null) ? default(StringOffset) : builder.CreateString(_o.Value));
		return CreateIBlackBoardString(builder, _o.Type, keyOffset, valueOffset);
	}
}

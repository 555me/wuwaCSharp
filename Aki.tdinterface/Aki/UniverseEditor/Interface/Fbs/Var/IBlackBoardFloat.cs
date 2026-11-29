using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBlackBoardFloat : IFlatbufferObject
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

	public float Value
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBlackBoardFloat GetRootAsIBlackBoardFloat(ByteBuffer _bb)
	{
		return GetRootAsIBlackBoardFloat(_bb, default);
	}

	public static IBlackBoardFloat GetRootAsIBlackBoardFloat(ByteBuffer _bb, IBlackBoardFloat obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBlackBoardFloat __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IBlackBoardFloat> CreateIBlackBoardFloat(FlatBufferBuilder builder, EBlackBoardType Type = EBlackBoardType.Boolean, StringOffset KeyOffset = default(StringOffset), float Value = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddValue(builder, Value);
		AddKey(builder, KeyOffset);
		AddType(builder, Type);
		return EndIBlackBoardFloat(builder);
	}

	public static void StartIBlackBoardFloat(FlatBufferBuilder builder)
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

	public static void AddValue(FlatBufferBuilder builder, float value)
	{
		builder.AddFloat(2, value, 0.0);
	}

	public static Offset<IBlackBoardFloat> EndIBlackBoardFloat(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBlackBoardFloat>(builder.EndTable());
	}

	public IBlackBoardFloatT UnPack()
	{
		IBlackBoardFloatT blackBoardFloatT = new IBlackBoardFloatT();
		UnPackTo(blackBoardFloatT);
		return blackBoardFloatT;
	}

	public void UnPackTo(IBlackBoardFloatT _o)
	{
		_o.Type = Type;
		_o.Key = Key;
		_o.Value = Value;
	}

	public static Offset<IBlackBoardFloat> Pack(FlatBufferBuilder builder, IBlackBoardFloatT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		return CreateIBlackBoardFloat(builder, _o.Type, keyOffset, _o.Value);
	}
}

using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICipherGameplay : IFlatbufferObject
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

	public string CipherId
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

	public static ICipherGameplay GetRootAsICipherGameplay(ByteBuffer _bb)
	{
		return GetRootAsICipherGameplay(_bb, default);
	}

	public static ICipherGameplay GetRootAsICipherGameplay(ByteBuffer _bb, ICipherGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICipherGameplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCipherIdBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetCipherIdArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICipherGameplay> CreateICipherGameplay(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, StringOffset CipherIdOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCipherId(builder, CipherIdOffset);
		AddType(builder, Type);
		return EndICipherGameplay(builder);
	}

	public static void StartICipherGameplay(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCipherId(FlatBufferBuilder builder, StringOffset cipherIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, cipherIdOffset.Value, 0);
	}

	public static Offset<ICipherGameplay> EndICipherGameplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICipherGameplay>(builder.EndTable());
	}

	public ICipherGameplayT UnPack()
	{
		ICipherGameplayT cipherGameplayT = new ICipherGameplayT();
		UnPackTo(cipherGameplayT);
		return cipherGameplayT;
	}

	public void UnPackTo(ICipherGameplayT _o)
	{
		_o.Type = Type;
		_o.CipherId = CipherId;
	}

	public static Offset<ICipherGameplay> Pack(FlatBufferBuilder builder, ICipherGameplayT _o)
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
		StringOffset cipherIdOffset = ((_o.CipherId == null) ? default(StringOffset) : builder.CreateString(_o.CipherId));
		return CreateICipherGameplay(builder, _o.Type, cipherIdOffset);
	}
}

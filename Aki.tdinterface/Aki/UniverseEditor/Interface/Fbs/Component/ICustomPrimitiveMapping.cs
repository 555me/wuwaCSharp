using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICustomPrimitiveMapping : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string KeyPrefix
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Index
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICustomPrimitiveMapping GetRootAsICustomPrimitiveMapping(ByteBuffer _bb)
	{
		return GetRootAsICustomPrimitiveMapping(_bb, default);
	}

	public static ICustomPrimitiveMapping GetRootAsICustomPrimitiveMapping(ByteBuffer _bb, ICustomPrimitiveMapping obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomPrimitiveMapping __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetKeyPrefixBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetKeyPrefixArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ICustomPrimitiveMapping> CreateICustomPrimitiveMapping(FlatBufferBuilder builder, StringOffset KeyPrefixOffset = default(StringOffset), int Index = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIndex(builder, Index);
		AddKeyPrefix(builder, KeyPrefixOffset);
		return EndICustomPrimitiveMapping(builder);
	}

	public static void StartICustomPrimitiveMapping(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddKeyPrefix(FlatBufferBuilder builder, StringOffset keyPrefixOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, keyPrefixOffset.Value, 0);
	}

	public static void AddIndex(FlatBufferBuilder builder, int index)
	{
		builder.AddInt(1, index, 0);
	}

	public static Offset<ICustomPrimitiveMapping> EndICustomPrimitiveMapping(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomPrimitiveMapping>(builder.EndTable());
	}

	public ICustomPrimitiveMappingT UnPack()
	{
		ICustomPrimitiveMappingT customPrimitiveMappingT = new ICustomPrimitiveMappingT();
		UnPackTo(customPrimitiveMappingT);
		return customPrimitiveMappingT;
	}

	public void UnPackTo(ICustomPrimitiveMappingT _o)
	{
		_o.KeyPrefix = KeyPrefix;
		_o.Index = Index;
	}

	public static Offset<ICustomPrimitiveMapping> Pack(FlatBufferBuilder builder, ICustomPrimitiveMappingT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset keyPrefixOffset = ((_o.KeyPrefix == null) ? default(StringOffset) : builder.CreateString(_o.KeyPrefix));
		return CreateICustomPrimitiveMapping(builder, keyPrefixOffset, _o.Index);
	}
}

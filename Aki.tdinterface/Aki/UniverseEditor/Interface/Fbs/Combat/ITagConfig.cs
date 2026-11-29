using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Combat;

public struct ITagConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Tag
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

	public string Name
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

	public static ITagConfig GetRootAsITagConfig(ByteBuffer _bb)
	{
		return GetRootAsITagConfig(_bb, default);
	}

	public static ITagConfig GetRootAsITagConfig(ByteBuffer _bb, ITagConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITagConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTagBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTagArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ITagConfig> CreateITagConfig(FlatBufferBuilder builder, StringOffset TagOffset = default(StringOffset), StringOffset NameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddName(builder, NameOffset);
		AddTag(builder, TagOffset);
		return EndITagConfig(builder);
	}

	public static void StartITagConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTag(FlatBufferBuilder builder, StringOffset tagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tagOffset.Value, 0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nameOffset.Value, 0);
	}

	public static Offset<ITagConfig> EndITagConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITagConfig>(builder.EndTable());
	}

	public ITagConfigT UnPack()
	{
		ITagConfigT tagConfigT = new ITagConfigT();
		UnPackTo(tagConfigT);
		return tagConfigT;
	}

	public void UnPackTo(ITagConfigT _o)
	{
		_o.Tag = Tag;
		_o.Name = Name;
	}

	public static Offset<ITagConfig> Pack(FlatBufferBuilder builder, ITagConfigT _o)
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
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tagOffset = ((_o.Tag == null) ? default(StringOffset) : builder.CreateString(_o.Tag));
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		return CreateITagConfig(builder, tagOffset, nameOffset);
	}
}

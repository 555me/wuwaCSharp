using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICustomJson : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Name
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

	public string JsonString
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

	public static ICustomJson GetRootAsICustomJson(ByteBuffer _bb)
	{
		return GetRootAsICustomJson(_bb, default);
	}

	public static ICustomJson GetRootAsICustomJson(ByteBuffer _bb, ICustomJson obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomJson __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetJsonStringBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetJsonStringArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICustomJson> CreateICustomJson(FlatBufferBuilder builder, StringOffset NameOffset = default(StringOffset), StringOffset JsonStringOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddJsonString(builder, JsonStringOffset);
		AddName(builder, NameOffset);
		return EndICustomJson(builder);
	}

	public static void StartICustomJson(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, nameOffset.Value, 0);
	}

	public static void AddJsonString(FlatBufferBuilder builder, StringOffset jsonStringOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, jsonStringOffset.Value, 0);
	}

	public static Offset<ICustomJson> EndICustomJson(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomJson>(builder.EndTable());
	}

	public ICustomJsonT UnPack()
	{
		ICustomJsonT customJsonT = new ICustomJsonT();
		UnPackTo(customJsonT);
		return customJsonT;
	}

	public void UnPackTo(ICustomJsonT _o)
	{
		_o.Name = Name;
		_o.JsonString = JsonString;
	}

	public static Offset<ICustomJson> Pack(FlatBufferBuilder builder, ICustomJsonT _o)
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
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		StringOffset jsonStringOffset = ((_o.JsonString == null) ? default(StringOffset) : builder.CreateString(_o.JsonString));
		return CreateICustomJson(builder, nameOffset, jsonStringOffset);
	}
}

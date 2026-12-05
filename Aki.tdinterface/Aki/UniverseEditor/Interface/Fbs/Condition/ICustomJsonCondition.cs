using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICustomJsonCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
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

	public string JsonString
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

	public static ICustomJsonCondition GetRootAsICustomJsonCondition(ByteBuffer _bb)
	{
		return GetRootAsICustomJsonCondition(_bb, default);
	}

	public static ICustomJsonCondition GetRootAsICustomJsonCondition(ByteBuffer _bb, ICustomJsonCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomJsonCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetJsonStringBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetJsonStringArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ICustomJsonCondition> CreateICustomJsonCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, StringOffset NameOffset = default(StringOffset), StringOffset JsonStringOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddJsonString(builder, JsonStringOffset);
		AddName(builder, NameOffset);
		AddType(builder, Type);
		return EndICustomJsonCondition(builder);
	}

	public static void StartICustomJsonCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nameOffset.Value, 0);
	}

	public static void AddJsonString(FlatBufferBuilder builder, StringOffset jsonStringOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, jsonStringOffset.Value, 0);
	}

	public static Offset<ICustomJsonCondition> EndICustomJsonCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomJsonCondition>(builder.EndTable());
	}

	public ICustomJsonConditionT UnPack()
	{
		ICustomJsonConditionT customJsonConditionT = new ICustomJsonConditionT();
		UnPackTo(customJsonConditionT);
		return customJsonConditionT;
	}

	public void UnPackTo(ICustomJsonConditionT _o)
	{
		_o.Type = Type;
		_o.Name = Name;
		_o.JsonString = JsonString;
	}

	public static Offset<ICustomJsonCondition> Pack(FlatBufferBuilder builder, ICustomJsonConditionT _o)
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
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		StringOffset jsonStringOffset = ((_o.JsonString == null) ? default(StringOffset) : builder.CreateString(_o.JsonString));
		return CreateICustomJsonCondition(builder, _o.Type, nameOffset, jsonStringOffset);
	}
}

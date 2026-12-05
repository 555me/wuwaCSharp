using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IGmConfigItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string CnName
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

	public EGmType GmType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EGmType.Quest;
			}
			return (EGmType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EGmSubType GmSubType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EGmSubType.Process;
			}
			return (EGmSubType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TParseType ParseType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TParseType.Client;
			}
			return (TParseType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Code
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

	public bool Hide
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGmConfigItem GetRootAsIGmConfigItem(ByteBuffer _bb)
	{
		return GetRootAsIGmConfigItem(_bb, default);
	}

	public static IGmConfigItem GetRootAsIGmConfigItem(ByteBuffer _bb, IGmConfigItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGmConfigItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCnNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetCnNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetCodeBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetCodeArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IGmConfigItem> CreateIGmConfigItem(FlatBufferBuilder builder, StringOffset CnNameOffset = default(StringOffset), EGmType GmType = EGmType.Quest, EGmSubType GmSubType = EGmSubType.Process, TParseType ParseType = TParseType.Client, StringOffset CodeOffset = default(StringOffset), bool Hide = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddCode(builder, CodeOffset);
		AddCnName(builder, CnNameOffset);
		AddNullMask(builder, NullMask);
		AddHide(builder, Hide);
		AddParseType(builder, ParseType);
		AddGmSubType(builder, GmSubType);
		AddGmType(builder, GmType);
		return EndIGmConfigItem(builder);
	}

	public static void StartIGmConfigItem(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddCnName(FlatBufferBuilder builder, StringOffset cnNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, cnNameOffset.Value, 0);
	}

	public static void AddGmType(FlatBufferBuilder builder, EGmType gmType)
	{
		builder.AddByte(1, (byte)gmType, (byte)0);
	}

	public static void AddGmSubType(FlatBufferBuilder builder, EGmSubType gmSubType)
	{
		builder.AddByte(2, (byte)gmSubType, (byte)0);
	}

	public static void AddParseType(FlatBufferBuilder builder, TParseType parseType)
	{
		builder.AddByte(3, (byte)parseType, (byte)0);
	}

	public static void AddCode(FlatBufferBuilder builder, StringOffset codeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, codeOffset.Value, 0);
	}

	public static void AddHide(FlatBufferBuilder builder, bool hide)
	{
		builder.AddBool(5, hide, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IGmConfigItem> EndIGmConfigItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGmConfigItem>(builder.EndTable());
	}

	public IGmConfigItemT UnPack()
	{
		IGmConfigItemT gmConfigItemT = new IGmConfigItemT();
		UnPackTo(gmConfigItemT);
		return gmConfigItemT;
	}

	public void UnPackTo(IGmConfigItemT _o)
	{
		_o.CnName = CnName;
		_o.GmType = GmType;
		_o.GmSubType = GmSubType;
		_o.ParseType = ParseType;
		_o.Code = Code;
		_o.Hide = Hide;
		_o.NullMask = NullMask;
	}

	public static Offset<IGmConfigItem> Pack(FlatBufferBuilder builder, IGmConfigItemT _o)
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
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset cnNameOffset = ((_o.CnName == null) ? default(StringOffset) : builder.CreateString(_o.CnName));
		StringOffset codeOffset = ((_o.Code == null) ? default(StringOffset) : builder.CreateString(_o.Code));
		return CreateIGmConfigItem(builder, cnNameOffset, _o.GmType, _o.GmSubType, _o.ParseType, codeOffset, _o.Hide, _o.NullMask);
	}
}

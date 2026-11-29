using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IGlobalVarRef : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVar Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVar.Boolean;
			}
			return (EVar)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVarRefSource Source
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EVarRefSource.Constant;
			}
			return (EVarRefSource)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Keyword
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

	public static IGlobalVarRef GetRootAsIGlobalVarRef(ByteBuffer _bb)
	{
		return GetRootAsIGlobalVarRef(_bb, default);
	}

	public static IGlobalVarRef GetRootAsIGlobalVarRef(ByteBuffer _bb, IGlobalVarRef obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGlobalVarRef __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetKeywordBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetKeywordArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IGlobalVarRef> CreateIGlobalVarRef(FlatBufferBuilder builder, EVar Type = EVar.Boolean, EVarRefSource Source = EVarRefSource.Constant, StringOffset KeywordOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddKeyword(builder, KeywordOffset);
		AddSource(builder, Source);
		AddType(builder, Type);
		return EndIGlobalVarRef(builder);
	}

	public static void StartIGlobalVarRef(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EVar type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSource(FlatBufferBuilder builder, EVarRefSource source)
	{
		builder.AddByte(1, (byte)source, (byte)0);
	}

	public static void AddKeyword(FlatBufferBuilder builder, StringOffset keywordOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, keywordOffset.Value, 0);
	}

	public static Offset<IGlobalVarRef> EndIGlobalVarRef(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGlobalVarRef>(builder.EndTable());
	}

	public IGlobalVarRefT UnPack()
	{
		IGlobalVarRefT globalVarRefT = new IGlobalVarRefT();
		UnPackTo(globalVarRefT);
		return globalVarRefT;
	}

	public void UnPackTo(IGlobalVarRefT _o)
	{
		_o.Type = Type;
		_o.Source = Source;
		_o.Keyword = Keyword;
	}

	public static Offset<IGlobalVarRef> Pack(FlatBufferBuilder builder, IGlobalVarRefT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset keywordOffset = ((_o.Keyword == null) ? default(StringOffset) : builder.CreateString(_o.Keyword));
		return CreateIGlobalVarRef(builder, _o.Type, _o.Source, keywordOffset);
	}
}

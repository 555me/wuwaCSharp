using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInstrumentKeyAttribute : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string FundamentalToneAssetPath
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

	public string OverToneAssetPath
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

	public string TextureAssetPath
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

	public static IInstrumentKeyAttribute GetRootAsIInstrumentKeyAttribute(ByteBuffer _bb)
	{
		return GetRootAsIInstrumentKeyAttribute(_bb, default);
	}

	public static IInstrumentKeyAttribute GetRootAsIInstrumentKeyAttribute(ByteBuffer _bb, IInstrumentKeyAttribute obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInstrumentKeyAttribute __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetFundamentalToneAssetPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetFundamentalToneAssetPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetOverToneAssetPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetOverToneAssetPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetTextureAssetPathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTextureAssetPathArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IInstrumentKeyAttribute> CreateIInstrumentKeyAttribute(FlatBufferBuilder builder, StringOffset FundamentalToneAssetPathOffset = default(StringOffset), StringOffset OverToneAssetPathOffset = default(StringOffset), StringOffset TextureAssetPathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTextureAssetPath(builder, TextureAssetPathOffset);
		AddOverToneAssetPath(builder, OverToneAssetPathOffset);
		AddFundamentalToneAssetPath(builder, FundamentalToneAssetPathOffset);
		return EndIInstrumentKeyAttribute(builder);
	}

	public static void StartIInstrumentKeyAttribute(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddFundamentalToneAssetPath(FlatBufferBuilder builder, StringOffset fundamentalToneAssetPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, fundamentalToneAssetPathOffset.Value, 0);
	}

	public static void AddOverToneAssetPath(FlatBufferBuilder builder, StringOffset overToneAssetPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, overToneAssetPathOffset.Value, 0);
	}

	public static void AddTextureAssetPath(FlatBufferBuilder builder, StringOffset textureAssetPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, textureAssetPathOffset.Value, 0);
	}

	public static Offset<IInstrumentKeyAttribute> EndIInstrumentKeyAttribute(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInstrumentKeyAttribute>(builder.EndTable());
	}

	public IInstrumentKeyAttributeT UnPack()
	{
		IInstrumentKeyAttributeT instrumentKeyAttributeT = new IInstrumentKeyAttributeT();
		UnPackTo(instrumentKeyAttributeT);
		return instrumentKeyAttributeT;
	}

	public void UnPackTo(IInstrumentKeyAttributeT _o)
	{
		_o.FundamentalToneAssetPath = FundamentalToneAssetPath;
		_o.OverToneAssetPath = OverToneAssetPath;
		_o.TextureAssetPath = TextureAssetPath;
	}

	public static Offset<IInstrumentKeyAttribute> Pack(FlatBufferBuilder builder, IInstrumentKeyAttributeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset fundamentalToneAssetPathOffset = ((_o.FundamentalToneAssetPath == null) ? default(StringOffset) : builder.CreateString(_o.FundamentalToneAssetPath));
		StringOffset overToneAssetPathOffset = ((_o.OverToneAssetPath == null) ? default(StringOffset) : builder.CreateString(_o.OverToneAssetPath));
		StringOffset textureAssetPathOffset = ((_o.TextureAssetPath == null) ? default(StringOffset) : builder.CreateString(_o.TextureAssetPath));
		return CreateIInstrumentKeyAttribute(builder, fundamentalToneAssetPathOffset, overToneAssetPathOffset, textureAssetPathOffset);
	}
}

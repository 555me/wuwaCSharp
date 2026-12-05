using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IColorMapData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Key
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

	public IColor? Color
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IColor).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IColorMapData GetRootAsIColorMapData(ByteBuffer _bb)
	{
		return GetRootAsIColorMapData(_bb, default);
	}

	public static IColorMapData GetRootAsIColorMapData(ByteBuffer _bb, IColorMapData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IColorMapData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetKeyArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IColorMapData> CreateIColorMapData(FlatBufferBuilder builder, StringOffset KeyOffset = default(StringOffset), Offset<IColor> ColorOffset = default(Offset<IColor>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddColor(builder, ColorOffset);
		AddKey(builder, KeyOffset);
		return EndIColorMapData(builder);
	}

	public static void StartIColorMapData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, keyOffset.Value, 0);
	}

	public static void AddColor(FlatBufferBuilder builder, Offset<IColor> colorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, colorOffset.Value, 0);
	}

	public static Offset<IColorMapData> EndIColorMapData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IColorMapData>(builder.EndTable());
	}

	public IColorMapDataT UnPack()
	{
		IColorMapDataT colorMapDataT = new IColorMapDataT();
		UnPackTo(colorMapDataT);
		return colorMapDataT;
	}

	public void UnPackTo(IColorMapDataT _o)
	{
		_o.Key = Key;
		_o.Color = (Color.HasValue ? Color.Value.UnPack() : null);
	}

	public static Offset<IColorMapData> Pack(FlatBufferBuilder builder, IColorMapDataT _o)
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		Offset<IColor> colorOffset = ((_o.Color == null) ? default(Offset<IColor>) : IColor.Pack(builder, _o.Color));
		return CreateIColorMapData(builder, keyOffset, colorOffset);
	}
}

using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IScaleMapData : IFlatbufferObject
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

	public float Scale
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IScaleMapData GetRootAsIScaleMapData(ByteBuffer _bb)
	{
		return GetRootAsIScaleMapData(_bb, default);
	}

	public static IScaleMapData GetRootAsIScaleMapData(ByteBuffer _bb, IScaleMapData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IScaleMapData __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IScaleMapData> CreateIScaleMapData(FlatBufferBuilder builder, StringOffset KeyOffset = default(StringOffset), float Scale = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddScale(builder, Scale);
		AddKey(builder, KeyOffset);
		return EndIScaleMapData(builder);
	}

	public static void StartIScaleMapData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, keyOffset.Value, 0);
	}

	public static void AddScale(FlatBufferBuilder builder, float scale)
	{
		builder.AddFloat(1, scale, 0.0);
	}

	public static Offset<IScaleMapData> EndIScaleMapData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IScaleMapData>(builder.EndTable());
	}

	public IScaleMapDataT UnPack()
	{
		IScaleMapDataT scaleMapDataT = new IScaleMapDataT();
		UnPackTo(scaleMapDataT);
		return scaleMapDataT;
	}

	public void UnPackTo(IScaleMapDataT _o)
	{
		_o.Key = Key;
		_o.Scale = Scale;
	}

	public static Offset<IScaleMapData> Pack(FlatBufferBuilder builder, IScaleMapDataT _o)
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
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		return CreateIScaleMapData(builder, keyOffset, _o.Scale);
	}
}

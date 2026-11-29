using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISlopeSlidePerformStart : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESlidePerformType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESlidePerformType.SlopeSlide;
			}
			return (ESlidePerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string SlopeSlidePerformDaPath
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

	public static ISlopeSlidePerformStart GetRootAsISlopeSlidePerformStart(ByteBuffer _bb)
	{
		return GetRootAsISlopeSlidePerformStart(_bb, default);
	}

	public static ISlopeSlidePerformStart GetRootAsISlopeSlidePerformStart(ByteBuffer _bb, ISlopeSlidePerformStart obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISlopeSlidePerformStart __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSlopeSlidePerformDaPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSlopeSlidePerformDaPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ISlopeSlidePerformStart> CreateISlopeSlidePerformStart(FlatBufferBuilder builder, ESlidePerformType Type = ESlidePerformType.SlopeSlide, StringOffset SlopeSlidePerformDaPathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSlopeSlidePerformDaPath(builder, SlopeSlidePerformDaPathOffset);
		AddType(builder, Type);
		return EndISlopeSlidePerformStart(builder);
	}

	public static void StartISlopeSlidePerformStart(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESlidePerformType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSlopeSlidePerformDaPath(FlatBufferBuilder builder, StringOffset slopeSlidePerformDaPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, slopeSlidePerformDaPathOffset.Value, 0);
	}

	public static Offset<ISlopeSlidePerformStart> EndISlopeSlidePerformStart(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISlopeSlidePerformStart>(builder.EndTable());
	}

	public ISlopeSlidePerformStartT UnPack()
	{
		ISlopeSlidePerformStartT slopeSlidePerformStartT = new ISlopeSlidePerformStartT();
		UnPackTo(slopeSlidePerformStartT);
		return slopeSlidePerformStartT;
	}

	public void UnPackTo(ISlopeSlidePerformStartT _o)
	{
		_o.Type = Type;
		_o.SlopeSlidePerformDaPath = SlopeSlidePerformDaPath;
	}

	public static Offset<ISlopeSlidePerformStart> Pack(FlatBufferBuilder builder, ISlopeSlidePerformStartT _o)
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
		StringOffset slopeSlidePerformDaPathOffset = ((_o.SlopeSlidePerformDaPath == null) ? default(StringOffset) : builder.CreateString(_o.SlopeSlidePerformDaPath));
		return CreateISlopeSlidePerformStart(builder, _o.Type, slopeSlidePerformDaPathOffset);
	}
}

using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IAvgInterjection : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Word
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

	public string AkEvent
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

	public static IAvgInterjection GetRootAsIAvgInterjection(ByteBuffer _bb)
	{
		return GetRootAsIAvgInterjection(_bb, default);
	}

	public static IAvgInterjection GetRootAsIAvgInterjection(ByteBuffer _bb, IAvgInterjection obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAvgInterjection __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetWordBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetWordArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetAkEventBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetAkEventArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IAvgInterjection> CreateIAvgInterjection(FlatBufferBuilder builder, StringOffset WordOffset = default(StringOffset), StringOffset AkEventOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAkEvent(builder, AkEventOffset);
		AddWord(builder, WordOffset);
		return EndIAvgInterjection(builder);
	}

	public static void StartIAvgInterjection(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddWord(FlatBufferBuilder builder, StringOffset wordOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, wordOffset.Value, 0);
	}

	public static void AddAkEvent(FlatBufferBuilder builder, StringOffset akEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, akEventOffset.Value, 0);
	}

	public static Offset<IAvgInterjection> EndIAvgInterjection(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAvgInterjection>(builder.EndTable());
	}

	public IAvgInterjectionT UnPack()
	{
		IAvgInterjectionT avgInterjectionT = new IAvgInterjectionT();
		UnPackTo(avgInterjectionT);
		return avgInterjectionT;
	}

	public void UnPackTo(IAvgInterjectionT _o)
	{
		_o.Word = Word;
		_o.AkEvent = AkEvent;
	}

	public static Offset<IAvgInterjection> Pack(FlatBufferBuilder builder, IAvgInterjectionT _o)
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
		StringOffset wordOffset = ((_o.Word == null) ? default(StringOffset) : builder.CreateString(_o.Word));
		StringOffset akEventOffset = ((_o.AkEvent == null) ? default(StringOffset) : builder.CreateString(_o.AkEvent));
		return CreateIAvgInterjection(builder, wordOffset, akEventOffset);
	}
}

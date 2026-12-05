using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IShowTalkOutline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TextId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string TidOutline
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

	public string PlotLineKey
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

	public static IShowTalkOutline GetRootAsIShowTalkOutline(ByteBuffer _bb)
	{
		return GetRootAsIShowTalkOutline(_bb, default);
	}

	public static IShowTalkOutline GetRootAsIShowTalkOutline(ByteBuffer _bb, IShowTalkOutline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTalkOutline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidOutlineBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidOutlineArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetPlotLineKeyBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetPlotLineKeyArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IShowTalkOutline> CreateIShowTalkOutline(FlatBufferBuilder builder, int TextId = 0, StringOffset TidOutlineOffset = default(StringOffset), StringOffset PlotLineKeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPlotLineKey(builder, PlotLineKeyOffset);
		AddTidOutline(builder, TidOutlineOffset);
		AddTextId(builder, TextId);
		return EndIShowTalkOutline(builder);
	}

	public static void StartIShowTalkOutline(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTextId(FlatBufferBuilder builder, int textId)
	{
		builder.AddInt(0, textId, 0);
	}

	public static void AddTidOutline(FlatBufferBuilder builder, StringOffset tidOutlineOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidOutlineOffset.Value, 0);
	}

	public static void AddPlotLineKey(FlatBufferBuilder builder, StringOffset plotLineKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, plotLineKeyOffset.Value, 0);
	}

	public static Offset<IShowTalkOutline> EndIShowTalkOutline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTalkOutline>(builder.EndTable());
	}

	public IShowTalkOutlineT UnPack()
	{
		IShowTalkOutlineT showTalkOutlineT = new IShowTalkOutlineT();
		UnPackTo(showTalkOutlineT);
		return showTalkOutlineT;
	}

	public void UnPackTo(IShowTalkOutlineT _o)
	{
		_o.TextId = TextId;
		_o.TidOutline = TidOutline;
		_o.PlotLineKey = PlotLineKey;
	}

	public static Offset<IShowTalkOutline> Pack(FlatBufferBuilder builder, IShowTalkOutlineT _o)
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
		StringOffset tidOutlineOffset = ((_o.TidOutline == null) ? default(StringOffset) : builder.CreateString(_o.TidOutline));
		StringOffset plotLineKeyOffset = ((_o.PlotLineKey == null) ? default(StringOffset) : builder.CreateString(_o.PlotLineKey));
		return CreateIShowTalkOutline(builder, _o.TextId, tidOutlineOffset, plotLineKeyOffset);
	}
}

using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IShowCenterText : IFlatbufferObject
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

	public string TidCenterText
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

	public float TotalTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ITextStyle? TextStyle
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ITextStyle).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string BgImageId
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsMulLine
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsManualNext
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsCancelAutoLine
	{
		get
		{
			int num = __p.__offset(20);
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
			int num = __p.__offset(22);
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

	public static IShowCenterText GetRootAsIShowCenterText(ByteBuffer _bb)
	{
		return GetRootAsIShowCenterText(_bb, default);
	}

	public static IShowCenterText GetRootAsIShowCenterText(ByteBuffer _bb, IShowCenterText obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowCenterText __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidCenterTextBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidCenterTextArray()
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

	public Span<byte> GetBgImageIdBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetBgImageIdArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public static Offset<IShowCenterText> CreateIShowCenterText(FlatBufferBuilder builder, int TextId = 0, StringOffset TidCenterTextOffset = default(StringOffset), StringOffset PlotLineKeyOffset = default(StringOffset), float TotalTime = 0f, Offset<ITextStyle> TextStyleOffset = default(Offset<ITextStyle>), StringOffset BgImageIdOffset = default(StringOffset), bool IsMulLine = false, bool IsManualNext = false, bool IsCancelAutoLine = false, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddBgImageId(builder, BgImageIdOffset);
		AddTextStyle(builder, TextStyleOffset);
		AddTotalTime(builder, TotalTime);
		AddPlotLineKey(builder, PlotLineKeyOffset);
		AddTidCenterText(builder, TidCenterTextOffset);
		AddTextId(builder, TextId);
		AddNullMask(builder, NullMask);
		AddIsCancelAutoLine(builder, IsCancelAutoLine);
		AddIsManualNext(builder, IsManualNext);
		AddIsMulLine(builder, IsMulLine);
		return EndIShowCenterText(builder);
	}

	public static void StartIShowCenterText(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddTextId(FlatBufferBuilder builder, int textId)
	{
		builder.AddInt(0, textId, 0);
	}

	public static void AddTidCenterText(FlatBufferBuilder builder, StringOffset tidCenterTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidCenterTextOffset.Value, 0);
	}

	public static void AddPlotLineKey(FlatBufferBuilder builder, StringOffset plotLineKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, plotLineKeyOffset.Value, 0);
	}

	public static void AddTotalTime(FlatBufferBuilder builder, float totalTime)
	{
		builder.AddFloat(3, totalTime, 0.0);
	}

	public static void AddTextStyle(FlatBufferBuilder builder, Offset<ITextStyle> textStyleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, textStyleOffset.Value, 0);
	}

	public static void AddBgImageId(FlatBufferBuilder builder, StringOffset bgImageIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, bgImageIdOffset.Value, 0);
	}

	public static void AddIsMulLine(FlatBufferBuilder builder, bool isMulLine)
	{
		builder.AddBool(6, isMulLine, false);
	}

	public static void AddIsManualNext(FlatBufferBuilder builder, bool isManualNext)
	{
		builder.AddBool(7, isManualNext, false);
	}

	public static void AddIsCancelAutoLine(FlatBufferBuilder builder, bool isCancelAutoLine)
	{
		builder.AddBool(8, isCancelAutoLine, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IShowCenterText> EndIShowCenterText(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowCenterText>(builder.EndTable());
	}

	public IShowCenterTextT UnPack()
	{
		IShowCenterTextT showCenterTextT = new IShowCenterTextT();
		UnPackTo(showCenterTextT);
		return showCenterTextT;
	}

	public void UnPackTo(IShowCenterTextT _o)
	{
		_o.TextId = TextId;
		_o.TidCenterText = TidCenterText;
		_o.PlotLineKey = PlotLineKey;
		_o.TotalTime = TotalTime;
		_o.TextStyle = (TextStyle.HasValue ? TextStyle.Value.UnPack() : null);
		_o.BgImageId = BgImageId;
		_o.IsMulLine = IsMulLine;
		_o.IsManualNext = IsManualNext;
		_o.IsCancelAutoLine = IsCancelAutoLine;
		_o.NullMask = NullMask;
	}

	public static Offset<IShowCenterText> Pack(FlatBufferBuilder builder, IShowCenterTextT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidCenterTextOffset = ((_o.TidCenterText == null) ? default(StringOffset) : builder.CreateString(_o.TidCenterText));
		StringOffset plotLineKeyOffset = ((_o.PlotLineKey == null) ? default(StringOffset) : builder.CreateString(_o.PlotLineKey));
		Offset<ITextStyle> textStyleOffset = ((_o.TextStyle == null) ? default(Offset<ITextStyle>) : ITextStyle.Pack(builder, _o.TextStyle));
		StringOffset bgImageIdOffset = ((_o.BgImageId == null) ? default(StringOffset) : builder.CreateString(_o.BgImageId));
		return CreateIShowCenterText(builder, _o.TextId, tidCenterTextOffset, plotLineKeyOffset, _o.TotalTime, textStyleOffset, bgImageIdOffset, _o.IsMulLine, _o.IsManualNext, _o.IsCancelAutoLine, _o.NullMask);
	}
}

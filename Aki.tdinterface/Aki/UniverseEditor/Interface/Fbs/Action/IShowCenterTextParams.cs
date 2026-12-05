using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IShowCenterTextParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float TotalTime
	{
		get
		{
			int num = __p.__offset(4);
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
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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

	public static IShowCenterTextParams GetRootAsIShowCenterTextParams(ByteBuffer _bb)
	{
		return GetRootAsIShowCenterTextParams(_bb, default);
	}

	public static IShowCenterTextParams GetRootAsIShowCenterTextParams(ByteBuffer _bb, IShowCenterTextParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowCenterTextParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBgImageIdBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetBgImageIdArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IShowCenterTextParams> CreateIShowCenterTextParams(FlatBufferBuilder builder, float TotalTime = 0f, Offset<ITextStyle> TextStyleOffset = default(Offset<ITextStyle>), StringOffset BgImageIdOffset = default(StringOffset), bool IsMulLine = false, bool IsManualNext = false, bool IsCancelAutoLine = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddBgImageId(builder, BgImageIdOffset);
		AddTextStyle(builder, TextStyleOffset);
		AddTotalTime(builder, TotalTime);
		AddNullMask(builder, NullMask);
		AddIsCancelAutoLine(builder, IsCancelAutoLine);
		AddIsManualNext(builder, IsManualNext);
		AddIsMulLine(builder, IsMulLine);
		return EndIShowCenterTextParams(builder);
	}

	public static void StartIShowCenterTextParams(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddTotalTime(FlatBufferBuilder builder, float totalTime)
	{
		builder.AddFloat(0, totalTime, 0.0);
	}

	public static void AddTextStyle(FlatBufferBuilder builder, Offset<ITextStyle> textStyleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, textStyleOffset.Value, 0);
	}

	public static void AddBgImageId(FlatBufferBuilder builder, StringOffset bgImageIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, bgImageIdOffset.Value, 0);
	}

	public static void AddIsMulLine(FlatBufferBuilder builder, bool isMulLine)
	{
		builder.AddBool(3, isMulLine, false);
	}

	public static void AddIsManualNext(FlatBufferBuilder builder, bool isManualNext)
	{
		builder.AddBool(4, isManualNext, false);
	}

	public static void AddIsCancelAutoLine(FlatBufferBuilder builder, bool isCancelAutoLine)
	{
		builder.AddBool(5, isCancelAutoLine, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IShowCenterTextParams> EndIShowCenterTextParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowCenterTextParams>(builder.EndTable());
	}

	public IShowCenterTextParamsT UnPack()
	{
		IShowCenterTextParamsT showCenterTextParamsT = new IShowCenterTextParamsT();
		UnPackTo(showCenterTextParamsT);
		return showCenterTextParamsT;
	}

	public void UnPackTo(IShowCenterTextParamsT _o)
	{
		_o.TotalTime = TotalTime;
		_o.TextStyle = (TextStyle.HasValue ? TextStyle.Value.UnPack() : null);
		_o.BgImageId = BgImageId;
		_o.IsMulLine = IsMulLine;
		_o.IsManualNext = IsManualNext;
		_o.IsCancelAutoLine = IsCancelAutoLine;
		_o.NullMask = NullMask;
	}

	public static Offset<IShowCenterTextParams> Pack(FlatBufferBuilder builder, IShowCenterTextParamsT _o)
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
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITextStyle> textStyleOffset = ((_o.TextStyle == null) ? default(Offset<ITextStyle>) : ITextStyle.Pack(builder, _o.TextStyle));
		StringOffset bgImageIdOffset = ((_o.BgImageId == null) ? default(StringOffset) : builder.CreateString(_o.BgImageId));
		return CreateIShowCenterTextParams(builder, _o.TotalTime, textStyleOffset, bgImageIdOffset, _o.IsMulLine, _o.IsManualNext, _o.IsCancelAutoLine, _o.NullMask);
	}
}

using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowTextConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Text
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

	public string PlotLineKey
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

	public string StringKey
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

	public int FlowListId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsNoPlotText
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IFlowTextConfig GetRootAsIFlowTextConfig(ByteBuffer _bb)
	{
		return GetRootAsIFlowTextConfig(_bb, default);
	}

	public static IFlowTextConfig GetRootAsIFlowTextConfig(ByteBuffer _bb, IFlowTextConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowTextConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTextBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTextArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetPlotLineKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetPlotLineKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetStringKeyBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetStringKeyArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IFlowTextConfig> CreateIFlowTextConfig(FlatBufferBuilder builder, StringOffset TextOffset = default(StringOffset), StringOffset PlotLineKeyOffset = default(StringOffset), StringOffset StringKeyOffset = default(StringOffset), int FlowListId = 0, bool IsNoPlotText = false, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddFlowListId(builder, FlowListId);
		AddStringKey(builder, StringKeyOffset);
		AddPlotLineKey(builder, PlotLineKeyOffset);
		AddText(builder, TextOffset);
		AddNullMask(builder, NullMask);
		AddIsNoPlotText(builder, IsNoPlotText);
		return EndIFlowTextConfig(builder);
	}

	public static void StartIFlowTextConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddText(FlatBufferBuilder builder, StringOffset textOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, textOffset.Value, 0);
	}

	public static void AddPlotLineKey(FlatBufferBuilder builder, StringOffset plotLineKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, plotLineKeyOffset.Value, 0);
	}

	public static void AddStringKey(FlatBufferBuilder builder, StringOffset stringKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, stringKeyOffset.Value, 0);
	}

	public static void AddFlowListId(FlatBufferBuilder builder, int flowListId)
	{
		builder.AddInt(3, flowListId, 0);
	}

	public static void AddIsNoPlotText(FlatBufferBuilder builder, bool isNoPlotText)
	{
		builder.AddBool(4, isNoPlotText, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IFlowTextConfig> EndIFlowTextConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowTextConfig>(builder.EndTable());
	}

	public IFlowTextConfigT UnPack()
	{
		IFlowTextConfigT flowTextConfigT = new IFlowTextConfigT();
		UnPackTo(flowTextConfigT);
		return flowTextConfigT;
	}

	public void UnPackTo(IFlowTextConfigT _o)
	{
		_o.Text = Text;
		_o.PlotLineKey = PlotLineKey;
		_o.StringKey = StringKey;
		_o.FlowListId = FlowListId;
		_o.IsNoPlotText = IsNoPlotText;
		_o.NullMask = NullMask;
	}

	public static Offset<IFlowTextConfig> Pack(FlatBufferBuilder builder, IFlowTextConfigT _o)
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
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset textOffset = ((_o.Text == null) ? default(StringOffset) : builder.CreateString(_o.Text));
		StringOffset plotLineKeyOffset = ((_o.PlotLineKey == null) ? default(StringOffset) : builder.CreateString(_o.PlotLineKey));
		StringOffset stringKeyOffset = ((_o.StringKey == null) ? default(StringOffset) : builder.CreateString(_o.StringKey));
		return CreateIFlowTextConfig(builder, textOffset, plotLineKeyOffset, stringKeyOffset, _o.FlowListId, _o.IsNoPlotText, _o.NullMask);
	}
}

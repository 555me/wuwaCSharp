using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPlotHandBookNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidTip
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

	public IFlowStateIndex? Flow
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowStateIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsHideUi
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlotHandBookNode GetRootAsIPlotHandBookNode(ByteBuffer _bb)
	{
		return GetRootAsIPlotHandBookNode(_bb, default);
	}

	public static IPlotHandBookNode GetRootAsIPlotHandBookNode(ByteBuffer _bb, IPlotHandBookNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlotHandBookNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidTipBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTidTipArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IPlotHandBookNode> CreateIPlotHandBookNode(FlatBufferBuilder builder, StringOffset TidTipOffset = default(StringOffset), Offset<IFlowStateIndex> FlowOffset = default(Offset<IFlowStateIndex>), bool IsHideUi = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFlow(builder, FlowOffset);
		AddTidTip(builder, TidTipOffset);
		AddIsHideUi(builder, IsHideUi);
		return EndIPlotHandBookNode(builder);
	}

	public static void StartIPlotHandBookNode(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTidTip(FlatBufferBuilder builder, StringOffset tidTipOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tidTipOffset.Value, 0);
	}

	public static void AddFlow(FlatBufferBuilder builder, Offset<IFlowStateIndex> flowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, flowOffset.Value, 0);
	}

	public static void AddIsHideUi(FlatBufferBuilder builder, bool isHideUi)
	{
		builder.AddBool(2, isHideUi, false);
	}

	public static Offset<IPlotHandBookNode> EndIPlotHandBookNode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlotHandBookNode>(builder.EndTable());
	}

	public IPlotHandBookNodeT UnPack()
	{
		IPlotHandBookNodeT plotHandBookNodeT = new IPlotHandBookNodeT();
		UnPackTo(plotHandBookNodeT);
		return plotHandBookNodeT;
	}

	public void UnPackTo(IPlotHandBookNodeT _o)
	{
		_o.TidTip = TidTip;
		_o.Flow = (Flow.HasValue ? Flow.Value.UnPack() : null);
		_o.IsHideUi = IsHideUi;
	}

	public static Offset<IPlotHandBookNode> Pack(FlatBufferBuilder builder, IPlotHandBookNodeT _o)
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
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidTipOffset = ((_o.TidTip == null) ? default(StringOffset) : builder.CreateString(_o.TidTip));
		Offset<IFlowStateIndex> flowOffset = ((_o.Flow == null) ? default(Offset<IFlowStateIndex>) : IFlowStateIndex.Pack(builder, _o.Flow));
		return CreateIPlotHandBookNode(builder, tidTipOffset, flowOffset, _o.IsHideUi);
	}
}

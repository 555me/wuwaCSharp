using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public struct IPlotPosFlowState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IFlowStateIndex? Flow
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowStateIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? Pos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlotPosFlowState GetRootAsIPlotPosFlowState(ByteBuffer _bb)
	{
		return GetRootAsIPlotPosFlowState(_bb, default);
	}

	public static IPlotPosFlowState GetRootAsIPlotPosFlowState(ByteBuffer _bb, IPlotPosFlowState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlotPosFlowState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlotPosFlowState> CreateIPlotPosFlowState(FlatBufferBuilder builder, Offset<IFlowStateIndex> FlowOffset = default(Offset<IFlowStateIndex>), Offset<IVectorInfo> PosOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPos(builder, PosOffset);
		AddFlow(builder, FlowOffset);
		return EndIPlotPosFlowState(builder);
	}

	public static void StartIPlotPosFlowState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddFlow(FlatBufferBuilder builder, Offset<IFlowStateIndex> flowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, flowOffset.Value, 0);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IVectorInfo> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, posOffset.Value, 0);
	}

	public static Offset<IPlotPosFlowState> EndIPlotPosFlowState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlotPosFlowState>(builder.EndTable());
	}

	public IPlotPosFlowStateT UnPack()
	{
		IPlotPosFlowStateT plotPosFlowStateT = new IPlotPosFlowStateT();
		UnPackTo(plotPosFlowStateT);
		return plotPosFlowStateT;
	}

	public void UnPackTo(IPlotPosFlowStateT _o)
	{
		_o.Flow = (Flow.HasValue ? Flow.Value.UnPack() : null);
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
	}

	public static Offset<IPlotPosFlowState> Pack(FlatBufferBuilder builder, IPlotPosFlowStateT _o)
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
		Offset<IFlowStateIndex> flowOffset = ((_o.Flow == null) ? default(Offset<IFlowStateIndex>) : IFlowStateIndex.Pack(builder, _o.Flow));
		Offset<IVectorInfo> posOffset = ((_o.Pos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Pos));
		return CreateIPlotPosFlowState(builder, flowOffset, posOffset);
	}
}

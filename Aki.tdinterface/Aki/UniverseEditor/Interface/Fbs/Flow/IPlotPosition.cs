using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public struct IPlotPosition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PlayFlowLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FlowStateLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlotPosition GetRootAsIPlotPosition(ByteBuffer _bb)
	{
		return GetRootAsIPlotPosition(_bb, default);
	}

	public static IPlotPosition GetRootAsIPlotPosition(ByteBuffer _bb, IPlotPosition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlotPosition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPlotPosPlayFlow? PlayFlow(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IPlotPosPlayFlow).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IPlotPosFlowState? FlowState(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IPlotPosFlowState).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPlotPosition> CreateIPlotPosition(FlatBufferBuilder builder, VectorOffset PlayFlowOffset = default(VectorOffset), VectorOffset FlowStateOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFlowState(builder, FlowStateOffset);
		AddPlayFlow(builder, PlayFlowOffset);
		return EndIPlotPosition(builder);
	}

	public static void StartIPlotPosition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPlayFlow(FlatBufferBuilder builder, VectorOffset playFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, playFlowOffset.Value, 0);
	}

	public static VectorOffset CreatePlayFlowVector(FlatBufferBuilder builder, Offset<IPlotPosPlayFlow>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePlayFlowVectorBlock(FlatBufferBuilder builder, Offset<IPlotPosPlayFlow>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPlotPosPlayFlow>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlayFlowVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPlotPosPlayFlow>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPlotPosPlayFlow>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlayFlowVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPlotPosPlayFlow>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPlayFlowVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFlowState(FlatBufferBuilder builder, VectorOffset flowStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, flowStateOffset.Value, 0);
	}

	public static VectorOffset CreateFlowStateVector(FlatBufferBuilder builder, Offset<IPlotPosFlowState>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFlowStateVectorBlock(FlatBufferBuilder builder, Offset<IPlotPosFlowState>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPlotPosFlowState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFlowStateVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPlotPosFlowState>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPlotPosFlowState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFlowStateVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPlotPosFlowState>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFlowStateVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IPlotPosition> EndIPlotPosition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlotPosition>(builder.EndTable());
	}

	public IPlotPositionT UnPack()
	{
		IPlotPositionT plotPositionT = new IPlotPositionT();
		UnPackTo(plotPositionT);
		return plotPositionT;
	}

	public void UnPackTo(IPlotPositionT _o)
	{
		_o.PlayFlow = new List<IPlotPosPlayFlowT>();
		for (int i = 0; i < PlayFlowLength; i++)
		{
			_o.PlayFlow.Add(PlayFlow(i).HasValue ? PlayFlow(i).Value.UnPack() : null);
		}
		_o.FlowState = new List<IPlotPosFlowStateT>();
		for (int j = 0; j < FlowStateLength; j++)
		{
			_o.FlowState.Add(FlowState(j).HasValue ? FlowState(j).Value.UnPack() : null);
		}
	}

	public static Offset<IPlotPosition> Pack(FlatBufferBuilder builder, IPlotPositionT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset playFlowOffset = default;
		if (_o.PlayFlow != null)
		{
			Offset<IPlotPosPlayFlow>[] array = new Offset<IPlotPosPlayFlow>[_o.PlayFlow.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPlotPosPlayFlow.Pack(builder, _o.PlayFlow[i]);
			}
			playFlowOffset = CreatePlayFlowVector(builder, array);
		}
		VectorOffset flowStateOffset = default;
		if (_o.FlowState != null)
		{
			Offset<IPlotPosFlowState>[] array2 = new Offset<IPlotPosFlowState>[_o.FlowState.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IPlotPosFlowState.Pack(builder, _o.FlowState[j]);
			}
			flowStateOffset = CreateFlowStateVector(builder, array2);
		}
		return CreateIPlotPosition(builder, playFlowOffset, flowStateOffset);
	}
}

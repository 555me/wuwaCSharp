using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IAreaQuestTracking : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int QuestId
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

	public int NodeId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AreaIdsLength
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IAreaQuestTracking GetRootAsIAreaQuestTracking(ByteBuffer _bb)
	{
		return GetRootAsIAreaQuestTracking(_bb, default);
	}

	public static IAreaQuestTracking GetRootAsIAreaQuestTracking(ByteBuffer _bb, IAreaQuestTracking obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAreaQuestTracking __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int AreaIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAreaIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetAreaIdsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<IAreaQuestTracking> CreateIAreaQuestTracking(FlatBufferBuilder builder, int QuestId = 0, int NodeId = 0, VectorOffset AreaIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAreaIds(builder, AreaIdsOffset);
		AddNodeId(builder, NodeId);
		AddQuestId(builder, QuestId);
		return EndIAreaQuestTracking(builder);
	}

	public static void StartIAreaQuestTracking(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddQuestId(FlatBufferBuilder builder, int questId)
	{
		builder.AddInt(0, questId, 0);
	}

	public static void AddNodeId(FlatBufferBuilder builder, int nodeId)
	{
		builder.AddInt(1, nodeId, 0);
	}

	public static void AddAreaIds(FlatBufferBuilder builder, VectorOffset areaIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, areaIdsOffset.Value, 0);
	}

	public static VectorOffset CreateAreaIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAreaIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IAreaQuestTracking> EndIAreaQuestTracking(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAreaQuestTracking>(builder.EndTable());
	}

	public IAreaQuestTrackingT UnPack()
	{
		IAreaQuestTrackingT areaQuestTrackingT = new IAreaQuestTrackingT();
		UnPackTo(areaQuestTrackingT);
		return areaQuestTrackingT;
	}

	public void UnPackTo(IAreaQuestTrackingT _o)
	{
		_o.QuestId = QuestId;
		_o.NodeId = NodeId;
		_o.AreaIds = new List<int>();
		for (int i = 0; i < AreaIdsLength; i++)
		{
			_o.AreaIds.Add(AreaIds(i));
		}
	}

	public static Offset<IAreaQuestTracking> Pack(FlatBufferBuilder builder, IAreaQuestTrackingT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset areaIdsOffset = default;
		if (_o.AreaIds != null)
		{
			int[] data = _o.AreaIds.ToArray();
			areaIdsOffset = CreateAreaIdsVector(builder, data);
		}
		return CreateIAreaQuestTracking(builder, _o.QuestId, _o.NodeId, areaIdsOffset);
	}
}

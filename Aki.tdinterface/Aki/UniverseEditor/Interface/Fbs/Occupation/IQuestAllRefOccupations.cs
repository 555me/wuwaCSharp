using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct IQuestAllRefOccupations : IFlatbufferObject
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

	public int QuestActiveOccupationsLength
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

	public int QuestAcceptOccupationsLength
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

	public int NodeOccupationsLength
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IQuestAllRefOccupations GetRootAsIQuestAllRefOccupations(ByteBuffer _bb)
	{
		return GetRootAsIQuestAllRefOccupations(_bb, default);
	}

	public static IQuestAllRefOccupations GetRootAsIQuestAllRefOccupations(ByteBuffer _bb, IQuestAllRefOccupations obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestAllRefOccupations __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INodeRefOccupationData? QuestActiveOccupations(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(INodeRefOccupationData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public INodeRefOccupationData? QuestAcceptOccupations(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(INodeRefOccupationData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public INodeRefOccupations? NodeOccupations(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(INodeRefOccupations).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IQuestAllRefOccupations> CreateIQuestAllRefOccupations(FlatBufferBuilder builder, int QuestId = 0, VectorOffset QuestActiveOccupationsOffset = default(VectorOffset), VectorOffset QuestAcceptOccupationsOffset = default(VectorOffset), VectorOffset NodeOccupationsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddNodeOccupations(builder, NodeOccupationsOffset);
		AddQuestAcceptOccupations(builder, QuestAcceptOccupationsOffset);
		AddQuestActiveOccupations(builder, QuestActiveOccupationsOffset);
		AddQuestId(builder, QuestId);
		return EndIQuestAllRefOccupations(builder);
	}

	public static void StartIQuestAllRefOccupations(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddQuestId(FlatBufferBuilder builder, int questId)
	{
		builder.AddInt(0, questId, 0);
	}

	public static void AddQuestActiveOccupations(FlatBufferBuilder builder, VectorOffset questActiveOccupationsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, questActiveOccupationsOffset.Value, 0);
	}

	public static VectorOffset CreateQuestActiveOccupationsVector(FlatBufferBuilder builder, Offset<INodeRefOccupationData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestActiveOccupationsVectorBlock(FlatBufferBuilder builder, Offset<INodeRefOccupationData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INodeRefOccupationData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestActiveOccupationsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INodeRefOccupationData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INodeRefOccupationData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestActiveOccupationsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INodeRefOccupationData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartQuestActiveOccupationsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddQuestAcceptOccupations(FlatBufferBuilder builder, VectorOffset questAcceptOccupationsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, questAcceptOccupationsOffset.Value, 0);
	}

	public static VectorOffset CreateQuestAcceptOccupationsVector(FlatBufferBuilder builder, Offset<INodeRefOccupationData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestAcceptOccupationsVectorBlock(FlatBufferBuilder builder, Offset<INodeRefOccupationData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INodeRefOccupationData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestAcceptOccupationsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INodeRefOccupationData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INodeRefOccupationData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestAcceptOccupationsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INodeRefOccupationData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartQuestAcceptOccupationsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNodeOccupations(FlatBufferBuilder builder, VectorOffset nodeOccupationsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, nodeOccupationsOffset.Value, 0);
	}

	public static VectorOffset CreateNodeOccupationsVector(FlatBufferBuilder builder, Offset<INodeRefOccupations>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNodeOccupationsVectorBlock(FlatBufferBuilder builder, Offset<INodeRefOccupations>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INodeRefOccupations>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNodeOccupationsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INodeRefOccupations>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INodeRefOccupations>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNodeOccupationsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INodeRefOccupations>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNodeOccupationsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IQuestAllRefOccupations> EndIQuestAllRefOccupations(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestAllRefOccupations>(builder.EndTable());
	}

	public IQuestAllRefOccupationsT UnPack()
	{
		IQuestAllRefOccupationsT questAllRefOccupationsT = new IQuestAllRefOccupationsT();
		UnPackTo(questAllRefOccupationsT);
		return questAllRefOccupationsT;
	}

	public void UnPackTo(IQuestAllRefOccupationsT _o)
	{
		_o.QuestId = QuestId;
		_o.QuestActiveOccupations = new List<INodeRefOccupationDataT>();
		for (int i = 0; i < QuestActiveOccupationsLength; i++)
		{
			_o.QuestActiveOccupations.Add(QuestActiveOccupations(i).HasValue ? QuestActiveOccupations(i).Value.UnPack() : null);
		}
		_o.QuestAcceptOccupations = new List<INodeRefOccupationDataT>();
		for (int j = 0; j < QuestAcceptOccupationsLength; j++)
		{
			_o.QuestAcceptOccupations.Add(QuestAcceptOccupations(j).HasValue ? QuestAcceptOccupations(j).Value.UnPack() : null);
		}
		_o.NodeOccupations = new List<INodeRefOccupationsT>();
		for (int k = 0; k < NodeOccupationsLength; k++)
		{
			_o.NodeOccupations.Add(NodeOccupations(k).HasValue ? NodeOccupations(k).Value.UnPack() : null);
		}
	}

	public static Offset<IQuestAllRefOccupations> Pack(FlatBufferBuilder builder, IQuestAllRefOccupationsT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset questActiveOccupationsOffset = default;
		if (_o.QuestActiveOccupations != null)
		{
			Offset<INodeRefOccupationData>[] array = new Offset<INodeRefOccupationData>[_o.QuestActiveOccupations.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = INodeRefOccupationData.Pack(builder, _o.QuestActiveOccupations[i]);
			}
			questActiveOccupationsOffset = CreateQuestActiveOccupationsVector(builder, array);
		}
		VectorOffset questAcceptOccupationsOffset = default;
		if (_o.QuestAcceptOccupations != null)
		{
			Offset<INodeRefOccupationData>[] array2 = new Offset<INodeRefOccupationData>[_o.QuestAcceptOccupations.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = INodeRefOccupationData.Pack(builder, _o.QuestAcceptOccupations[j]);
			}
			questAcceptOccupationsOffset = CreateQuestAcceptOccupationsVector(builder, array2);
		}
		VectorOffset nodeOccupationsOffset = default;
		if (_o.NodeOccupations != null)
		{
			Offset<INodeRefOccupations>[] array3 = new Offset<INodeRefOccupations>[_o.NodeOccupations.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = INodeRefOccupations.Pack(builder, _o.NodeOccupations[k]);
			}
			nodeOccupationsOffset = CreateNodeOccupationsVector(builder, array3);
		}
		return CreateIQuestAllRefOccupations(builder, _o.QuestId, questActiveOccupationsOffset, questAcceptOccupationsOffset, nodeOccupationsOffset);
	}
}

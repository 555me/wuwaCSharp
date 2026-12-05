using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct INodeRefOccupations : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int NodeId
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

	public int OccupationsLength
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

	public static INodeRefOccupations GetRootAsINodeRefOccupations(ByteBuffer _bb)
	{
		return GetRootAsINodeRefOccupations(_bb, default);
	}

	public static INodeRefOccupations GetRootAsINodeRefOccupations(ByteBuffer _bb, INodeRefOccupations obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INodeRefOccupations __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INodeRefOccupationData? Occupations(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(INodeRefOccupationData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<INodeRefOccupations> CreateINodeRefOccupations(FlatBufferBuilder builder, int NodeId = 0, VectorOffset OccupationsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOccupations(builder, OccupationsOffset);
		AddNodeId(builder, NodeId);
		return EndINodeRefOccupations(builder);
	}

	public static void StartINodeRefOccupations(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddNodeId(FlatBufferBuilder builder, int nodeId)
	{
		builder.AddInt(0, nodeId, 0);
	}

	public static void AddOccupations(FlatBufferBuilder builder, VectorOffset occupationsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, occupationsOffset.Value, 0);
	}

	public static VectorOffset CreateOccupationsVector(FlatBufferBuilder builder, Offset<INodeRefOccupationData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOccupationsVectorBlock(FlatBufferBuilder builder, Offset<INodeRefOccupationData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INodeRefOccupationData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOccupationsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INodeRefOccupationData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INodeRefOccupationData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOccupationsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INodeRefOccupationData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOccupationsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<INodeRefOccupations> EndINodeRefOccupations(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INodeRefOccupations>(builder.EndTable());
	}

	public INodeRefOccupationsT UnPack()
	{
		INodeRefOccupationsT nodeRefOccupationsT = new INodeRefOccupationsT();
		UnPackTo(nodeRefOccupationsT);
		return nodeRefOccupationsT;
	}

	public void UnPackTo(INodeRefOccupationsT _o)
	{
		_o.NodeId = NodeId;
		_o.Occupations = new List<INodeRefOccupationDataT>();
		for (int i = 0; i < OccupationsLength; i++)
		{
			_o.Occupations.Add(Occupations(i).HasValue ? Occupations(i).Value.UnPack() : null);
		}
	}

	public static Offset<INodeRefOccupations> Pack(FlatBufferBuilder builder, INodeRefOccupationsT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset occupationsOffset = default;
		if (_o.Occupations != null)
		{
			Offset<INodeRefOccupationData>[] array = new Offset<INodeRefOccupationData>[_o.Occupations.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = INodeRefOccupationData.Pack(builder, _o.Occupations[i]);
			}
			occupationsOffset = CreateOccupationsVector(builder, array);
		}
		return CreateINodeRefOccupations(builder, _o.NodeId, occupationsOffset);
	}
}

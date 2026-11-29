using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGraph3dNormal : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGraph3dType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGraph3dType.Normal;
			}
			return (EGraph3dType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int NodesLength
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

	public int EdgesLength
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

	public static IGraph3dNormal GetRootAsIGraph3dNormal(ByteBuffer _bb)
	{
		return GetRootAsIGraph3dNormal(_bb, default);
	}

	public static IGraph3dNormal GetRootAsIGraph3dNormal(ByteBuffer _bb, IGraph3dNormal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGraph3dNormal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IGraph3dNodeBase? Nodes(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IGraph3dNodeBase).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IGraph3dEdgeBase? Edges(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IGraph3dEdgeBase).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IGraph3dNormal> CreateIGraph3dNormal(FlatBufferBuilder builder, EGraph3dType Type = EGraph3dType.Normal, VectorOffset NodesOffset = default(VectorOffset), VectorOffset EdgesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEdges(builder, EdgesOffset);
		AddNodes(builder, NodesOffset);
		AddType(builder, Type);
		return EndIGraph3dNormal(builder);
	}

	public static void StartIGraph3dNormal(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EGraph3dType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddNodes(FlatBufferBuilder builder, VectorOffset nodesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nodesOffset.Value, 0);
	}

	public static VectorOffset CreateNodesVector(FlatBufferBuilder builder, Offset<IGraph3dNodeBase>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNodesVectorBlock(FlatBufferBuilder builder, Offset<IGraph3dNodeBase>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IGraph3dNodeBase>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNodesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IGraph3dNodeBase>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IGraph3dNodeBase>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNodesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IGraph3dNodeBase>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNodesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEdges(FlatBufferBuilder builder, VectorOffset edgesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, edgesOffset.Value, 0);
	}

	public static VectorOffset CreateEdgesVector(FlatBufferBuilder builder, Offset<IGraph3dEdgeBase>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEdgesVectorBlock(FlatBufferBuilder builder, Offset<IGraph3dEdgeBase>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IGraph3dEdgeBase>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEdgesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IGraph3dEdgeBase>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IGraph3dEdgeBase>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEdgesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IGraph3dEdgeBase>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEdgesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IGraph3dNormal> EndIGraph3dNormal(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGraph3dNormal>(builder.EndTable());
	}

	public IGraph3dNormalT UnPack()
	{
		IGraph3dNormalT graph3dNormalT = new IGraph3dNormalT();
		UnPackTo(graph3dNormalT);
		return graph3dNormalT;
	}

	public void UnPackTo(IGraph3dNormalT _o)
	{
		_o.Type = Type;
		_o.Nodes = new List<IGraph3dNodeBaseT>();
		for (int i = 0; i < NodesLength; i++)
		{
			_o.Nodes.Add(Nodes(i).HasValue ? Nodes(i).Value.UnPack() : null);
		}
		_o.Edges = new List<IGraph3dEdgeBaseT>();
		for (int j = 0; j < EdgesLength; j++)
		{
			_o.Edges.Add(Edges(j).HasValue ? Edges(j).Value.UnPack() : null);
		}
	}

	public static Offset<IGraph3dNormal> Pack(FlatBufferBuilder builder, IGraph3dNormalT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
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
		VectorOffset nodesOffset = default;
		if (_o.Nodes != null)
		{
			Offset<IGraph3dNodeBase>[] array = new Offset<IGraph3dNodeBase>[_o.Nodes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IGraph3dNodeBase.Pack(builder, _o.Nodes[i]);
			}
			nodesOffset = CreateNodesVector(builder, array);
		}
		VectorOffset edgesOffset = default;
		if (_o.Edges != null)
		{
			Offset<IGraph3dEdgeBase>[] array2 = new Offset<IGraph3dEdgeBase>[_o.Edges.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IGraph3dEdgeBase.Pack(builder, _o.Edges[j]);
			}
			edgesOffset = CreateEdgesVector(builder, array2);
		}
		return CreateIGraph3dNormal(builder, _o.Type, nodesOffset, edgesOffset);
	}
}

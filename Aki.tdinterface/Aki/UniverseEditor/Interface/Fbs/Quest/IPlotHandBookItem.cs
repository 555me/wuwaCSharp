using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPlotHandBookItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlotHandBookItem GetRootAsIPlotHandBookItem(ByteBuffer _bb)
	{
		return GetRootAsIPlotHandBookItem(_bb, default);
	}

	public static IPlotHandBookItem GetRootAsIPlotHandBookItem(ByteBuffer _bb, IPlotHandBookItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlotHandBookItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPlotHandBookNode? Nodes(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IPlotHandBookNode).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPlotHandBookItem> CreateIPlotHandBookItem(FlatBufferBuilder builder, int Id = 0, VectorOffset NodesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNodes(builder, NodesOffset);
		AddId(builder, Id);
		return EndIPlotHandBookItem(builder);
	}

	public static void StartIPlotHandBookItem(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddNodes(FlatBufferBuilder builder, VectorOffset nodesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nodesOffset.Value, 0);
	}

	public static VectorOffset CreateNodesVector(FlatBufferBuilder builder, Offset<IPlotHandBookNode>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNodesVectorBlock(FlatBufferBuilder builder, Offset<IPlotHandBookNode>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPlotHandBookNode>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNodesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPlotHandBookNode>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPlotHandBookNode>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNodesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPlotHandBookNode>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNodesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IPlotHandBookItem> EndIPlotHandBookItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlotHandBookItem>(builder.EndTable());
	}

	public IPlotHandBookItemT UnPack()
	{
		IPlotHandBookItemT plotHandBookItemT = new IPlotHandBookItemT();
		UnPackTo(plotHandBookItemT);
		return plotHandBookItemT;
	}

	public void UnPackTo(IPlotHandBookItemT _o)
	{
		_o.Id = Id;
		_o.Nodes = new List<IPlotHandBookNodeT>();
		for (int i = 0; i < NodesLength; i++)
		{
			_o.Nodes.Add(Nodes(i).HasValue ? Nodes(i).Value.UnPack() : null);
		}
	}

	public static Offset<IPlotHandBookItem> Pack(FlatBufferBuilder builder, IPlotHandBookItemT _o)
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
		VectorOffset nodesOffset = default;
		if (_o.Nodes != null)
		{
			Offset<IPlotHandBookNode>[] array = new Offset<IPlotHandBookNode>[_o.Nodes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPlotHandBookNode.Pack(builder, _o.Nodes[i]);
			}
			nodesOffset = CreateNodesVector(builder, array);
		}
		return CreateIPlotHandBookItem(builder, _o.Id, nodesOffset);
	}
}

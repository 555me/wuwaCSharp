using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public struct IFavoriteFlowConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool _FoldedForTree
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int FavoriteFlowNodesLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IFavoriteFlowConfig GetRootAsIFavoriteFlowConfig(ByteBuffer _bb)
	{
		return GetRootAsIFavoriteFlowConfig(_bb, default);
	}

	public static IFavoriteFlowConfig GetRootAsIFavoriteFlowConfig(ByteBuffer _bb, IFavoriteFlowConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFavoriteFlowConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IFavoriteFlowNodeInfo? FavoriteFlowNodes(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IFavoriteFlowNodeInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFavoriteFlowConfig> CreateIFavoriteFlowConfig(FlatBufferBuilder builder, bool _foldedForTree = false, VectorOffset FavoriteFlowNodesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFavoriteFlowNodes(builder, FavoriteFlowNodesOffset);
		AddNullMask(builder, NullMask);
		Add_FoldedForTree(builder, _foldedForTree);
		return EndIFavoriteFlowConfig(builder);
	}

	public static void StartIFavoriteFlowConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void Add_FoldedForTree(FlatBufferBuilder builder, bool _FoldedForTree)
	{
		builder.AddBool(0, _FoldedForTree, false);
	}

	public static void AddFavoriteFlowNodes(FlatBufferBuilder builder, VectorOffset favoriteFlowNodesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, favoriteFlowNodesOffset.Value, 0);
	}

	public static VectorOffset CreateFavoriteFlowNodesVector(FlatBufferBuilder builder, Offset<IFavoriteFlowNodeInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFavoriteFlowNodesVectorBlock(FlatBufferBuilder builder, Offset<IFavoriteFlowNodeInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IFavoriteFlowNodeInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFavoriteFlowNodesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IFavoriteFlowNodeInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IFavoriteFlowNodeInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFavoriteFlowNodesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IFavoriteFlowNodeInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFavoriteFlowNodesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IFavoriteFlowConfig> EndIFavoriteFlowConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFavoriteFlowConfig>(builder.EndTable());
	}

	public IFavoriteFlowConfigT UnPack()
	{
		IFavoriteFlowConfigT favoriteFlowConfigT = new IFavoriteFlowConfigT();
		UnPackTo(favoriteFlowConfigT);
		return favoriteFlowConfigT;
	}

	public void UnPackTo(IFavoriteFlowConfigT _o)
	{
		_o._FoldedForTree = _FoldedForTree;
		_o.FavoriteFlowNodes = new List<IFavoriteFlowNodeInfoT>();
		for (int i = 0; i < FavoriteFlowNodesLength; i++)
		{
			_o.FavoriteFlowNodes.Add(FavoriteFlowNodes(i).HasValue ? FavoriteFlowNodes(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IFavoriteFlowConfig> Pack(FlatBufferBuilder builder, IFavoriteFlowConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset favoriteFlowNodesOffset = default;
		if (_o.FavoriteFlowNodes != null)
		{
			Offset<IFavoriteFlowNodeInfo>[] array = new Offset<IFavoriteFlowNodeInfo>[_o.FavoriteFlowNodes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IFavoriteFlowNodeInfo.Pack(builder, _o.FavoriteFlowNodes[i]);
			}
			favoriteFlowNodesOffset = CreateFavoriteFlowNodesVector(builder, array);
		}
		return CreateIFavoriteFlowConfig(builder, _o._FoldedForTree, favoriteFlowNodesOffset, _o.NullMask);
	}
}

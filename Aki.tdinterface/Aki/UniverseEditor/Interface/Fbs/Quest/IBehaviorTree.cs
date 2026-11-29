using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IBehaviorTree : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int VarsLength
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

	public IStartBtNode? Root
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IStartBtNode).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int _SelectedNodeIdsLength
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

	public int _FavoriteNodesLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IBehaviorTree GetRootAsIBehaviorTree(ByteBuffer _bb)
	{
		return GetRootAsIBehaviorTree(_bb, default);
	}

	public static IBehaviorTree GetRootAsIBehaviorTree(ByteBuffer _bb, IBehaviorTree obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBehaviorTree __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IVarDefine? Vars(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IVarDefine).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int _SelectedNodeIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> Get_SelectedNodeIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] Get_SelectedNodeIdsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public IFavoriteBtNodeInfo? _FavoriteNodes(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IFavoriteBtNodeInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IBehaviorTree> CreateIBehaviorTree(FlatBufferBuilder builder, VectorOffset VarsOffset = default(VectorOffset), Offset<IStartBtNode> RootOffset = default(Offset<IStartBtNode>), VectorOffset _selectedNodeIdsOffset = default(VectorOffset), VectorOffset _favoriteNodesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		Add_FavoriteNodes(builder, _favoriteNodesOffset);
		Add_SelectedNodeIds(builder, _selectedNodeIdsOffset);
		AddRoot(builder, RootOffset);
		AddVars(builder, VarsOffset);
		AddNullMask(builder, NullMask);
		return EndIBehaviorTree(builder);
	}

	public static void StartIBehaviorTree(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddVars(FlatBufferBuilder builder, VectorOffset varsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, varsOffset.Value, 0);
	}

	public static VectorOffset CreateVarsVector(FlatBufferBuilder builder, Offset<IVarDefine>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, Offset<IVarDefine>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IVarDefine>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IVarDefine>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IVarDefine>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IVarDefine>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVarsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRoot(FlatBufferBuilder builder, Offset<IStartBtNode> rootOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rootOffset.Value, 0);
	}

	public static void Add_SelectedNodeIds(FlatBufferBuilder builder, VectorOffset _SelectedNodeIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, _SelectedNodeIdsOffset.Value, 0);
	}

	public static VectorOffset Create_SelectedNodeIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset Create_SelectedNodeIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_SelectedNodeIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_SelectedNodeIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void Start_SelectedNodeIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void Add_FavoriteNodes(FlatBufferBuilder builder, VectorOffset _FavoriteNodesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, _FavoriteNodesOffset.Value, 0);
	}

	public static VectorOffset Create_FavoriteNodesVector(FlatBufferBuilder builder, Offset<IFavoriteBtNodeInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset Create_FavoriteNodesVectorBlock(FlatBufferBuilder builder, Offset<IFavoriteBtNodeInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IFavoriteBtNodeInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_FavoriteNodesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IFavoriteBtNodeInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IFavoriteBtNodeInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_FavoriteNodesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IFavoriteBtNodeInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void Start_FavoriteNodesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IBehaviorTree> EndIBehaviorTree(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBehaviorTree>(builder.EndTable());
	}

	public IBehaviorTreeT UnPack()
	{
		IBehaviorTreeT behaviorTreeT = new IBehaviorTreeT();
		UnPackTo(behaviorTreeT);
		return behaviorTreeT;
	}

	public void UnPackTo(IBehaviorTreeT _o)
	{
		_o.Vars = new List<IVarDefineT>();
		for (int i = 0; i < VarsLength; i++)
		{
			_o.Vars.Add(Vars(i).HasValue ? Vars(i).Value.UnPack() : null);
		}
		_o.Root = (Root.HasValue ? Root.Value.UnPack() : null);
		_o._SelectedNodeIds = new List<int>();
		for (int j = 0; j < _SelectedNodeIdsLength; j++)
		{
			_o._SelectedNodeIds.Add(_SelectedNodeIds(j));
		}
		_o._FavoriteNodes = new List<IFavoriteBtNodeInfoT>();
		for (int k = 0; k < _FavoriteNodesLength; k++)
		{
			_o._FavoriteNodes.Add(_FavoriteNodes(k).HasValue ? _FavoriteNodes(k).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IBehaviorTree> Pack(FlatBufferBuilder builder, IBehaviorTreeT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset varsOffset = default;
		if (_o.Vars != null)
		{
			Offset<IVarDefine>[] array = new Offset<IVarDefine>[_o.Vars.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IVarDefine.Pack(builder, _o.Vars[i]);
			}
			varsOffset = CreateVarsVector(builder, array);
		}
		Offset<IStartBtNode> rootOffset = ((_o.Root == null) ? default(Offset<IStartBtNode>) : IStartBtNode.Pack(builder, _o.Root));
		VectorOffset selectedNodeIdsOffset = default;
		if (_o._SelectedNodeIds != null)
		{
			int[] data = _o._SelectedNodeIds.ToArray();
			selectedNodeIdsOffset = Create_SelectedNodeIdsVector(builder, data);
		}
		VectorOffset favoriteNodesOffset = default;
		if (_o._FavoriteNodes != null)
		{
			Offset<IFavoriteBtNodeInfo>[] array2 = new Offset<IFavoriteBtNodeInfo>[_o._FavoriteNodes.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IFavoriteBtNodeInfo.Pack(builder, _o._FavoriteNodes[j]);
			}
			favoriteNodesOffset = Create_FavoriteNodesVector(builder, array2);
		}
		return CreateIBehaviorTree(builder, varsOffset, rootOffset, selectedNodeIdsOffset, favoriteNodesOffset, _o.NullMask);
	}
}

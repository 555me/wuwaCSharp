using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public struct IPerformerAiBtTree : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPerformerAiStart? Root
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPerformerAiStart).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int _StSelectedNodeIdsLength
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

	public static IPerformerAiBtTree GetRootAsIPerformerAiBtTree(ByteBuffer _bb)
	{
		return GetRootAsIPerformerAiBtTree(_bb, default);
	}

	public static IPerformerAiBtTree GetRootAsIPerformerAiBtTree(ByteBuffer _bb, IPerformerAiBtTree obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformerAiBtTree __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int _StSelectedNodeIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> Get_StSelectedNodeIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] Get_StSelectedNodeIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IPerformerAiBtTree> CreateIPerformerAiBtTree(FlatBufferBuilder builder, Offset<IPerformerAiStart> RootOffset = default(Offset<IPerformerAiStart>), VectorOffset _StSelectedNodeIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		Add_StSelectedNodeIds(builder, _StSelectedNodeIdsOffset);
		AddRoot(builder, RootOffset);
		AddNullMask(builder, NullMask);
		return EndIPerformerAiBtTree(builder);
	}

	public static void StartIPerformerAiBtTree(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddRoot(FlatBufferBuilder builder, Offset<IPerformerAiStart> rootOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, rootOffset.Value, 0);
	}

	public static void Add_StSelectedNodeIds(FlatBufferBuilder builder, VectorOffset _StSelectedNodeIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, _StSelectedNodeIdsOffset.Value, 0);
	}

	public static VectorOffset Create_StSelectedNodeIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset Create_StSelectedNodeIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_StSelectedNodeIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_StSelectedNodeIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void Start_StSelectedNodeIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IPerformerAiBtTree> EndIPerformerAiBtTree(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPerformerAiBtTree>(builder.EndTable());
	}

	public IPerformerAiBtTreeT UnPack()
	{
		IPerformerAiBtTreeT performerAiBtTreeT = new IPerformerAiBtTreeT();
		UnPackTo(performerAiBtTreeT);
		return performerAiBtTreeT;
	}

	public void UnPackTo(IPerformerAiBtTreeT _o)
	{
		_o.Root = (Root.HasValue ? Root.Value.UnPack() : null);
		_o._StSelectedNodeIds = new List<int>();
		for (int i = 0; i < _StSelectedNodeIdsLength; i++)
		{
			_o._StSelectedNodeIds.Add(_StSelectedNodeIds(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IPerformerAiBtTree> Pack(FlatBufferBuilder builder, IPerformerAiBtTreeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPerformerAiStart> rootOffset = ((_o.Root == null) ? default(Offset<IPerformerAiStart>) : IPerformerAiStart.Pack(builder, _o.Root));
		VectorOffset stSelectedNodeIdsOffset = default;
		if (_o._StSelectedNodeIds != null)
		{
			int[] data = _o._StSelectedNodeIds.ToArray();
			stSelectedNodeIdsOffset = Create_StSelectedNodeIdsVector(builder, data);
		}
		return CreateIPerformerAiBtTree(builder, rootOffset, stSelectedNodeIdsOffset, _o.NullMask);
	}
}

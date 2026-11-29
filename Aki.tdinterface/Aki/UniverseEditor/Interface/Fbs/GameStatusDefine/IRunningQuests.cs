using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IRunningQuests : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TraceId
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

	public IRunningTree? TraceTree
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IRunningTree).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int QuestsLength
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

	public static IRunningQuests GetRootAsIRunningQuests(ByteBuffer _bb)
	{
		return GetRootAsIRunningQuests(_bb, default);
	}

	public static IRunningQuests GetRootAsIRunningQuests(ByteBuffer _bb, IRunningQuests obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRunningQuests __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IRunningTree? Quests(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IRunningTree).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IRunningQuests> CreateIRunningQuests(FlatBufferBuilder builder, int TraceId = 0, Offset<IRunningTree> TraceTreeOffset = default(Offset<IRunningTree>), VectorOffset QuestsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddQuests(builder, QuestsOffset);
		AddTraceTree(builder, TraceTreeOffset);
		AddTraceId(builder, TraceId);
		return EndIRunningQuests(builder);
	}

	public static void StartIRunningQuests(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTraceId(FlatBufferBuilder builder, int traceId)
	{
		builder.AddInt(0, traceId, 0);
	}

	public static void AddTraceTree(FlatBufferBuilder builder, Offset<IRunningTree> traceTreeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, traceTreeOffset.Value, 0);
	}

	public static void AddQuests(FlatBufferBuilder builder, VectorOffset questsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, questsOffset.Value, 0);
	}

	public static VectorOffset CreateQuestsVector(FlatBufferBuilder builder, Offset<IRunningTree>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestsVectorBlock(FlatBufferBuilder builder, Offset<IRunningTree>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IRunningTree>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IRunningTree>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IRunningTree>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IRunningTree>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartQuestsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IRunningQuests> EndIRunningQuests(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRunningQuests>(builder.EndTable());
	}

	public IRunningQuestsT UnPack()
	{
		IRunningQuestsT runningQuestsT = new IRunningQuestsT();
		UnPackTo(runningQuestsT);
		return runningQuestsT;
	}

	public void UnPackTo(IRunningQuestsT _o)
	{
		_o.TraceId = TraceId;
		_o.TraceTree = (TraceTree.HasValue ? TraceTree.Value.UnPack() : null);
		_o.Quests = new List<IRunningTreeT>();
		for (int i = 0; i < QuestsLength; i++)
		{
			_o.Quests.Add(Quests(i).HasValue ? Quests(i).Value.UnPack() : null);
		}
	}

	public static Offset<IRunningQuests> Pack(FlatBufferBuilder builder, IRunningQuestsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IRunningTree> traceTreeOffset = ((_o.TraceTree == null) ? default(Offset<IRunningTree>) : IRunningTree.Pack(builder, _o.TraceTree));
		VectorOffset questsOffset = default;
		if (_o.Quests != null)
		{
			Offset<IRunningTree>[] array = new Offset<IRunningTree>[_o.Quests.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IRunningTree.Pack(builder, _o.Quests[i]);
			}
			questsOffset = CreateQuestsVector(builder, array);
		}
		return CreateIRunningQuests(builder, _o.TraceId, traceTreeOffset, questsOffset);
	}
}

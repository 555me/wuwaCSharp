using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IRunningBehaviorTreeData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IRunningQuests? Quest
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IRunningQuests).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LevelPlaysLength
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

	public int FinishedQuestsLength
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

	public int FinishedLevelPlaysLength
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

	public int GlobalVarsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TriggerBreakNodesLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int HideRangeInfosLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string HideGroupInfo
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int FlowInfosLength
	{
		get
		{
			int num = __p.__offset(20);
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
			int num = __p.__offset(22);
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

	public static IRunningBehaviorTreeData GetRootAsIRunningBehaviorTreeData(ByteBuffer _bb)
	{
		return GetRootAsIRunningBehaviorTreeData(_bb, default);
	}

	public static IRunningBehaviorTreeData GetRootAsIRunningBehaviorTreeData(ByteBuffer _bb, IRunningBehaviorTreeData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRunningBehaviorTreeData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IRunningTree? LevelPlays(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IRunningTree).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int FinishedQuests(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFinishedQuestsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetFinishedQuestsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public int FinishedLevelPlays(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFinishedLevelPlaysBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetFinishedLevelPlaysArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public Record_String_String? GlobalVars(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(Record_String_String).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IGameCurrBreakNodeEventInfo? TriggerBreakNodes(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IGameCurrBreakNodeEventInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IHideRangeInfo? HideRangeInfos(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IHideRangeInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetHideGroupInfoBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetHideGroupInfoArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public Record_String_IRunningFlowInfo? FlowInfos(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(Record_String_IRunningFlowInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IRunningBehaviorTreeData> CreateIRunningBehaviorTreeData(FlatBufferBuilder builder, Offset<IRunningQuests> QuestOffset = default(Offset<IRunningQuests>), VectorOffset LevelPlaysOffset = default(VectorOffset), VectorOffset FinishedQuestsOffset = default(VectorOffset), VectorOffset FinishedLevelPlaysOffset = default(VectorOffset), VectorOffset GlobalVarsOffset = default(VectorOffset), VectorOffset TriggerBreakNodesOffset = default(VectorOffset), VectorOffset HideRangeInfosOffset = default(VectorOffset), StringOffset HideGroupInfoOffset = default(StringOffset), VectorOffset FlowInfosOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddFlowInfos(builder, FlowInfosOffset);
		AddHideGroupInfo(builder, HideGroupInfoOffset);
		AddHideRangeInfos(builder, HideRangeInfosOffset);
		AddTriggerBreakNodes(builder, TriggerBreakNodesOffset);
		AddGlobalVars(builder, GlobalVarsOffset);
		AddFinishedLevelPlays(builder, FinishedLevelPlaysOffset);
		AddFinishedQuests(builder, FinishedQuestsOffset);
		AddLevelPlays(builder, LevelPlaysOffset);
		AddQuest(builder, QuestOffset);
		AddNullMask(builder, NullMask);
		return EndIRunningBehaviorTreeData(builder);
	}

	public static void StartIRunningBehaviorTreeData(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddQuest(FlatBufferBuilder builder, Offset<IRunningQuests> questOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, questOffset.Value, 0);
	}

	public static void AddLevelPlays(FlatBufferBuilder builder, VectorOffset levelPlaysOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, levelPlaysOffset.Value, 0);
	}

	public static VectorOffset CreateLevelPlaysVector(FlatBufferBuilder builder, Offset<IRunningTree>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlaysVectorBlock(FlatBufferBuilder builder, Offset<IRunningTree>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IRunningTree>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlaysVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IRunningTree>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IRunningTree>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlaysVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IRunningTree>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLevelPlaysVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFinishedQuests(FlatBufferBuilder builder, VectorOffset finishedQuestsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, finishedQuestsOffset.Value, 0);
	}

	public static VectorOffset CreateFinishedQuestsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFinishedQuestsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFinishedQuestsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFinishedQuestsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFinishedQuestsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFinishedLevelPlays(FlatBufferBuilder builder, VectorOffset finishedLevelPlaysOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, finishedLevelPlaysOffset.Value, 0);
	}

	public static VectorOffset CreateFinishedLevelPlaysVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFinishedLevelPlaysVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFinishedLevelPlaysVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFinishedLevelPlaysVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFinishedLevelPlaysVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddGlobalVars(FlatBufferBuilder builder, VectorOffset globalVarsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, globalVarsOffset.Value, 0);
	}

	public static VectorOffset CreateGlobalVarsVector(FlatBufferBuilder builder, Offset<Record_String_String>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGlobalVarsVectorBlock(FlatBufferBuilder builder, Offset<Record_String_String>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_String_String>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGlobalVarsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_String_String>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_String_String>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGlobalVarsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_String_String>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGlobalVarsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTriggerBreakNodes(FlatBufferBuilder builder, VectorOffset triggerBreakNodesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, triggerBreakNodesOffset.Value, 0);
	}

	public static VectorOffset CreateTriggerBreakNodesVector(FlatBufferBuilder builder, Offset<IGameCurrBreakNodeEventInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerBreakNodesVectorBlock(FlatBufferBuilder builder, Offset<IGameCurrBreakNodeEventInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IGameCurrBreakNodeEventInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerBreakNodesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IGameCurrBreakNodeEventInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IGameCurrBreakNodeEventInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerBreakNodesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IGameCurrBreakNodeEventInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTriggerBreakNodesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddHideRangeInfos(FlatBufferBuilder builder, VectorOffset hideRangeInfosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, hideRangeInfosOffset.Value, 0);
	}

	public static VectorOffset CreateHideRangeInfosVector(FlatBufferBuilder builder, Offset<IHideRangeInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHideRangeInfosVectorBlock(FlatBufferBuilder builder, Offset<IHideRangeInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IHideRangeInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHideRangeInfosVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IHideRangeInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IHideRangeInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHideRangeInfosVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IHideRangeInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHideRangeInfosVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddHideGroupInfo(FlatBufferBuilder builder, StringOffset hideGroupInfoOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, hideGroupInfoOffset.Value, 0);
	}

	public static void AddFlowInfos(FlatBufferBuilder builder, VectorOffset flowInfosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, flowInfosOffset.Value, 0);
	}

	public static VectorOffset CreateFlowInfosVector(FlatBufferBuilder builder, Offset<Record_String_IRunningFlowInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFlowInfosVectorBlock(FlatBufferBuilder builder, Offset<Record_String_IRunningFlowInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_String_IRunningFlowInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFlowInfosVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_String_IRunningFlowInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_String_IRunningFlowInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFlowInfosVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_String_IRunningFlowInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFlowInfosVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IRunningBehaviorTreeData> EndIRunningBehaviorTreeData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRunningBehaviorTreeData>(builder.EndTable());
	}

	public IRunningBehaviorTreeDataT UnPack()
	{
		IRunningBehaviorTreeDataT runningBehaviorTreeDataT = new IRunningBehaviorTreeDataT();
		UnPackTo(runningBehaviorTreeDataT);
		return runningBehaviorTreeDataT;
	}

	public void UnPackTo(IRunningBehaviorTreeDataT _o)
	{
		_o.Quest = (Quest.HasValue ? Quest.Value.UnPack() : null);
		_o.LevelPlays = new List<IRunningTreeT>();
		for (int i = 0; i < LevelPlaysLength; i++)
		{
			_o.LevelPlays.Add(LevelPlays(i).HasValue ? LevelPlays(i).Value.UnPack() : null);
		}
		_o.FinishedQuests = new List<int>();
		for (int j = 0; j < FinishedQuestsLength; j++)
		{
			_o.FinishedQuests.Add(FinishedQuests(j));
		}
		_o.FinishedLevelPlays = new List<int>();
		for (int k = 0; k < FinishedLevelPlaysLength; k++)
		{
			_o.FinishedLevelPlays.Add(FinishedLevelPlays(k));
		}
		_o.GlobalVars = new List<Record_String_StringT>();
		for (int l = 0; l < GlobalVarsLength; l++)
		{
			_o.GlobalVars.Add(GlobalVars(l).HasValue ? GlobalVars(l).Value.UnPack() : null);
		}
		_o.TriggerBreakNodes = new List<IGameCurrBreakNodeEventInfoT>();
		for (int m = 0; m < TriggerBreakNodesLength; m++)
		{
			_o.TriggerBreakNodes.Add(TriggerBreakNodes(m).HasValue ? TriggerBreakNodes(m).Value.UnPack() : null);
		}
		_o.HideRangeInfos = new List<IHideRangeInfoT>();
		for (int n = 0; n < HideRangeInfosLength; n++)
		{
			_o.HideRangeInfos.Add(HideRangeInfos(n).HasValue ? HideRangeInfos(n).Value.UnPack() : null);
		}
		_o.HideGroupInfo = HideGroupInfo;
		_o.FlowInfos = new List<Record_String_IRunningFlowInfoT>();
		for (int num = 0; num < FlowInfosLength; num++)
		{
			_o.FlowInfos.Add(FlowInfos(num).HasValue ? FlowInfos(num).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IRunningBehaviorTreeData> Pack(FlatBufferBuilder builder, IRunningBehaviorTreeDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IRunningQuests> questOffset = ((_o.Quest == null) ? default(Offset<IRunningQuests>) : IRunningQuests.Pack(builder, _o.Quest));
		VectorOffset levelPlaysOffset = default;
		if (_o.LevelPlays != null)
		{
			Offset<IRunningTree>[] array = new Offset<IRunningTree>[_o.LevelPlays.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IRunningTree.Pack(builder, _o.LevelPlays[i]);
			}
			levelPlaysOffset = CreateLevelPlaysVector(builder, array);
		}
		VectorOffset finishedQuestsOffset = default;
		if (_o.FinishedQuests != null)
		{
			int[] data = _o.FinishedQuests.ToArray();
			finishedQuestsOffset = CreateFinishedQuestsVector(builder, data);
		}
		VectorOffset finishedLevelPlaysOffset = default;
		if (_o.FinishedLevelPlays != null)
		{
			int[] data2 = _o.FinishedLevelPlays.ToArray();
			finishedLevelPlaysOffset = CreateFinishedLevelPlaysVector(builder, data2);
		}
		VectorOffset globalVarsOffset = default;
		if (_o.GlobalVars != null)
		{
			Offset<Record_String_String>[] array2 = new Offset<Record_String_String>[_o.GlobalVars.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = Record_String_String.Pack(builder, _o.GlobalVars[j]);
			}
			globalVarsOffset = CreateGlobalVarsVector(builder, array2);
		}
		VectorOffset triggerBreakNodesOffset = default;
		if (_o.TriggerBreakNodes != null)
		{
			Offset<IGameCurrBreakNodeEventInfo>[] array3 = new Offset<IGameCurrBreakNodeEventInfo>[_o.TriggerBreakNodes.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IGameCurrBreakNodeEventInfo.Pack(builder, _o.TriggerBreakNodes[k]);
			}
			triggerBreakNodesOffset = CreateTriggerBreakNodesVector(builder, array3);
		}
		VectorOffset hideRangeInfosOffset = default;
		if (_o.HideRangeInfos != null)
		{
			Offset<IHideRangeInfo>[] array4 = new Offset<IHideRangeInfo>[_o.HideRangeInfos.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = IHideRangeInfo.Pack(builder, _o.HideRangeInfos[l]);
			}
			hideRangeInfosOffset = CreateHideRangeInfosVector(builder, array4);
		}
		StringOffset hideGroupInfoOffset = ((_o.HideGroupInfo == null) ? default(StringOffset) : builder.CreateString(_o.HideGroupInfo));
		VectorOffset flowInfosOffset = default;
		if (_o.FlowInfos != null)
		{
			Offset<Record_String_IRunningFlowInfo>[] array5 = new Offset<Record_String_IRunningFlowInfo>[_o.FlowInfos.Count];
			for (int m = 0; m < array5.Length; m++)
			{
				array5[m] = Record_String_IRunningFlowInfo.Pack(builder, _o.FlowInfos[m]);
			}
			flowInfosOffset = CreateFlowInfosVector(builder, array5);
		}
		return CreateIRunningBehaviorTreeData(builder, questOffset, levelPlaysOffset, finishedQuestsOffset, finishedLevelPlaysOffset, globalVarsOffset, triggerBreakNodesOffset, hideRangeInfosOffset, hideGroupInfoOffset, flowInfosOffset, _o.NullMask);
	}
}

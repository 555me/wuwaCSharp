using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Entity;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IRunningTreeConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TreeId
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

	public int VarsLength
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

	public int SystemVarsLength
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

	public IGameCurrBreakNodeInfo? BreakNodeInfo
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IGameCurrBreakNodeInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool OnSave
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SavesLength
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

	public int OptionGuidsLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AllActionsLength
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

	public IInstEntityData? ResetEntityData
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IInstEntityData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IInstEntityData? ResurrectionEntityData
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IInstEntityData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(26);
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

	public static IRunningTreeConfig GetRootAsIRunningTreeConfig(ByteBuffer _bb)
	{
		return GetRootAsIRunningTreeConfig(_bb, default);
	}

	public static IRunningTreeConfig GetRootAsIRunningTreeConfig(ByteBuffer _bb, IRunningTreeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRunningTreeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IRunningNodeStatus? Nodes(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IRunningNodeStatus).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Record_String_String? Vars(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(Record_String_String).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Record_String_String? SystemVars(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(Record_String_String).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int Saves(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSavesBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetSavesArray()
	{
		return __p.__vector_as_array<int>(16);
	}

	public string OptionGuids(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Record_Int_EActionState? AllActions(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_EActionState).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IRunningTreeConfig> CreateIRunningTreeConfig(FlatBufferBuilder builder, int TreeId = 0, VectorOffset NodesOffset = default(VectorOffset), VectorOffset VarsOffset = default(VectorOffset), VectorOffset SystemVarsOffset = default(VectorOffset), Offset<IGameCurrBreakNodeInfo> BreakNodeInfoOffset = default(Offset<IGameCurrBreakNodeInfo>), bool OnSave = false, VectorOffset SavesOffset = default(VectorOffset), VectorOffset OptionGuidsOffset = default(VectorOffset), VectorOffset AllActionsOffset = default(VectorOffset), Offset<IInstEntityData> ResetEntityDataOffset = default(Offset<IInstEntityData>), Offset<IInstEntityData> ResurrectionEntityDataOffset = default(Offset<IInstEntityData>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(12);
		AddResurrectionEntityData(builder, ResurrectionEntityDataOffset);
		AddResetEntityData(builder, ResetEntityDataOffset);
		AddAllActions(builder, AllActionsOffset);
		AddOptionGuids(builder, OptionGuidsOffset);
		AddSaves(builder, SavesOffset);
		AddBreakNodeInfo(builder, BreakNodeInfoOffset);
		AddSystemVars(builder, SystemVarsOffset);
		AddVars(builder, VarsOffset);
		AddNodes(builder, NodesOffset);
		AddTreeId(builder, TreeId);
		AddNullMask(builder, NullMask);
		AddOnSave(builder, OnSave);
		return EndIRunningTreeConfig(builder);
	}

	public static void StartIRunningTreeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(12);
	}

	public static void AddTreeId(FlatBufferBuilder builder, int treeId)
	{
		builder.AddInt(0, treeId, 0);
	}

	public static void AddNodes(FlatBufferBuilder builder, VectorOffset nodesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nodesOffset.Value, 0);
	}

	public static VectorOffset CreateNodesVector(FlatBufferBuilder builder, Offset<IRunningNodeStatus>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNodesVectorBlock(FlatBufferBuilder builder, Offset<IRunningNodeStatus>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IRunningNodeStatus>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNodesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IRunningNodeStatus>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IRunningNodeStatus>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNodesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IRunningNodeStatus>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNodesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddVars(FlatBufferBuilder builder, VectorOffset varsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, varsOffset.Value, 0);
	}

	public static VectorOffset CreateVarsVector(FlatBufferBuilder builder, Offset<Record_String_String>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, Offset<Record_String_String>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_String_String>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_String_String>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_String_String>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_String_String>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVarsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSystemVars(FlatBufferBuilder builder, VectorOffset systemVarsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, systemVarsOffset.Value, 0);
	}

	public static VectorOffset CreateSystemVarsVector(FlatBufferBuilder builder, Offset<Record_String_String>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSystemVarsVectorBlock(FlatBufferBuilder builder, Offset<Record_String_String>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_String_String>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSystemVarsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_String_String>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_String_String>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSystemVarsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_String_String>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSystemVarsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddBreakNodeInfo(FlatBufferBuilder builder, Offset<IGameCurrBreakNodeInfo> breakNodeInfoOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, breakNodeInfoOffset.Value, 0);
	}

	public static void AddOnSave(FlatBufferBuilder builder, bool onSave)
	{
		builder.AddBool(5, onSave, false);
	}

	public static void AddSaves(FlatBufferBuilder builder, VectorOffset savesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, savesOffset.Value, 0);
	}

	public static VectorOffset CreateSavesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSavesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSavesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSavesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSavesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOptionGuids(FlatBufferBuilder builder, VectorOffset optionGuidsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, optionGuidsOffset.Value, 0);
	}

	public static VectorOffset CreateOptionGuidsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionGuidsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionGuidsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionGuidsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOptionGuidsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAllActions(FlatBufferBuilder builder, VectorOffset allActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, allActionsOffset.Value, 0);
	}

	public static VectorOffset CreateAllActionsVector(FlatBufferBuilder builder, Offset<Record_Int_EActionState>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAllActionsVectorBlock(FlatBufferBuilder builder, Offset<Record_Int_EActionState>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_Int_EActionState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAllActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_Int_EActionState>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_Int_EActionState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAllActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_Int_EActionState>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAllActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddResetEntityData(FlatBufferBuilder builder, Offset<IInstEntityData> resetEntityDataOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, resetEntityDataOffset.Value, 0);
	}

	public static void AddResurrectionEntityData(FlatBufferBuilder builder, Offset<IInstEntityData> resurrectionEntityDataOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, resurrectionEntityDataOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(11, nullMask, (byte)0);
	}

	public static Offset<IRunningTreeConfig> EndIRunningTreeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRunningTreeConfig>(builder.EndTable());
	}

	public IRunningTreeConfigT UnPack()
	{
		IRunningTreeConfigT runningTreeConfigT = new IRunningTreeConfigT();
		UnPackTo(runningTreeConfigT);
		return runningTreeConfigT;
	}

	public void UnPackTo(IRunningTreeConfigT _o)
	{
		_o.TreeId = TreeId;
		_o.Nodes = new List<IRunningNodeStatusT>();
		for (int i = 0; i < NodesLength; i++)
		{
			_o.Nodes.Add(Nodes(i).HasValue ? Nodes(i).Value.UnPack() : null);
		}
		_o.Vars = new List<Record_String_StringT>();
		for (int j = 0; j < VarsLength; j++)
		{
			_o.Vars.Add(Vars(j).HasValue ? Vars(j).Value.UnPack() : null);
		}
		_o.SystemVars = new List<Record_String_StringT>();
		for (int k = 0; k < SystemVarsLength; k++)
		{
			_o.SystemVars.Add(SystemVars(k).HasValue ? SystemVars(k).Value.UnPack() : null);
		}
		_o.BreakNodeInfo = (BreakNodeInfo.HasValue ? BreakNodeInfo.Value.UnPack() : null);
		_o.OnSave = OnSave;
		_o.Saves = new List<int>();
		for (int l = 0; l < SavesLength; l++)
		{
			_o.Saves.Add(Saves(l));
		}
		_o.OptionGuids = new List<string>();
		for (int m = 0; m < OptionGuidsLength; m++)
		{
			_o.OptionGuids.Add(OptionGuids(m));
		}
		_o.AllActions = new List<Record_Int_EActionStateT>();
		for (int n = 0; n < AllActionsLength; n++)
		{
			_o.AllActions.Add(AllActions(n).HasValue ? AllActions(n).Value.UnPack() : null);
		}
		_o.ResetEntityData = (ResetEntityData.HasValue ? ResetEntityData.Value.UnPack() : null);
		_o.ResurrectionEntityData = (ResurrectionEntityData.HasValue ? ResurrectionEntityData.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IRunningTreeConfig> Pack(FlatBufferBuilder builder, IRunningTreeConfigT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset nodesOffset = default;
		if (_o.Nodes != null)
		{
			Offset<IRunningNodeStatus>[] array = new Offset<IRunningNodeStatus>[_o.Nodes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IRunningNodeStatus.Pack(builder, _o.Nodes[i]);
			}
			nodesOffset = CreateNodesVector(builder, array);
		}
		VectorOffset varsOffset = default;
		if (_o.Vars != null)
		{
			Offset<Record_String_String>[] array2 = new Offset<Record_String_String>[_o.Vars.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = Record_String_String.Pack(builder, _o.Vars[j]);
			}
			varsOffset = CreateVarsVector(builder, array2);
		}
		VectorOffset systemVarsOffset = default;
		if (_o.SystemVars != null)
		{
			Offset<Record_String_String>[] array3 = new Offset<Record_String_String>[_o.SystemVars.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = Record_String_String.Pack(builder, _o.SystemVars[k]);
			}
			systemVarsOffset = CreateSystemVarsVector(builder, array3);
		}
		Offset<IGameCurrBreakNodeInfo> breakNodeInfoOffset = ((_o.BreakNodeInfo == null) ? default(Offset<IGameCurrBreakNodeInfo>) : IGameCurrBreakNodeInfo.Pack(builder, _o.BreakNodeInfo));
		VectorOffset savesOffset = default;
		if (_o.Saves != null)
		{
			int[] data = _o.Saves.ToArray();
			savesOffset = CreateSavesVector(builder, data);
		}
		VectorOffset optionGuidsOffset = default;
		if (_o.OptionGuids != null)
		{
			StringOffset[] array4 = new StringOffset[_o.OptionGuids.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = builder.CreateString(_o.OptionGuids[l]);
			}
			optionGuidsOffset = CreateOptionGuidsVector(builder, array4);
		}
		VectorOffset allActionsOffset = default;
		if (_o.AllActions != null)
		{
			Offset<Record_Int_EActionState>[] array5 = new Offset<Record_Int_EActionState>[_o.AllActions.Count];
			for (int m = 0; m < array5.Length; m++)
			{
				array5[m] = Record_Int_EActionState.Pack(builder, _o.AllActions[m]);
			}
			allActionsOffset = CreateAllActionsVector(builder, array5);
		}
		Offset<IInstEntityData> resetEntityDataOffset = ((_o.ResetEntityData == null) ? default(Offset<IInstEntityData>) : IInstEntityData.Pack(builder, _o.ResetEntityData));
		Offset<IInstEntityData> resurrectionEntityDataOffset = ((_o.ResurrectionEntityData == null) ? default(Offset<IInstEntityData>) : IInstEntityData.Pack(builder, _o.ResurrectionEntityData));
		return CreateIRunningTreeConfig(builder, _o.TreeId, nodesOffset, varsOffset, systemVarsOffset, breakNodeInfoOffset, _o.OnSave, savesOffset, optionGuidsOffset, allActionsOffset, resetEntityDataOffset, resurrectionEntityDataOffset, _o.NullMask);
	}
}

using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IVersionControlSaveConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsSwarmPassAutoSync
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

	public int CommitLogsLength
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

	public string CommitLogInputCache
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int IgnoreColsLength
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

	public bool IsFastScan
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ISpecificLevelScanData? SpecificLevelScanData
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ISpecificLevelScanData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICustomScanDirectoryData? CustomScanDirectoryData
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ICustomScanDirectoryData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CommitTasksLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IVersionControlSaveConfig GetRootAsIVersionControlSaveConfig(ByteBuffer _bb)
	{
		return GetRootAsIVersionControlSaveConfig(_bb, default);
	}

	public static IVersionControlSaveConfig GetRootAsIVersionControlSaveConfig(ByteBuffer _bb, IVersionControlSaveConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVersionControlSaveConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICommitLog? CommitLogs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ICommitLog).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetCommitLogInputCacheBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetCommitLogInputCacheArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public string IgnoreCols(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public IVersionControlSaveConfig_CommitTasks? CommitTasks(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(IVersionControlSaveConfig_CommitTasks).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IVersionControlSaveConfig> CreateIVersionControlSaveConfig(FlatBufferBuilder builder, bool IsSwarmPassAutoSync = false, VectorOffset CommitLogsOffset = default(VectorOffset), StringOffset CommitLogInputCacheOffset = default(StringOffset), VectorOffset IgnoreColsOffset = default(VectorOffset), bool IsFastScan = false, Offset<ISpecificLevelScanData> SpecificLevelScanDataOffset = default(Offset<ISpecificLevelScanData>), Offset<ICustomScanDirectoryData> CustomScanDirectoryDataOffset = default(Offset<ICustomScanDirectoryData>), VectorOffset CommitTasksOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddCommitTasks(builder, CommitTasksOffset);
		AddCustomScanDirectoryData(builder, CustomScanDirectoryDataOffset);
		AddSpecificLevelScanData(builder, SpecificLevelScanDataOffset);
		AddIgnoreCols(builder, IgnoreColsOffset);
		AddCommitLogInputCache(builder, CommitLogInputCacheOffset);
		AddCommitLogs(builder, CommitLogsOffset);
		AddNullMask(builder, NullMask);
		AddIsFastScan(builder, IsFastScan);
		AddIsSwarmPassAutoSync(builder, IsSwarmPassAutoSync);
		return EndIVersionControlSaveConfig(builder);
	}

	public static void StartIVersionControlSaveConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddIsSwarmPassAutoSync(FlatBufferBuilder builder, bool isSwarmPassAutoSync)
	{
		builder.AddBool(0, isSwarmPassAutoSync, false);
	}

	public static void AddCommitLogs(FlatBufferBuilder builder, VectorOffset commitLogsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, commitLogsOffset.Value, 0);
	}

	public static VectorOffset CreateCommitLogsVector(FlatBufferBuilder builder, Offset<ICommitLog>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCommitLogsVectorBlock(FlatBufferBuilder builder, Offset<ICommitLog>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICommitLog>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCommitLogsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICommitLog>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICommitLog>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCommitLogsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICommitLog>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCommitLogsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCommitLogInputCache(FlatBufferBuilder builder, StringOffset commitLogInputCacheOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, commitLogInputCacheOffset.Value, 0);
	}

	public static void AddIgnoreCols(FlatBufferBuilder builder, VectorOffset ignoreColsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, ignoreColsOffset.Value, 0);
	}

	public static VectorOffset CreateIgnoreColsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateIgnoreColsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIgnoreColsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIgnoreColsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartIgnoreColsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsFastScan(FlatBufferBuilder builder, bool isFastScan)
	{
		builder.AddBool(4, isFastScan, false);
	}

	public static void AddSpecificLevelScanData(FlatBufferBuilder builder, Offset<ISpecificLevelScanData> specificLevelScanDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, specificLevelScanDataOffset.Value, 0);
	}

	public static void AddCustomScanDirectoryData(FlatBufferBuilder builder, Offset<ICustomScanDirectoryData> customScanDirectoryDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, customScanDirectoryDataOffset.Value, 0);
	}

	public static void AddCommitTasks(FlatBufferBuilder builder, VectorOffset commitTasksOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, commitTasksOffset.Value, 0);
	}

	public static VectorOffset CreateCommitTasksVector(FlatBufferBuilder builder, Offset<IVersionControlSaveConfig_CommitTasks>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCommitTasksVectorBlock(FlatBufferBuilder builder, Offset<IVersionControlSaveConfig_CommitTasks>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IVersionControlSaveConfig_CommitTasks>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCommitTasksVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IVersionControlSaveConfig_CommitTasks>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IVersionControlSaveConfig_CommitTasks>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCommitTasksVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IVersionControlSaveConfig_CommitTasks>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCommitTasksVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IVersionControlSaveConfig> EndIVersionControlSaveConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVersionControlSaveConfig>(builder.EndTable());
	}

	public IVersionControlSaveConfigT UnPack()
	{
		IVersionControlSaveConfigT versionControlSaveConfigT = new IVersionControlSaveConfigT();
		UnPackTo(versionControlSaveConfigT);
		return versionControlSaveConfigT;
	}

	public void UnPackTo(IVersionControlSaveConfigT _o)
	{
		_o.IsSwarmPassAutoSync = IsSwarmPassAutoSync;
		_o.CommitLogs = new List<ICommitLogT>();
		for (int i = 0; i < CommitLogsLength; i++)
		{
			_o.CommitLogs.Add(CommitLogs(i).HasValue ? CommitLogs(i).Value.UnPack() : null);
		}
		_o.CommitLogInputCache = CommitLogInputCache;
		_o.IgnoreCols = new List<string>();
		for (int j = 0; j < IgnoreColsLength; j++)
		{
			_o.IgnoreCols.Add(IgnoreCols(j));
		}
		_o.IsFastScan = IsFastScan;
		_o.SpecificLevelScanData = (SpecificLevelScanData.HasValue ? SpecificLevelScanData.Value.UnPack() : null);
		_o.CustomScanDirectoryData = (CustomScanDirectoryData.HasValue ? CustomScanDirectoryData.Value.UnPack() : null);
		_o.CommitTasks = new List<IVersionControlSaveConfig_CommitTasksT>();
		for (int k = 0; k < CommitTasksLength; k++)
		{
			_o.CommitTasks.Add(CommitTasks(k).HasValue ? CommitTasks(k).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IVersionControlSaveConfig> Pack(FlatBufferBuilder builder, IVersionControlSaveConfigT _o)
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
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset commitLogsOffset = default;
		if (_o.CommitLogs != null)
		{
			Offset<ICommitLog>[] array = new Offset<ICommitLog>[_o.CommitLogs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICommitLog.Pack(builder, _o.CommitLogs[i]);
			}
			commitLogsOffset = CreateCommitLogsVector(builder, array);
		}
		StringOffset commitLogInputCacheOffset = ((_o.CommitLogInputCache == null) ? default(StringOffset) : builder.CreateString(_o.CommitLogInputCache));
		VectorOffset ignoreColsOffset = default;
		if (_o.IgnoreCols != null)
		{
			StringOffset[] array2 = new StringOffset[_o.IgnoreCols.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = builder.CreateString(_o.IgnoreCols[j]);
			}
			ignoreColsOffset = CreateIgnoreColsVector(builder, array2);
		}
		Offset<ISpecificLevelScanData> specificLevelScanDataOffset = ((_o.SpecificLevelScanData == null) ? default(Offset<ISpecificLevelScanData>) : ISpecificLevelScanData.Pack(builder, _o.SpecificLevelScanData));
		Offset<ICustomScanDirectoryData> customScanDirectoryDataOffset = ((_o.CustomScanDirectoryData == null) ? default(Offset<ICustomScanDirectoryData>) : ICustomScanDirectoryData.Pack(builder, _o.CustomScanDirectoryData));
		VectorOffset commitTasksOffset = default;
		if (_o.CommitTasks != null)
		{
			Offset<IVersionControlSaveConfig_CommitTasks>[] array3 = new Offset<IVersionControlSaveConfig_CommitTasks>[_o.CommitTasks.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IVersionControlSaveConfig_CommitTasks.Pack(builder, _o.CommitTasks[k]);
			}
			commitTasksOffset = CreateCommitTasksVector(builder, array3);
		}
		return CreateIVersionControlSaveConfig(builder, _o.IsSwarmPassAutoSync, commitLogsOffset, commitLogInputCacheOffset, ignoreColsOffset, _o.IsFastScan, specificLevelScanDataOffset, customScanDirectoryDataOffset, commitTasksOffset, _o.NullMask);
	}
}

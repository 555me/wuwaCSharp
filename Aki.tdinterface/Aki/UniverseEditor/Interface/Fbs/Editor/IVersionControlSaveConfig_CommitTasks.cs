using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IVersionControlSaveConfig_CommitTasks : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int SwarmId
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

	public int ChangeListId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus? SwarmRequestStatus
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int SwarmPassDiffFilesLength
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

	public int SwarmPassOccupiedFilesLength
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

	public bool IsUpdatingSwarmPassFiles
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

	public int FilesLength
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

	public long Timestamp
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVersionControlSaveConfig_CommitTasks GetRootAsIVersionControlSaveConfig_CommitTasks(ByteBuffer _bb)
	{
		return GetRootAsIVersionControlSaveConfig_CommitTasks(_bb, default);
	}

	public static IVersionControlSaveConfig_CommitTasks GetRootAsIVersionControlSaveConfig_CommitTasks(ByteBuffer _bb, IVersionControlSaveConfig_CommitTasks obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVersionControlSaveConfig_CommitTasks __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string SwarmPassDiffFiles(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string SwarmPassOccupiedFiles(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string Files(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IVersionControlSaveConfig_CommitTasks> CreateIVersionControlSaveConfig_CommitTasks(FlatBufferBuilder builder, int SwarmId = 0, int ChangeListId = 0, Offset<IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus> SwarmRequestStatusOffset = default(Offset<IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus>), VectorOffset SwarmPassDiffFilesOffset = default(VectorOffset), VectorOffset SwarmPassOccupiedFilesOffset = default(VectorOffset), bool IsUpdatingSwarmPassFiles = false, VectorOffset FilesOffset = default(VectorOffset), long Timestamp = 0L)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddTimestamp(builder, Timestamp);
		AddFiles(builder, FilesOffset);
		AddSwarmPassOccupiedFiles(builder, SwarmPassOccupiedFilesOffset);
		AddSwarmPassDiffFiles(builder, SwarmPassDiffFilesOffset);
		AddSwarmRequestStatus(builder, SwarmRequestStatusOffset);
		AddChangeListId(builder, ChangeListId);
		AddSwarmId(builder, SwarmId);
		AddIsUpdatingSwarmPassFiles(builder, IsUpdatingSwarmPassFiles);
		return EndIVersionControlSaveConfig_CommitTasks(builder);
	}

	public static void StartIVersionControlSaveConfig_CommitTasks(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddSwarmId(FlatBufferBuilder builder, int swarmId)
	{
		builder.AddInt(0, swarmId, 0);
	}

	public static void AddChangeListId(FlatBufferBuilder builder, int changeListId)
	{
		builder.AddInt(1, changeListId, 0);
	}

	public static void AddSwarmRequestStatus(FlatBufferBuilder builder, Offset<IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus> swarmRequestStatusOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, swarmRequestStatusOffset.Value, 0);
	}

	public static void AddSwarmPassDiffFiles(FlatBufferBuilder builder, VectorOffset swarmPassDiffFilesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, swarmPassDiffFilesOffset.Value, 0);
	}

	public static VectorOffset CreateSwarmPassDiffFilesVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSwarmPassDiffFilesVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSwarmPassDiffFilesVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSwarmPassDiffFilesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSwarmPassDiffFilesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSwarmPassOccupiedFiles(FlatBufferBuilder builder, VectorOffset swarmPassOccupiedFilesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, swarmPassOccupiedFilesOffset.Value, 0);
	}

	public static VectorOffset CreateSwarmPassOccupiedFilesVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSwarmPassOccupiedFilesVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSwarmPassOccupiedFilesVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSwarmPassOccupiedFilesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSwarmPassOccupiedFilesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsUpdatingSwarmPassFiles(FlatBufferBuilder builder, bool isUpdatingSwarmPassFiles)
	{
		builder.AddBool(5, isUpdatingSwarmPassFiles, false);
	}

	public static void AddFiles(FlatBufferBuilder builder, VectorOffset filesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, filesOffset.Value, 0);
	}

	public static VectorOffset CreateFilesVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFilesVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFilesVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFilesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFilesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTimestamp(FlatBufferBuilder builder, long timestamp)
	{
		builder.AddLong(7, timestamp, 0L);
	}

	public static Offset<IVersionControlSaveConfig_CommitTasks> EndIVersionControlSaveConfig_CommitTasks(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVersionControlSaveConfig_CommitTasks>(builder.EndTable());
	}

	public IVersionControlSaveConfig_CommitTasksT UnPack()
	{
		IVersionControlSaveConfig_CommitTasksT versionControlSaveConfig_CommitTasksT = new IVersionControlSaveConfig_CommitTasksT();
		UnPackTo(versionControlSaveConfig_CommitTasksT);
		return versionControlSaveConfig_CommitTasksT;
	}

	public void UnPackTo(IVersionControlSaveConfig_CommitTasksT _o)
	{
		_o.SwarmId = SwarmId;
		_o.ChangeListId = ChangeListId;
		_o.SwarmRequestStatus = (SwarmRequestStatus.HasValue ? SwarmRequestStatus.Value.UnPack() : null);
		_o.SwarmPassDiffFiles = new List<string>();
		for (int i = 0; i < SwarmPassDiffFilesLength; i++)
		{
			_o.SwarmPassDiffFiles.Add(SwarmPassDiffFiles(i));
		}
		_o.SwarmPassOccupiedFiles = new List<string>();
		for (int j = 0; j < SwarmPassOccupiedFilesLength; j++)
		{
			_o.SwarmPassOccupiedFiles.Add(SwarmPassOccupiedFiles(j));
		}
		_o.IsUpdatingSwarmPassFiles = IsUpdatingSwarmPassFiles;
		_o.Files = new List<string>();
		for (int k = 0; k < FilesLength; k++)
		{
			_o.Files.Add(Files(k));
		}
		_o.Timestamp = Timestamp;
	}

	public static Offset<IVersionControlSaveConfig_CommitTasks> Pack(FlatBufferBuilder builder, IVersionControlSaveConfig_CommitTasksT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus> swarmRequestStatusOffset = ((_o.SwarmRequestStatus == null) ? default(Offset<IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus>) : IVersionControlSaveConfig_CommitTasks_SwarmRequestStatus.Pack(builder, _o.SwarmRequestStatus));
		VectorOffset swarmPassDiffFilesOffset = default;
		if (_o.SwarmPassDiffFiles != null)
		{
			StringOffset[] array = new StringOffset[_o.SwarmPassDiffFiles.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.SwarmPassDiffFiles[i]);
			}
			swarmPassDiffFilesOffset = CreateSwarmPassDiffFilesVector(builder, array);
		}
		VectorOffset swarmPassOccupiedFilesOffset = default;
		if (_o.SwarmPassOccupiedFiles != null)
		{
			StringOffset[] array2 = new StringOffset[_o.SwarmPassOccupiedFiles.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = builder.CreateString(_o.SwarmPassOccupiedFiles[j]);
			}
			swarmPassOccupiedFilesOffset = CreateSwarmPassOccupiedFilesVector(builder, array2);
		}
		VectorOffset filesOffset = default;
		if (_o.Files != null)
		{
			StringOffset[] array3 = new StringOffset[_o.Files.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = builder.CreateString(_o.Files[k]);
			}
			filesOffset = CreateFilesVector(builder, array3);
		}
		return CreateIVersionControlSaveConfig_CommitTasks(builder, _o.SwarmId, _o.ChangeListId, swarmRequestStatusOffset, swarmPassDiffFilesOffset, swarmPassOccupiedFilesOffset, _o.IsUpdatingSwarmPassFiles, filesOffset, _o.Timestamp);
	}
}

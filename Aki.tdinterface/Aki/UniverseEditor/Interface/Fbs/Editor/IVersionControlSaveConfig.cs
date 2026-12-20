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
}

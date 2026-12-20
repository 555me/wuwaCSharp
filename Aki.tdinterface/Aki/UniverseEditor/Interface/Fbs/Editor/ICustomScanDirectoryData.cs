using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct ICustomScanDirectoryData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsEnable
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

	public bool IsEnableBaseDirs
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int DisabledBaseDirsLength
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

	public int AppendDirsLength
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

	public bool IsSwarmDirs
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

	public static ICustomScanDirectoryData GetRootAsICustomScanDirectoryData(ByteBuffer _bb)
	{
		return GetRootAsICustomScanDirectoryData(_bb, default);
	}

	public static ICustomScanDirectoryData GetRootAsICustomScanDirectoryData(ByteBuffer _bb, ICustomScanDirectoryData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomScanDirectoryData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string DisabledBaseDirs(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public IScanDirectory? AppendDirs(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IScanDirectory).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}

using Aki.UniverseEditor.Interface.Fbs.SyncBlock;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct ILevelPlaySyncBlockContext : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESyncBlockContext Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESyncBlockContext.Quest;
			}
			return (ESyncBlockContext)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SyncBlockGroupsLength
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

	public static ILevelPlaySyncBlockContext GetRootAsILevelPlaySyncBlockContext(ByteBuffer _bb)
	{
		return GetRootAsILevelPlaySyncBlockContext(_bb, default);
	}

	public static ILevelPlaySyncBlockContext GetRootAsILevelPlaySyncBlockContext(ByteBuffer _bb, ILevelPlaySyncBlockContext obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlaySyncBlockContext __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISyncBlockGroup? SyncBlockGroups(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISyncBlockGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}

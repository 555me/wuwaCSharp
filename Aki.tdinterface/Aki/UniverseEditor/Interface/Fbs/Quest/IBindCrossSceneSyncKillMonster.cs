using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IBindCrossSceneSyncKillMonster : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityBundleIdsLength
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

	public IBindPhantomSuitDrawMonsterMechanism? MechanismType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IBindPhantomSuitDrawMonsterMechanism).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IBindCrossSceneSyncKillMonster GetRootAsIBindCrossSceneSyncKillMonster(ByteBuffer _bb)
	{
		return GetRootAsIBindCrossSceneSyncKillMonster(_bb, default);
	}

	public static IBindCrossSceneSyncKillMonster GetRootAsIBindCrossSceneSyncKillMonster(ByteBuffer _bb, IBindCrossSceneSyncKillMonster obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBindCrossSceneSyncKillMonster __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EntityBundleIds(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckCrossSceneSyncKillMonsterFinished : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SyncId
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

	public int EntityBundleId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ICheckPhantomSuitDrawMonsterFinishedMechanism? MechanismType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ICheckPhantomSuitDrawMonsterFinishedMechanism).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckCrossSceneSyncKillMonsterFinished GetRootAsICheckCrossSceneSyncKillMonsterFinished(ByteBuffer _bb)
	{
		return GetRootAsICheckCrossSceneSyncKillMonsterFinished(_bb, default);
	}

	public static ICheckCrossSceneSyncKillMonsterFinished GetRootAsICheckCrossSceneSyncKillMonsterFinished(ByteBuffer _bb, ICheckCrossSceneSyncKillMonsterFinished obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckCrossSceneSyncKillMonsterFinished __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}

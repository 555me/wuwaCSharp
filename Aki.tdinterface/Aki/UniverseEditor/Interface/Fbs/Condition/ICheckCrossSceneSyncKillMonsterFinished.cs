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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<ICheckCrossSceneSyncKillMonsterFinished> CreateICheckCrossSceneSyncKillMonsterFinished(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int SyncId = 0, int EntityBundleId = 0, ECompare Compare = ECompare.Eq)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEntityBundleId(builder, EntityBundleId);
		AddSyncId(builder, SyncId);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckCrossSceneSyncKillMonsterFinished(builder);
	}

	public static void StartICheckCrossSceneSyncKillMonsterFinished(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSyncId(FlatBufferBuilder builder, int syncId)
	{
		builder.AddInt(1, syncId, 0);
	}

	public static void AddEntityBundleId(FlatBufferBuilder builder, int entityBundleId)
	{
		builder.AddInt(2, entityBundleId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(3, (byte)compare, (byte)0);
	}

	public static Offset<ICheckCrossSceneSyncKillMonsterFinished> EndICheckCrossSceneSyncKillMonsterFinished(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckCrossSceneSyncKillMonsterFinished>(builder.EndTable());
	}

	public ICheckCrossSceneSyncKillMonsterFinishedT UnPack()
	{
		ICheckCrossSceneSyncKillMonsterFinishedT checkCrossSceneSyncKillMonsterFinishedT = new ICheckCrossSceneSyncKillMonsterFinishedT();
		UnPackTo(checkCrossSceneSyncKillMonsterFinishedT);
		return checkCrossSceneSyncKillMonsterFinishedT;
	}

	public void UnPackTo(ICheckCrossSceneSyncKillMonsterFinishedT _o)
	{
		_o.Type = Type;
		_o.SyncId = SyncId;
		_o.EntityBundleId = EntityBundleId;
		_o.Compare = Compare;
	}

	public static Offset<ICheckCrossSceneSyncKillMonsterFinished> Pack(FlatBufferBuilder builder, ICheckCrossSceneSyncKillMonsterFinishedT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckCrossSceneSyncKillMonsterFinished(builder, _o.Type, _o.SyncId, _o.EntityBundleId, _o.Compare);
	}
}

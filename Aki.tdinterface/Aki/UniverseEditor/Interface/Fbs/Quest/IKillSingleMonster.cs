using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IKillSingleMonster : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public int AddTime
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IKillSingleMonster GetRootAsIKillSingleMonster(ByteBuffer _bb)
	{
		return GetRootAsIKillSingleMonster(_bb, default);
	}

	public static IKillSingleMonster GetRootAsIKillSingleMonster(ByteBuffer _bb, IKillSingleMonster obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IKillSingleMonster __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IKillSingleMonster> CreateIKillSingleMonster(FlatBufferBuilder builder, int EntityId = 0, int AddTime = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAddTime(builder, AddTime);
		AddEntityId(builder, EntityId);
		return EndIKillSingleMonster(builder);
	}

	public static void StartIKillSingleMonster(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddAddTime(FlatBufferBuilder builder, int addTime)
	{
		builder.AddInt(1, addTime, 0);
	}

	public static Offset<IKillSingleMonster> EndIKillSingleMonster(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IKillSingleMonster>(builder.EndTable());
	}

	public IKillSingleMonsterT UnPack()
	{
		IKillSingleMonsterT killSingleMonsterT = new IKillSingleMonsterT();
		UnPackTo(killSingleMonsterT);
		return killSingleMonsterT;
	}

	public void UnPackTo(IKillSingleMonsterT _o)
	{
		_o.EntityId = EntityId;
		_o.AddTime = AddTime;
	}

	public static Offset<IKillSingleMonster> Pack(FlatBufferBuilder builder, IKillSingleMonsterT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIKillSingleMonster(builder, _o.EntityId, _o.AddTime);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITrapDefensePlayerOperationSpawnMonster : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrapDefensePlayerOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrapDefensePlayerOperationType.SpawnMonster;
			}
			return (ETrapDefensePlayerOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrapDefensePlayerOperationSpawnMonster GetRootAsITrapDefensePlayerOperationSpawnMonster(ByteBuffer _bb)
	{
		return GetRootAsITrapDefensePlayerOperationSpawnMonster(_bb, default);
	}

	public static ITrapDefensePlayerOperationSpawnMonster GetRootAsITrapDefensePlayerOperationSpawnMonster(ByteBuffer _bb, ITrapDefensePlayerOperationSpawnMonster obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefensePlayerOperationSpawnMonster __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrapDefensePlayerOperationSpawnMonster> CreateITrapDefensePlayerOperationSpawnMonster(FlatBufferBuilder builder, ETrapDefensePlayerOperationType Type = ETrapDefensePlayerOperationType.SpawnMonster)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITrapDefensePlayerOperationSpawnMonster(builder);
	}

	public static void StartITrapDefensePlayerOperationSpawnMonster(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETrapDefensePlayerOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITrapDefensePlayerOperationSpawnMonster> EndITrapDefensePlayerOperationSpawnMonster(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefensePlayerOperationSpawnMonster>(builder.EndTable());
	}

	public ITrapDefensePlayerOperationSpawnMonsterT UnPack()
	{
		ITrapDefensePlayerOperationSpawnMonsterT trapDefensePlayerOperationSpawnMonsterT = new ITrapDefensePlayerOperationSpawnMonsterT();
		UnPackTo(trapDefensePlayerOperationSpawnMonsterT);
		return trapDefensePlayerOperationSpawnMonsterT;
	}

	public void UnPackTo(ITrapDefensePlayerOperationSpawnMonsterT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITrapDefensePlayerOperationSpawnMonster> Pack(FlatBufferBuilder builder, ITrapDefensePlayerOperationSpawnMonsterT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrapDefensePlayerOperationSpawnMonster(builder, _o.Type);
	}
}

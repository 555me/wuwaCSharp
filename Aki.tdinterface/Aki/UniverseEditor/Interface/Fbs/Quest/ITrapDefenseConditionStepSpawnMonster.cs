using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrapDefenseConditionStepSpawnMonster : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrapDefenseConditionStep Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrapDefenseConditionStep.Reward;
			}
			return (ETrapDefenseConditionStep)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrapDefenseConditionStepSpawnMonster GetRootAsITrapDefenseConditionStepSpawnMonster(ByteBuffer _bb)
	{
		return GetRootAsITrapDefenseConditionStepSpawnMonster(_bb, default);
	}

	public static ITrapDefenseConditionStepSpawnMonster GetRootAsITrapDefenseConditionStepSpawnMonster(ByteBuffer _bb, ITrapDefenseConditionStepSpawnMonster obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefenseConditionStepSpawnMonster __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrapDefenseConditionStepSpawnMonster> CreateITrapDefenseConditionStepSpawnMonster(FlatBufferBuilder builder, ETrapDefenseConditionStep Type = ETrapDefenseConditionStep.Reward)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITrapDefenseConditionStepSpawnMonster(builder);
	}

	public static void StartITrapDefenseConditionStepSpawnMonster(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETrapDefenseConditionStep type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITrapDefenseConditionStepSpawnMonster> EndITrapDefenseConditionStepSpawnMonster(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefenseConditionStepSpawnMonster>(builder.EndTable());
	}

	public ITrapDefenseConditionStepSpawnMonsterT UnPack()
	{
		ITrapDefenseConditionStepSpawnMonsterT trapDefenseConditionStepSpawnMonsterT = new ITrapDefenseConditionStepSpawnMonsterT();
		UnPackTo(trapDefenseConditionStepSpawnMonsterT);
		return trapDefenseConditionStepSpawnMonsterT;
	}

	public void UnPackTo(ITrapDefenseConditionStepSpawnMonsterT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITrapDefenseConditionStepSpawnMonster> Pack(FlatBufferBuilder builder, ITrapDefenseConditionStepSpawnMonsterT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrapDefenseConditionStepSpawnMonster(builder, _o.Type);
	}
}

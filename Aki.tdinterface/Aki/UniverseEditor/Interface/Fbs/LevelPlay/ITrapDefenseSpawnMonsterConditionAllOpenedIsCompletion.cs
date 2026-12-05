using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrapDefenseSpawnMonsterCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrapDefenseSpawnMonsterCondition.Completed;
			}
			return (ETrapDefenseSpawnMonsterCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion GetRootAsITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion(ByteBuffer _bb)
	{
		return GetRootAsITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion(_bb, default);
	}

	public static ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion GetRootAsITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion(ByteBuffer _bb, ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion> CreateITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion(FlatBufferBuilder builder, ETrapDefenseSpawnMonsterCondition Type = ETrapDefenseSpawnMonsterCondition.Completed)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion(builder);
	}

	public static void StartITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETrapDefenseSpawnMonsterCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion> EndITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion>(builder.EndTable());
	}

	public ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletionT UnPack()
	{
		ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletionT trapDefenseSpawnMonsterConditionAllOpenedIsCompletionT = new ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletionT();
		UnPackTo(trapDefenseSpawnMonsterConditionAllOpenedIsCompletionT);
		return trapDefenseSpawnMonsterConditionAllOpenedIsCompletionT;
	}

	public void UnPackTo(ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion> Pack(FlatBufferBuilder builder, ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion(builder, _o.Type);
	}
}

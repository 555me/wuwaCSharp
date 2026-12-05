using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpawnMonsterCompleteCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpawnMonsterCompleteCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpawnMonsterCompleteCondition.AllKill;
			}
			return (ESpawnMonsterCompleteCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpawnMonsterCompleteCondition GetRootAsISpawnMonsterCompleteCondition(ByteBuffer _bb)
	{
		return GetRootAsISpawnMonsterCompleteCondition(_bb, default);
	}

	public static ISpawnMonsterCompleteCondition GetRootAsISpawnMonsterCompleteCondition(ByteBuffer _bb, ISpawnMonsterCompleteCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnMonsterCompleteCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpawnMonsterCompleteCondition> CreateISpawnMonsterCompleteCondition(FlatBufferBuilder builder, ESpawnMonsterCompleteCondition Type = ESpawnMonsterCompleteCondition.AllKill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISpawnMonsterCompleteCondition(builder);
	}

	public static void StartISpawnMonsterCompleteCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpawnMonsterCompleteCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISpawnMonsterCompleteCondition> EndISpawnMonsterCompleteCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpawnMonsterCompleteCondition>(builder.EndTable());
	}

	public ISpawnMonsterCompleteConditionT UnPack()
	{
		ISpawnMonsterCompleteConditionT spawnMonsterCompleteConditionT = new ISpawnMonsterCompleteConditionT();
		UnPackTo(spawnMonsterCompleteConditionT);
		return spawnMonsterCompleteConditionT;
	}

	public void UnPackTo(ISpawnMonsterCompleteConditionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISpawnMonsterCompleteCondition> Pack(FlatBufferBuilder builder, ISpawnMonsterCompleteConditionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISpawnMonsterCompleteCondition(builder, _o.Type);
	}
}

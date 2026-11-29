using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpawnMonsterStartCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpawnMonsterStartCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpawnMonsterStartCondition.Immediate;
			}
			return (ESpawnMonsterStartCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpawnMonsterStartCondition GetRootAsISpawnMonsterStartCondition(ByteBuffer _bb)
	{
		return GetRootAsISpawnMonsterStartCondition(_bb, default);
	}

	public static ISpawnMonsterStartCondition GetRootAsISpawnMonsterStartCondition(ByteBuffer _bb, ISpawnMonsterStartCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnMonsterStartCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpawnMonsterStartCondition> CreateISpawnMonsterStartCondition(FlatBufferBuilder builder, ESpawnMonsterStartCondition Type = ESpawnMonsterStartCondition.Immediate)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISpawnMonsterStartCondition(builder);
	}

	public static void StartISpawnMonsterStartCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpawnMonsterStartCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISpawnMonsterStartCondition> EndISpawnMonsterStartCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpawnMonsterStartCondition>(builder.EndTable());
	}

	public ISpawnMonsterStartConditionT UnPack()
	{
		ISpawnMonsterStartConditionT spawnMonsterStartConditionT = new ISpawnMonsterStartConditionT();
		UnPackTo(spawnMonsterStartConditionT);
		return spawnMonsterStartConditionT;
	}

	public void UnPackTo(ISpawnMonsterStartConditionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISpawnMonsterStartCondition> Pack(FlatBufferBuilder builder, ISpawnMonsterStartConditionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISpawnMonsterStartCondition(builder, _o.Type);
	}
}

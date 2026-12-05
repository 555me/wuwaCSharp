using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IMonsterBuffContainer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetBuffContainer Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetBuffContainer.Monster;
			}
			return (ETargetBuffContainer)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MonsterEntityId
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

	public static IMonsterBuffContainer GetRootAsIMonsterBuffContainer(ByteBuffer _bb)
	{
		return GetRootAsIMonsterBuffContainer(_bb, default);
	}

	public static IMonsterBuffContainer GetRootAsIMonsterBuffContainer(ByteBuffer _bb, IMonsterBuffContainer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterBuffContainer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterBuffContainer> CreateIMonsterBuffContainer(FlatBufferBuilder builder, ETargetBuffContainer Type = ETargetBuffContainer.Monster, int MonsterEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMonsterEntityId(builder, MonsterEntityId);
		AddType(builder, Type);
		return EndIMonsterBuffContainer(builder);
	}

	public static void StartIMonsterBuffContainer(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetBuffContainer type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMonsterEntityId(FlatBufferBuilder builder, int monsterEntityId)
	{
		builder.AddInt(1, monsterEntityId, 0);
	}

	public static Offset<IMonsterBuffContainer> EndIMonsterBuffContainer(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterBuffContainer>(builder.EndTable());
	}

	public IMonsterBuffContainerT UnPack()
	{
		IMonsterBuffContainerT monsterBuffContainerT = new IMonsterBuffContainerT();
		UnPackTo(monsterBuffContainerT);
		return monsterBuffContainerT;
	}

	public void UnPackTo(IMonsterBuffContainerT _o)
	{
		_o.Type = Type;
		_o.MonsterEntityId = MonsterEntityId;
	}

	public static Offset<IMonsterBuffContainer> Pack(FlatBufferBuilder builder, IMonsterBuffContainerT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMonsterBuffContainer(builder, _o.Type, _o.MonsterEntityId);
	}
}

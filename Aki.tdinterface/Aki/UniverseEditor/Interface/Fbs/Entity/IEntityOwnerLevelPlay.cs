using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityOwnerLevelPlay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntityOwnerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntityOwnerType.Quest;
			}
			return (EEntityOwnerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LevelPlayId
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

	public static IEntityOwnerLevelPlay GetRootAsIEntityOwnerLevelPlay(ByteBuffer _bb)
	{
		return GetRootAsIEntityOwnerLevelPlay(_bb, default);
	}

	public static IEntityOwnerLevelPlay GetRootAsIEntityOwnerLevelPlay(ByteBuffer _bb, IEntityOwnerLevelPlay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityOwnerLevelPlay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityOwnerLevelPlay> CreateIEntityOwnerLevelPlay(FlatBufferBuilder builder, EEntityOwnerType Type = EEntityOwnerType.Quest, int LevelPlayId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLevelPlayId(builder, LevelPlayId);
		AddType(builder, Type);
		return EndIEntityOwnerLevelPlay(builder);
	}

	public static void StartIEntityOwnerLevelPlay(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEntityOwnerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelPlayId(FlatBufferBuilder builder, int levelPlayId)
	{
		builder.AddInt(1, levelPlayId, 0);
	}

	public static Offset<IEntityOwnerLevelPlay> EndIEntityOwnerLevelPlay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityOwnerLevelPlay>(builder.EndTable());
	}

	public IEntityOwnerLevelPlayT UnPack()
	{
		IEntityOwnerLevelPlayT entityOwnerLevelPlayT = new IEntityOwnerLevelPlayT();
		UnPackTo(entityOwnerLevelPlayT);
		return entityOwnerLevelPlayT;
	}

	public void UnPackTo(IEntityOwnerLevelPlayT _o)
	{
		_o.Type = Type;
		_o.LevelPlayId = LevelPlayId;
	}

	public static Offset<IEntityOwnerLevelPlay> Pack(FlatBufferBuilder builder, IEntityOwnerLevelPlayT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEntityOwnerLevelPlay(builder, _o.Type, _o.LevelPlayId);
	}
}

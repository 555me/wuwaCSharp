using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct ITargetLevelEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetType.Player;
			}
			return (ETargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public static ITargetLevelEntity GetRootAsITargetLevelEntity(ByteBuffer _bb)
	{
		return GetRootAsITargetLevelEntity(_bb, default);
	}

	public static ITargetLevelEntity GetRootAsITargetLevelEntity(ByteBuffer _bb, ITargetLevelEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITargetLevelEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITargetLevelEntity> CreateITargetLevelEntity(FlatBufferBuilder builder, ETargetType Type = ETargetType.Player, int Id = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddId(builder, Id);
		AddType(builder, Type);
		return EndITargetLevelEntity(builder);
	}

	public static void StartITargetLevelEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static Offset<ITargetLevelEntity> EndITargetLevelEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITargetLevelEntity>(builder.EndTable());
	}

	public ITargetLevelEntityT UnPack()
	{
		ITargetLevelEntityT targetLevelEntityT = new ITargetLevelEntityT();
		UnPackTo(targetLevelEntityT);
		return targetLevelEntityT;
	}

	public void UnPackTo(ITargetLevelEntityT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
	}

	public static Offset<ITargetLevelEntity> Pack(FlatBufferBuilder builder, ITargetLevelEntityT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITargetLevelEntity(builder, _o.Type, _o.Id);
	}
}

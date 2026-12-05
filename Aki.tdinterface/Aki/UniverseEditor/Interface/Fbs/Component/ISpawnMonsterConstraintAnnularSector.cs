using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpawnMonsterConstraintAnnularSector : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpawnMonsterConstraint Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpawnMonsterConstraint.CharacterForwardAnnularSector;
			}
			return (ESpawnMonsterConstraint)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float InnerRadius
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float OuterRadius
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Angle
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpawnMonsterConstraintAnnularSector GetRootAsISpawnMonsterConstraintAnnularSector(ByteBuffer _bb)
	{
		return GetRootAsISpawnMonsterConstraintAnnularSector(_bb, default);
	}

	public static ISpawnMonsterConstraintAnnularSector GetRootAsISpawnMonsterConstraintAnnularSector(ByteBuffer _bb, ISpawnMonsterConstraintAnnularSector obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnMonsterConstraintAnnularSector __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpawnMonsterConstraintAnnularSector> CreateISpawnMonsterConstraintAnnularSector(FlatBufferBuilder builder, ESpawnMonsterConstraint Type = ESpawnMonsterConstraint.CharacterForwardAnnularSector, float InnerRadius = 0f, float OuterRadius = 0f, float Angle = 0f)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddAngle(builder, Angle);
		AddOuterRadius(builder, OuterRadius);
		AddInnerRadius(builder, InnerRadius);
		AddType(builder, Type);
		return EndISpawnMonsterConstraintAnnularSector(builder);
	}

	public static void StartISpawnMonsterConstraintAnnularSector(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ESpawnMonsterConstraint type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddInnerRadius(FlatBufferBuilder builder, float innerRadius)
	{
		builder.AddFloat(1, innerRadius, 0.0);
	}

	public static void AddOuterRadius(FlatBufferBuilder builder, float outerRadius)
	{
		builder.AddFloat(2, outerRadius, 0.0);
	}

	public static void AddAngle(FlatBufferBuilder builder, float angle)
	{
		builder.AddFloat(3, angle, 0.0);
	}

	public static Offset<ISpawnMonsterConstraintAnnularSector> EndISpawnMonsterConstraintAnnularSector(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpawnMonsterConstraintAnnularSector>(builder.EndTable());
	}

	public ISpawnMonsterConstraintAnnularSectorT UnPack()
	{
		ISpawnMonsterConstraintAnnularSectorT spawnMonsterConstraintAnnularSectorT = new ISpawnMonsterConstraintAnnularSectorT();
		UnPackTo(spawnMonsterConstraintAnnularSectorT);
		return spawnMonsterConstraintAnnularSectorT;
	}

	public void UnPackTo(ISpawnMonsterConstraintAnnularSectorT _o)
	{
		_o.Type = Type;
		_o.InnerRadius = InnerRadius;
		_o.OuterRadius = OuterRadius;
		_o.Angle = Angle;
	}

	public static Offset<ISpawnMonsterConstraintAnnularSector> Pack(FlatBufferBuilder builder, ISpawnMonsterConstraintAnnularSectorT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISpawnMonsterConstraintAnnularSector(builder, _o.Type, _o.InnerRadius, _o.OuterRadius, _o.Angle);
	}
}

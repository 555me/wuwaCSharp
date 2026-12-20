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
}

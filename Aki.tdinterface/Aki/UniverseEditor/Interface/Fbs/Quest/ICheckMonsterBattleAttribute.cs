using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICheckMonsterBattleAttribute : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetBattleAttribute Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetBattleAttribute.Player;
			}
			return (ETargetBattleAttribute)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IHealthAttributeToTarget? Option
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IHealthAttributeToTarget).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EntityIdsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static ICheckMonsterBattleAttribute GetRootAsICheckMonsterBattleAttribute(ByteBuffer _bb)
	{
		return GetRootAsICheckMonsterBattleAttribute(_bb, default);
	}

	public static ICheckMonsterBattleAttribute GetRootAsICheckMonsterBattleAttribute(ByteBuffer _bb, ICheckMonsterBattleAttribute obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckMonsterBattleAttribute __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}

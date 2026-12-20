using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestPlayerBeDamage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayerHitStatisticsType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayerHitStatisticsType.HitCount;
			}
			return (EPlayerHitStatisticsType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPlayerDamageInfoType StatisticsType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPlayerDamageInfoType.DamagePoint;
			}
			return (EPlayerDamageInfoType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IQuestPlayerBeDamage GetRootAsIQuestPlayerBeDamage(ByteBuffer _bb)
	{
		return GetRootAsIQuestPlayerBeDamage(_bb, default);
	}

	public static IQuestPlayerBeDamage GetRootAsIQuestPlayerBeDamage(ByteBuffer _bb, IQuestPlayerBeDamage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestPlayerBeDamage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}

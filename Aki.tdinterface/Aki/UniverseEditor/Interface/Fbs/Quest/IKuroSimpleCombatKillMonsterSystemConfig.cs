using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IKuroSimpleCombatKillMonsterSystemConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnableSystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnableSystemType.GradingSystem;
			}
			return (EEnableSystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IKuroSimpleCombatKillMonsterSystemConfig GetRootAsIKuroSimpleCombatKillMonsterSystemConfig(ByteBuffer _bb)
	{
		return GetRootAsIKuroSimpleCombatKillMonsterSystemConfig(_bb, default);
	}

	public static IKuroSimpleCombatKillMonsterSystemConfig GetRootAsIKuroSimpleCombatKillMonsterSystemConfig(ByteBuffer _bb, IKuroSimpleCombatKillMonsterSystemConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IKuroSimpleCombatKillMonsterSystemConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}

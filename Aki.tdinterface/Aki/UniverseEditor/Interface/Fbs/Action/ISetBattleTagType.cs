using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetBattleTagType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetBattleTagType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetBattleTagType.BattleMonsterLanding;
			}
			return (ESetBattleTagType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISetBattleTagType GetRootAsISetBattleTagType(ByteBuffer _bb)
	{
		return GetRootAsISetBattleTagType(_bb, default);
	}

	public static ISetBattleTagType GetRootAsISetBattleTagType(ByteBuffer _bb, ISetBattleTagType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetBattleTagType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetBattleState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TStateOption StateOptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TStateOption.NONE;
			}
			return (TStateOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISetBattleState GetRootAsISetBattleState(ByteBuffer _bb)
	{
		return GetRootAsISetBattleState(_bb, default);
	}

	public static ISetBattleState GetRootAsISetBattleState(ByteBuffer _bb, ISetBattleState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetBattleState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? StateOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public INotifyMonsterPerception StateOptionAsINotifyMonsterPerception()
	{
		return this.StateOption<INotifyMonsterPerception>().Value;
	}

	public INotifyMonsterPlayStandbyTags StateOptionAsINotifyMonsterPlayStandbyTags()
	{
		return this.StateOption<INotifyMonsterPlayStandbyTags>().Value;
	}

	public ISetBattleTag StateOptionAsISetBattleTag()
	{
		return this.StateOption<ISetBattleTag>().Value;
	}
}

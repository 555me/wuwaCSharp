using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckRogueState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRogueStateType ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TRogueStateType.NONE;
			}
			return (TRogueStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckRogueState GetRootAsICheckRogueState(ByteBuffer _bb)
	{
		return GetRootAsICheckRogueState(_bb, default);
	}

	public static ICheckRogueState GetRootAsICheckRogueState(ByteBuffer _bb, ICheckRogueState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckRogueState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICheckRogueMiracleCreation ConfigAsICheckRogueMiracleCreation()
	{
		return this.Config<ICheckRogueMiracleCreation>().Value;
	}

	public ICheckRogueTalent ConfigAsICheckRogueTalent()
	{
		return this.Config<ICheckRogueTalent>().Value;
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientSetSeasonState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int VolumeId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TClientSetSeasonState ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TClientSetSeasonState.NONE;
			}
			return (TClientSetSeasonState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IClientSetSeasonState GetRootAsIClientSetSeasonState(ByteBuffer _bb)
	{
		return GetRootAsIClientSetSeasonState(_bb, default);
	}

	public static IClientSetSeasonState GetRootAsIClientSetSeasonState(ByteBuffer _bb, IClientSetSeasonState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientSetSeasonState __assign(int _i, ByteBuffer _bb)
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

	public ILoopSeasonChange ConfigAsILoopSeasonChange()
	{
		return this.Config<ILoopSeasonChange>().Value;
	}

	public ISwitchSeason ConfigAsISwitchSeason()
	{
		return this.Config<ISwitchSeason>().Value;
	}
}

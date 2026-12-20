using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetSportsState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSportState ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSportState.NONE;
			}
			return (TSportState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISetSportsState GetRootAsISetSportsState(ByteBuffer _bb)
	{
		return GetRootAsISetSportsState(_bb, default);
	}

	public static ISetSportsState GetRootAsISetSportsState(ByteBuffer _bb, ISetSportsState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetSportsState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPetalFlyConfig ConfigAsIPetalFlyConfig()
	{
		return this.Config<IPetalFlyConfig>().Value;
	}

	public IPetalGrabConfig ConfigAsIPetalGrabConfig()
	{
		return this.Config<IPetalGrabConfig>().Value;
	}

	public ISkiConfig ConfigAsISkiConfig()
	{
		return this.Config<ISkiConfig>().Value;
	}

	public ISlideConfig ConfigAsISlideConfig()
	{
		return this.Config<ISlideConfig>().Value;
	}
}

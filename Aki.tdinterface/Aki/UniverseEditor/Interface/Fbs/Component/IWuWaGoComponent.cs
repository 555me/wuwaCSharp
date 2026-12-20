using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TWuWaGoEntityData WuWaGoEntityType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TWuWaGoEntityData.NONE;
			}
			return (TWuWaGoEntityData)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OpenAddClientTagsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IWuWaGoComponent GetRootAsIWuWaGoComponent(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoComponent(_bb, default);
	}

	public static IWuWaGoComponent GetRootAsIWuWaGoComponent(ByteBuffer _bb, IWuWaGoComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? WuWaGoEntity<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IWuWaGoBowTrap WuWaGoEntityAsIWuWaGoBowTrap()
	{
		return this.WuWaGoEntity<IWuWaGoBowTrap>().Value;
	}

	public IWuWaGoEndGrid WuWaGoEntityAsIWuWaGoEndGrid()
	{
		return this.WuWaGoEntity<IWuWaGoEndGrid>().Value;
	}

	public IWuWaGoGear WuWaGoEntityAsIWuWaGoGear()
	{
		return this.WuWaGoEntity<IWuWaGoGear>().Value;
	}

	public IWuWaGoLevelCenter WuWaGoEntityAsIWuWaGoLevelCenter()
	{
		return this.WuWaGoEntity<IWuWaGoLevelCenter>().Value;
	}

	public IWuWaGoMovableFloor WuWaGoEntityAsIWuWaGoMovableFloor()
	{
		return this.WuWaGoEntity<IWuWaGoMovableFloor>().Value;
	}

	public IWuWaGoPressureTrigger WuWaGoEntityAsIWuWaGoPressureTrigger()
	{
		return this.WuWaGoEntity<IWuWaGoPressureTrigger>().Value;
	}

	public IWuWaGoPullRod WuWaGoEntityAsIWuWaGoPullRod()
	{
		return this.WuWaGoEntity<IWuWaGoPullRod>().Value;
	}

	public IWuWaGoSaveGrid WuWaGoEntityAsIWuWaGoSaveGrid()
	{
		return this.WuWaGoEntity<IWuWaGoSaveGrid>().Value;
	}

	public IWuWaGoSpikeTrap WuWaGoEntityAsIWuWaGoSpikeTrap()
	{
		return this.WuWaGoEntity<IWuWaGoSpikeTrap>().Value;
	}

	public IWuWaGoStartGrid WuWaGoEntityAsIWuWaGoStartGrid()
	{
		return this.WuWaGoEntity<IWuWaGoStartGrid>().Value;
	}

	public int OpenAddClientTags(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}

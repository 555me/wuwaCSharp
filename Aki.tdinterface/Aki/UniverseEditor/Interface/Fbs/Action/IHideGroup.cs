using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHideGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string GroupKey
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public THideGroupConfig HideConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return THideGroupConfig.NONE;
			}
			return (THideGroupConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsHidePasserByNpc
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static IHideGroup GetRootAsIHideGroup(ByteBuffer _bb)
	{
		return GetRootAsIHideGroup(_bb, default);
	}

	public static IHideGroup GetRootAsIHideGroup(ByteBuffer _bb, IHideGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHideGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? HideConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHideSpecifyDataLayers HideConfigAsIHideSpecifyDataLayers()
	{
		return this.HideConfig<IHideSpecifyDataLayers>().Value;
	}

	public IHideSpecifyEntityGroup HideConfigAsIHideSpecifyEntityGroup()
	{
		return this.HideConfig<IHideSpecifyEntityGroup>().Value;
	}

	public IHideSpecifyLevelPlayGroup HideConfigAsIHideSpecifyLevelPlayGroup()
	{
		return this.HideConfig<IHideSpecifyLevelPlayGroup>().Value;
	}

	public IHideWorldEntityAndLevelPlayGroup HideConfigAsIHideWorldEntityAndLevelPlayGroup()
	{
		return this.HideConfig<IHideWorldEntityAndLevelPlayGroup>().Value;
	}

	public IHideWorldMonsterAndMonsterTreasureGroup HideConfigAsIHideWorldMonsterAndMonsterTreasureGroup()
	{
		return this.HideConfig<IHideWorldMonsterAndMonsterTreasureGroup>().Value;
	}
}

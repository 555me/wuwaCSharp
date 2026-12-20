using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IWoodenBoxProliferateParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EParamsPreset Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EParamsPreset.Decal;
			}
			return (EParamsPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TWoodenBoxProliferateSpawnConfig SpawnConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TWoodenBoxProliferateSpawnConfig.NONE;
			}
			return (TWoodenBoxProliferateSpawnConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EWoodenBoxProliferateVisualType ProliferateVisualType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EWoodenBoxProliferateVisualType.SlenderJadeBamboo;
			}
			return (EWoodenBoxProliferateVisualType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string ProliferateReadyState
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ProliferatedState
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float ProliferateDuration
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IWoodenBoxProliferateParams GetRootAsIWoodenBoxProliferateParams(ByteBuffer _bb)
	{
		return GetRootAsIWoodenBoxProliferateParams(_bb, default);
	}

	public static IWoodenBoxProliferateParams GetRootAsIWoodenBoxProliferateParams(ByteBuffer _bb, IWoodenBoxProliferateParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWoodenBoxProliferateParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? SpawnConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IWoodenBoxProliferatePositionList SpawnConfigAsIWoodenBoxProliferatePositionList()
	{
		return this.SpawnConfig<IWoodenBoxProliferatePositionList>().Value;
	}

	public IWoodenBoxProliferateRandomInRange SpawnConfigAsIWoodenBoxProliferateRandomInRange()
	{
		return this.SpawnConfig<IWoodenBoxProliferateRandomInRange>().Value;
	}
}

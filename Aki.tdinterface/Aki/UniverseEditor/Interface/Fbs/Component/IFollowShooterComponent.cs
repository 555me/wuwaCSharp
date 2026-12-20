using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowShooterComponent : IFlatbufferObject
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

	public string Config
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TFollowShooterConfig TypeConfigType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TFollowShooterConfig.NONE;
			}
			return (TFollowShooterConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LockableCategoriesLength
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IFollowShooterComponent GetRootAsIFollowShooterComponent(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterComponent(_bb, default);
	}

	public static IFollowShooterComponent GetRootAsIFollowShooterComponent(ByteBuffer _bb, IFollowShooterComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TypeConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFollowShooterBlackRockGunConfig TypeConfigAsIFollowShooterBlackRockGunConfig()
	{
		return this.TypeConfig<IFollowShooterBlackRockGunConfig>().Value;
	}

	public IFollowShooterJellyFishConfig TypeConfigAsIFollowShooterJellyFishConfig()
	{
		return this.TypeConfig<IFollowShooterJellyFishConfig>().Value;
	}

	public IEntityCategory? LockableCategories(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityCategory).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}

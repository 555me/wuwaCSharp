using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMechStunt : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TMechStuntConfig StuntConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TMechStuntConfig.NONE;
			}
			return (TMechStuntConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? TargetPos
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool CanInterrupt
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IMechStunt GetRootAsIMechStunt(ByteBuffer _bb)
	{
		return GetRootAsIMechStunt(_bb, default);
	}

	public static IMechStunt GetRootAsIMechStunt(ByteBuffer _bb, IMechStunt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechStunt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? StuntConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMechStuntBurrow StuntConfigAsIMechStuntBurrow()
	{
		return this.StuntConfig<IMechStuntBurrow>().Value;
	}

	public IMechStuntClimbFly StuntConfigAsIMechStuntClimbFly()
	{
		return this.StuntConfig<IMechStuntClimbFly>().Value;
	}

	public IMechStuntDive StuntConfigAsIMechStuntDive()
	{
		return this.StuntConfig<IMechStuntDive>().Value;
	}

	public IMechStuntHighSpeed StuntConfigAsIMechStuntHighSpeed()
	{
		return this.StuntConfig<IMechStuntHighSpeed>().Value;
	}

	public IMechStuntLevelFly StuntConfigAsIMechStuntLevelFly()
	{
		return this.StuntConfig<IMechStuntLevelFly>().Value;
	}

	public IMechStuntWater StuntConfigAsIMechStuntWater()
	{
		return this.StuntConfig<IMechStuntWater>().Value;
	}
}

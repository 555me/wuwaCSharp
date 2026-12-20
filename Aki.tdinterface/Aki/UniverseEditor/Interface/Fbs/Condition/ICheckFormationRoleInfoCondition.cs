using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckFormationRoleInfoCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TCheckFormationRoleInfo OptionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCheckFormationRoleInfo.NONE;
			}
			return (TCheckFormationRoleInfo)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckFormationRoleInfoCondition GetRootAsICheckFormationRoleInfoCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckFormationRoleInfoCondition(_bb, default);
	}

	public static ICheckFormationRoleInfoCondition GetRootAsICheckFormationRoleInfoCondition(ByteBuffer _bb, ICheckFormationRoleInfoCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckFormationRoleInfoCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFeatureCollectionLevel OptionAsIFeatureCollectionLevel()
	{
		return this.Option<IFeatureCollectionLevel>().Value;
	}

	public IHasEquippedVision OptionAsIHasEquippedVision()
	{
		return this.Option<IHasEquippedVision>().Value;
	}

	public IHasUpgradableVision OptionAsIHasUpgradableVision()
	{
		return this.Option<IHasUpgradableVision>().Value;
	}

	public IRoleLevel OptionAsIRoleLevel()
	{
		return this.Option<IRoleLevel>().Value;
	}

	public IWeaponLevel OptionAsIWeaponLevel()
	{
		return this.Option<IWeaponLevel>().Value;
	}
}

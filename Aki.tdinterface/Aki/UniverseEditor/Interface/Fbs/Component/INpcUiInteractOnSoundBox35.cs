using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcUiInteractOnSoundBox35 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcUiInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcUiInteractType.HandInItem;
			}
			return (ENpcUiInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string EnterMontage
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

	public string StandByMontage
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ShopSuccessMontage
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IPlayFlow? EnterFlow
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPlayFlow? ShopSuccessFlow
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPlayFlow? ShopFailedFlow
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string UpgradeSequence
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IPlayFlow? UpgradeFlow
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TMontageConfig ExitMontageType
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return TMontageConfig.NONE;
			}
			return (TMontageConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPlayFlow? ExitFlow
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static INpcUiInteractOnSoundBox35 GetRootAsINpcUiInteractOnSoundBox35(ByteBuffer _bb)
	{
		return GetRootAsINpcUiInteractOnSoundBox35(_bb, default);
	}

	public static INpcUiInteractOnSoundBox35 GetRootAsINpcUiInteractOnSoundBox35(ByteBuffer _bb, INpcUiInteractOnSoundBox35 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcUiInteractOnSoundBox35 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ExitMontage<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMontageAsset ExitMontageAsIMontageAsset()
	{
		return this.ExitMontage<IMontageAsset>().Value;
	}

	public IMontageRegistered ExitMontageAsIMontageRegistered()
	{
		return this.ExitMontage<IMontageRegistered>().Value;
	}
}

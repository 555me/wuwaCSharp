using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcUiInteractOnVillageInfr : IFlatbufferObject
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

	public TMontageConfig EnterMontageType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TMontageConfig.NONE;
			}
			return (TMontageConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TMontageConfig DeliverSuccessMontageType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TMontageConfig.NONE;
			}
			return (TMontageConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TMontageConfig CompleteMontageType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return TMontageConfig.NONE;
			}
			return (TMontageConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPlayFlow? EnterFlow
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPlayFlow? DeliverSuccessFlow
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

	public IPlayFlow? CompleteFlow
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static INpcUiInteractOnVillageInfr GetRootAsINpcUiInteractOnVillageInfr(ByteBuffer _bb)
	{
		return GetRootAsINpcUiInteractOnVillageInfr(_bb, default);
	}

	public static INpcUiInteractOnVillageInfr GetRootAsINpcUiInteractOnVillageInfr(ByteBuffer _bb, INpcUiInteractOnVillageInfr obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcUiInteractOnVillageInfr __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EnterMontage<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMontageAsset EnterMontageAsIMontageAsset()
	{
		return this.EnterMontage<IMontageAsset>().Value;
	}

	public IMontageRegistered EnterMontageAsIMontageRegistered()
	{
		return this.EnterMontage<IMontageRegistered>().Value;
	}

	public TTable? DeliverSuccessMontage<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMontageAsset DeliverSuccessMontageAsIMontageAsset()
	{
		return this.DeliverSuccessMontage<IMontageAsset>().Value;
	}

	public IMontageRegistered DeliverSuccessMontageAsIMontageRegistered()
	{
		return this.DeliverSuccessMontage<IMontageRegistered>().Value;
	}

	public TTable? CompleteMontage<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMontageAsset CompleteMontageAsIMontageAsset()
	{
		return this.CompleteMontage<IMontageAsset>().Value;
	}

	public IMontageRegistered CompleteMontageAsIMontageRegistered()
	{
		return this.CompleteMontage<IMontageRegistered>().Value;
	}
}

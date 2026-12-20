using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcPerformComponent : IFlatbufferObject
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

	public IBaseRoleNpcPerform? SpecialNpcPerformConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IBaseRoleNpcPerform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsStare
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public INpcHitShow? NpcHitShow
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(INpcHitShow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsShowStrike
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

	public INpcBumpShow? NpcBumpShow
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(INpcBumpShow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public INpcAwakeShow? ShowOnAwake
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(INpcAwakeShow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TNpcStandbyShowOption ShowOnStandbyType
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return TNpcStandbyShowOption.NONE;
			}
			return (TNpcStandbyShowOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public INpcPerformOnInteract? ShowOnInteract
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(INpcPerformOnInteract).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ConditionalShowOnInteractsLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TNpcUiInteractOption ShowOnUiInteractType
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return TNpcUiInteractOption.NONE;
			}
			return (TNpcUiInteractOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ShowOnRideInVehicleTypeLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ShowOnRideInVehicleLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public INpcPerformOnMonsterCloseby? NpcMonsterClosePerform
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return default(INpcPerformOnMonsterCloseby).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public INpcPerformState? NpcPerformState
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return default(INpcPerformState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public INpcDeathInteract? DeathInteract
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return default(INpcDeathInteract).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool FixedPosition
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string DefaultAbpState
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DefaultFaceExpressionId
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public INpcDefaultPerform? DefaultPerform
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return default(INpcDefaultPerform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int NpcSpecialMarksTypeLength
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int NpcSpecialMarksLength
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExtraMovementAbilitiesLength
	{
		get
		{
			int num = __p.__offset(52);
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
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static INpcPerformComponent GetRootAsINpcPerformComponent(ByteBuffer _bb)
	{
		return GetRootAsINpcPerformComponent(_bb, default);
	}

	public static INpcPerformComponent GetRootAsINpcPerformComponent(ByteBuffer _bb, INpcPerformComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcPerformComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ShowOnStandby<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public INpcStandbyShowFinitely ShowOnStandbyAsINpcStandbyShowFinitely()
	{
		return this.ShowOnStandby<INpcStandbyShowFinitely>().Value;
	}

	public INpcStandbyShowLooply ShowOnStandbyAsINpcStandbyShowLooply()
	{
		return this.ShowOnStandby<INpcStandbyShowLooply>().Value;
	}

	public INpcStandbySit ShowOnStandbyAsINpcStandbySit()
	{
		return this.ShowOnStandby<INpcStandbySit>().Value;
	}

	public IConditionalNpcPerformOnInteract? ConditionalShowOnInteracts(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionalNpcPerformOnInteract).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? ShowOnUiInteract<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public INpcUiInteractOnAntiqueShop ShowOnUiInteractAsINpcUiInteractOnAntiqueShop()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnAntiqueShop>().Value;
	}

	public INpcUiInteractOnChengXiaoShanShop ShowOnUiInteractAsINpcUiInteractOnChengXiaoShanShop()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnChengXiaoShanShop>().Value;
	}

	public INpcUiInteractOnDollGrabDelivery ShowOnUiInteractAsINpcUiInteractOnDollGrabDelivery()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnDollGrabDelivery>().Value;
	}

	public INpcUiInteractOnGramophone ShowOnUiInteractAsINpcUiInteractOnGramophone()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnGramophone>().Value;
	}

	public INpcUiInteractOnHandInItem ShowOnUiInteractAsINpcUiInteractOnHandInItem()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnHandInItem>().Value;
	}

	public INpcUiInteractOnShop ShowOnUiInteractAsINpcUiInteractOnShop()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnShop>().Value;
	}

	public INpcUiInteractOnShopNew ShowOnUiInteractAsINpcUiInteractOnShopNew()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnShopNew>().Value;
	}

	public INpcUiInteractOnSoundBox3 ShowOnUiInteractAsINpcUiInteractOnSoundBox3()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnSoundBox3>().Value;
	}

	public INpcUiInteractOnSoundBox35 ShowOnUiInteractAsINpcUiInteractOnSoundBox35()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnSoundBox35>().Value;
	}

	public INpcUiInteractOnSunSpirit ShowOnUiInteractAsINpcUiInteractOnSunSpirit()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnSunSpirit>().Value;
	}

	public INpcUiInteractOnVillageInfr ShowOnUiInteractAsINpcUiInteractOnVillageInfr()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnVillageInfr>().Value;
	}

	public TNpcRideInVehiclePerformType ShowOnRideInVehicleType(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return TNpcRideInVehiclePerformType.NONE;
		}
		return (TNpcRideInVehiclePerformType)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? ShowOnRideInVehicle<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TNpcSpecialMark NpcSpecialMarksType(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return TNpcSpecialMark.NONE;
		}
		return (TNpcSpecialMark)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? NpcSpecialMarks<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public EExtraMovementAbility ExtraMovementAbilities(int j)
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return EExtraMovementAbility.Diving;
		}
		return (EExtraMovementAbility)__p.bb.Get(__p.__vector(num) + j);
	}
}

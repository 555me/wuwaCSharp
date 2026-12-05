using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcUiInteractOnShopNew : IFlatbufferObject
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

	public TMontageConfig StandByMontageType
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

	public TMontageConfig ShopSuccessMontageType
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

	public IPlayFlow? ShopSuccessFlow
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

	public IPlayFlow? ShopFailedFlow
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

	public IPlayFlow? WorkingFlow
	{
		get
		{
			int num = __p.__offset(24);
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
			int num = __p.__offset(26);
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
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcUiInteractOnShopNew GetRootAsINpcUiInteractOnShopNew(ByteBuffer _bb)
	{
		return GetRootAsINpcUiInteractOnShopNew(_bb, default);
	}

	public static INpcUiInteractOnShopNew GetRootAsINpcUiInteractOnShopNew(ByteBuffer _bb, INpcUiInteractOnShopNew obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcUiInteractOnShopNew __assign(int _i, ByteBuffer _bb)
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

	public TTable? StandByMontage<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMontageAsset StandByMontageAsIMontageAsset()
	{
		return this.StandByMontage<IMontageAsset>().Value;
	}

	public IMontageRegistered StandByMontageAsIMontageRegistered()
	{
		return this.StandByMontage<IMontageRegistered>().Value;
	}

	public TTable? ShopSuccessMontage<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMontageAsset ShopSuccessMontageAsIMontageAsset()
	{
		return this.ShopSuccessMontage<IMontageAsset>().Value;
	}

	public IMontageRegistered ShopSuccessMontageAsIMontageRegistered()
	{
		return this.ShopSuccessMontage<IMontageRegistered>().Value;
	}

	public TTable? ExitMontage<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(28);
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

	public static Offset<INpcUiInteractOnShopNew> CreateINpcUiInteractOnShopNew(FlatBufferBuilder builder, ENpcUiInteractType Type = ENpcUiInteractType.HandInItem, TMontageConfig EnterMontage_type = TMontageConfig.NONE, int EnterMontageOffset = 0, TMontageConfig StandByMontage_type = TMontageConfig.NONE, int StandByMontageOffset = 0, TMontageConfig ShopSuccessMontage_type = TMontageConfig.NONE, int ShopSuccessMontageOffset = 0, Offset<IPlayFlow> EnterFlowOffset = default(Offset<IPlayFlow>), Offset<IPlayFlow> ShopSuccessFlowOffset = default(Offset<IPlayFlow>), Offset<IPlayFlow> ShopFailedFlowOffset = default(Offset<IPlayFlow>), Offset<IPlayFlow> WorkingFlowOffset = default(Offset<IPlayFlow>), TMontageConfig ExitMontage_type = TMontageConfig.NONE, int ExitMontageOffset = 0, Offset<IPlayFlow> ExitFlowOffset = default(Offset<IPlayFlow>))
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(14);
		AddExitFlow(builder, ExitFlowOffset);
		AddExitMontage(builder, ExitMontageOffset);
		AddWorkingFlow(builder, WorkingFlowOffset);
		AddShopFailedFlow(builder, ShopFailedFlowOffset);
		AddShopSuccessFlow(builder, ShopSuccessFlowOffset);
		AddEnterFlow(builder, EnterFlowOffset);
		AddShopSuccessMontage(builder, ShopSuccessMontageOffset);
		AddStandByMontage(builder, StandByMontageOffset);
		AddEnterMontage(builder, EnterMontageOffset);
		AddExitMontageType(builder, ExitMontage_type);
		AddShopSuccessMontageType(builder, ShopSuccessMontage_type);
		AddStandByMontageType(builder, StandByMontage_type);
		AddEnterMontageType(builder, EnterMontage_type);
		AddType(builder, Type);
		return EndINpcUiInteractOnShopNew(builder);
	}

	public static void StartINpcUiInteractOnShopNew(FlatBufferBuilder builder)
	{
		builder.StartTable(14);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcUiInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEnterMontageType(FlatBufferBuilder builder, TMontageConfig enterMontageType)
	{
		builder.AddByte(1, (byte)enterMontageType, (byte)0);
	}

	public static void AddEnterMontage(FlatBufferBuilder builder, int enterMontageOffset)
	{
		builder.AddOffset(2, enterMontageOffset, 0);
	}

	public static void AddStandByMontageType(FlatBufferBuilder builder, TMontageConfig standByMontageType)
	{
		builder.AddByte(3, (byte)standByMontageType, (byte)0);
	}

	public static void AddStandByMontage(FlatBufferBuilder builder, int standByMontageOffset)
	{
		builder.AddOffset(4, standByMontageOffset, 0);
	}

	public static void AddShopSuccessMontageType(FlatBufferBuilder builder, TMontageConfig shopSuccessMontageType)
	{
		builder.AddByte(5, (byte)shopSuccessMontageType, (byte)0);
	}

	public static void AddShopSuccessMontage(FlatBufferBuilder builder, int shopSuccessMontageOffset)
	{
		builder.AddOffset(6, shopSuccessMontageOffset, 0);
	}

	public static void AddEnterFlow(FlatBufferBuilder builder, Offset<IPlayFlow> enterFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, enterFlowOffset.Value, 0);
	}

	public static void AddShopSuccessFlow(FlatBufferBuilder builder, Offset<IPlayFlow> shopSuccessFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, shopSuccessFlowOffset.Value, 0);
	}

	public static void AddShopFailedFlow(FlatBufferBuilder builder, Offset<IPlayFlow> shopFailedFlowOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, shopFailedFlowOffset.Value, 0);
	}

	public static void AddWorkingFlow(FlatBufferBuilder builder, Offset<IPlayFlow> workingFlowOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, workingFlowOffset.Value, 0);
	}

	public static void AddExitMontageType(FlatBufferBuilder builder, TMontageConfig exitMontageType)
	{
		builder.AddByte(11, (byte)exitMontageType, (byte)0);
	}

	public static void AddExitMontage(FlatBufferBuilder builder, int exitMontageOffset)
	{
		builder.AddOffset(12, exitMontageOffset, 0);
	}

	public static void AddExitFlow(FlatBufferBuilder builder, Offset<IPlayFlow> exitFlowOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, exitFlowOffset.Value, 0);
	}

	public static Offset<INpcUiInteractOnShopNew> EndINpcUiInteractOnShopNew(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcUiInteractOnShopNew>(builder.EndTable());
	}

	public INpcUiInteractOnShopNewT UnPack()
	{
		INpcUiInteractOnShopNewT npcUiInteractOnShopNewT = new INpcUiInteractOnShopNewT();
		UnPackTo(npcUiInteractOnShopNewT);
		return npcUiInteractOnShopNewT;
	}

	public void UnPackTo(INpcUiInteractOnShopNewT _o)
	{
		_o.Type = Type;
		_o.EnterMontage = new TMontageConfigUnion();
		_o.EnterMontage.Type = EnterMontageType;
		switch (EnterMontageType)
		{
		case TMontageConfig.IMontageAsset:
			_o.EnterMontage.Value = (this.EnterMontage<IMontageAsset>().HasValue ? this.EnterMontage<IMontageAsset>().Value.UnPack() : null);
			break;
		case TMontageConfig.IMontageRegistered:
			_o.EnterMontage.Value = (this.EnterMontage<IMontageRegistered>().HasValue ? this.EnterMontage<IMontageRegistered>().Value.UnPack() : null);
			break;
		}
		_o.StandByMontage = new TMontageConfigUnion();
		_o.StandByMontage.Type = StandByMontageType;
		switch (StandByMontageType)
		{
		case TMontageConfig.IMontageAsset:
			_o.StandByMontage.Value = (this.StandByMontage<IMontageAsset>().HasValue ? this.StandByMontage<IMontageAsset>().Value.UnPack() : null);
			break;
		case TMontageConfig.IMontageRegistered:
			_o.StandByMontage.Value = (this.StandByMontage<IMontageRegistered>().HasValue ? this.StandByMontage<IMontageRegistered>().Value.UnPack() : null);
			break;
		}
		_o.ShopSuccessMontage = new TMontageConfigUnion();
		_o.ShopSuccessMontage.Type = ShopSuccessMontageType;
		switch (ShopSuccessMontageType)
		{
		case TMontageConfig.IMontageAsset:
			_o.ShopSuccessMontage.Value = (this.ShopSuccessMontage<IMontageAsset>().HasValue ? this.ShopSuccessMontage<IMontageAsset>().Value.UnPack() : null);
			break;
		case TMontageConfig.IMontageRegistered:
			_o.ShopSuccessMontage.Value = (this.ShopSuccessMontage<IMontageRegistered>().HasValue ? this.ShopSuccessMontage<IMontageRegistered>().Value.UnPack() : null);
			break;
		}
		_o.EnterFlow = (EnterFlow.HasValue ? EnterFlow.Value.UnPack() : null);
		_o.ShopSuccessFlow = (ShopSuccessFlow.HasValue ? ShopSuccessFlow.Value.UnPack() : null);
		_o.ShopFailedFlow = (ShopFailedFlow.HasValue ? ShopFailedFlow.Value.UnPack() : null);
		_o.WorkingFlow = (WorkingFlow.HasValue ? WorkingFlow.Value.UnPack() : null);
		_o.ExitMontage = new TMontageConfigUnion();
		_o.ExitMontage.Type = ExitMontageType;
		switch (ExitMontageType)
		{
		case TMontageConfig.IMontageAsset:
			_o.ExitMontage.Value = (this.ExitMontage<IMontageAsset>().HasValue ? this.ExitMontage<IMontageAsset>().Value.UnPack() : null);
			break;
		case TMontageConfig.IMontageRegistered:
			_o.ExitMontage.Value = (this.ExitMontage<IMontageRegistered>().HasValue ? this.ExitMontage<IMontageRegistered>().Value.UnPack() : null);
			break;
		}
		_o.ExitFlow = (ExitFlow.HasValue ? ExitFlow.Value.UnPack() : null);
	}

	public static Offset<INpcUiInteractOnShopNew> Pack(FlatBufferBuilder builder, INpcUiInteractOnShopNewT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TMontageConfig enterMontage_type = ((_o.EnterMontage != null) ? _o.EnterMontage.Type : TMontageConfig.NONE);
		int enterMontageOffset = ((_o.EnterMontage != null) ? TMontageConfigUnion.Pack(builder, _o.EnterMontage) : 0);
		TMontageConfig standByMontage_type = ((_o.StandByMontage != null) ? _o.StandByMontage.Type : TMontageConfig.NONE);
		int standByMontageOffset = ((_o.StandByMontage != null) ? TMontageConfigUnion.Pack(builder, _o.StandByMontage) : 0);
		TMontageConfig shopSuccessMontage_type = ((_o.ShopSuccessMontage != null) ? _o.ShopSuccessMontage.Type : TMontageConfig.NONE);
		int shopSuccessMontageOffset = ((_o.ShopSuccessMontage != null) ? TMontageConfigUnion.Pack(builder, _o.ShopSuccessMontage) : 0);
		Offset<IPlayFlow> enterFlowOffset = ((_o.EnterFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.EnterFlow));
		Offset<IPlayFlow> shopSuccessFlowOffset = ((_o.ShopSuccessFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.ShopSuccessFlow));
		Offset<IPlayFlow> shopFailedFlowOffset = ((_o.ShopFailedFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.ShopFailedFlow));
		Offset<IPlayFlow> workingFlowOffset = ((_o.WorkingFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.WorkingFlow));
		TMontageConfig exitMontage_type = ((_o.ExitMontage != null) ? _o.ExitMontage.Type : TMontageConfig.NONE);
		int exitMontageOffset = ((_o.ExitMontage != null) ? TMontageConfigUnion.Pack(builder, _o.ExitMontage) : 0);
		Offset<IPlayFlow> exitFlowOffset = ((_o.ExitFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.ExitFlow));
		return CreateINpcUiInteractOnShopNew(builder, _o.Type, enterMontage_type, enterMontageOffset, standByMontage_type, standByMontageOffset, shopSuccessMontage_type, shopSuccessMontageOffset, enterFlowOffset, shopSuccessFlowOffset, shopFailedFlowOffset, workingFlowOffset, exitMontage_type, exitMontageOffset, exitFlowOffset);
	}
}

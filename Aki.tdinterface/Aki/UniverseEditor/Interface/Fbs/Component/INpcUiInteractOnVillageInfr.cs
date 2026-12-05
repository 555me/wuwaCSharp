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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<INpcUiInteractOnVillageInfr> CreateINpcUiInteractOnVillageInfr(FlatBufferBuilder builder, ENpcUiInteractType Type = ENpcUiInteractType.HandInItem, TMontageConfig EnterMontage_type = TMontageConfig.NONE, int EnterMontageOffset = 0, TMontageConfig DeliverSuccessMontage_type = TMontageConfig.NONE, int DeliverSuccessMontageOffset = 0, TMontageConfig CompleteMontage_type = TMontageConfig.NONE, int CompleteMontageOffset = 0, Offset<IPlayFlow> EnterFlowOffset = default(Offset<IPlayFlow>), Offset<IPlayFlow> DeliverSuccessFlowOffset = default(Offset<IPlayFlow>), Offset<IPlayFlow> CompleteFlowOffset = default(Offset<IPlayFlow>))
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddCompleteFlow(builder, CompleteFlowOffset);
		AddDeliverSuccessFlow(builder, DeliverSuccessFlowOffset);
		AddEnterFlow(builder, EnterFlowOffset);
		AddCompleteMontage(builder, CompleteMontageOffset);
		AddDeliverSuccessMontage(builder, DeliverSuccessMontageOffset);
		AddEnterMontage(builder, EnterMontageOffset);
		AddCompleteMontageType(builder, CompleteMontage_type);
		AddDeliverSuccessMontageType(builder, DeliverSuccessMontage_type);
		AddEnterMontageType(builder, EnterMontage_type);
		AddType(builder, Type);
		return EndINpcUiInteractOnVillageInfr(builder);
	}

	public static void StartINpcUiInteractOnVillageInfr(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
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

	public static void AddDeliverSuccessMontageType(FlatBufferBuilder builder, TMontageConfig deliverSuccessMontageType)
	{
		builder.AddByte(3, (byte)deliverSuccessMontageType, (byte)0);
	}

	public static void AddDeliverSuccessMontage(FlatBufferBuilder builder, int deliverSuccessMontageOffset)
	{
		builder.AddOffset(4, deliverSuccessMontageOffset, 0);
	}

	public static void AddCompleteMontageType(FlatBufferBuilder builder, TMontageConfig completeMontageType)
	{
		builder.AddByte(5, (byte)completeMontageType, (byte)0);
	}

	public static void AddCompleteMontage(FlatBufferBuilder builder, int completeMontageOffset)
	{
		builder.AddOffset(6, completeMontageOffset, 0);
	}

	public static void AddEnterFlow(FlatBufferBuilder builder, Offset<IPlayFlow> enterFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, enterFlowOffset.Value, 0);
	}

	public static void AddDeliverSuccessFlow(FlatBufferBuilder builder, Offset<IPlayFlow> deliverSuccessFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, deliverSuccessFlowOffset.Value, 0);
	}

	public static void AddCompleteFlow(FlatBufferBuilder builder, Offset<IPlayFlow> completeFlowOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, completeFlowOffset.Value, 0);
	}

	public static Offset<INpcUiInteractOnVillageInfr> EndINpcUiInteractOnVillageInfr(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcUiInteractOnVillageInfr>(builder.EndTable());
	}

	public INpcUiInteractOnVillageInfrT UnPack()
	{
		INpcUiInteractOnVillageInfrT npcUiInteractOnVillageInfrT = new INpcUiInteractOnVillageInfrT();
		UnPackTo(npcUiInteractOnVillageInfrT);
		return npcUiInteractOnVillageInfrT;
	}

	public void UnPackTo(INpcUiInteractOnVillageInfrT _o)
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
		_o.DeliverSuccessMontage = new TMontageConfigUnion();
		_o.DeliverSuccessMontage.Type = DeliverSuccessMontageType;
		switch (DeliverSuccessMontageType)
		{
		case TMontageConfig.IMontageAsset:
			_o.DeliverSuccessMontage.Value = (this.DeliverSuccessMontage<IMontageAsset>().HasValue ? this.DeliverSuccessMontage<IMontageAsset>().Value.UnPack() : null);
			break;
		case TMontageConfig.IMontageRegistered:
			_o.DeliverSuccessMontage.Value = (this.DeliverSuccessMontage<IMontageRegistered>().HasValue ? this.DeliverSuccessMontage<IMontageRegistered>().Value.UnPack() : null);
			break;
		}
		_o.CompleteMontage = new TMontageConfigUnion();
		_o.CompleteMontage.Type = CompleteMontageType;
		switch (CompleteMontageType)
		{
		case TMontageConfig.IMontageAsset:
			_o.CompleteMontage.Value = (this.CompleteMontage<IMontageAsset>().HasValue ? this.CompleteMontage<IMontageAsset>().Value.UnPack() : null);
			break;
		case TMontageConfig.IMontageRegistered:
			_o.CompleteMontage.Value = (this.CompleteMontage<IMontageRegistered>().HasValue ? this.CompleteMontage<IMontageRegistered>().Value.UnPack() : null);
			break;
		}
		_o.EnterFlow = (EnterFlow.HasValue ? EnterFlow.Value.UnPack() : null);
		_o.DeliverSuccessFlow = (DeliverSuccessFlow.HasValue ? DeliverSuccessFlow.Value.UnPack() : null);
		_o.CompleteFlow = (CompleteFlow.HasValue ? CompleteFlow.Value.UnPack() : null);
	}

	public static Offset<INpcUiInteractOnVillageInfr> Pack(FlatBufferBuilder builder, INpcUiInteractOnVillageInfrT _o)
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
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TMontageConfig enterMontage_type = ((_o.EnterMontage != null) ? _o.EnterMontage.Type : TMontageConfig.NONE);
		int enterMontageOffset = ((_o.EnterMontage != null) ? TMontageConfigUnion.Pack(builder, _o.EnterMontage) : 0);
		TMontageConfig deliverSuccessMontage_type = ((_o.DeliverSuccessMontage != null) ? _o.DeliverSuccessMontage.Type : TMontageConfig.NONE);
		int deliverSuccessMontageOffset = ((_o.DeliverSuccessMontage != null) ? TMontageConfigUnion.Pack(builder, _o.DeliverSuccessMontage) : 0);
		TMontageConfig completeMontage_type = ((_o.CompleteMontage != null) ? _o.CompleteMontage.Type : TMontageConfig.NONE);
		int completeMontageOffset = ((_o.CompleteMontage != null) ? TMontageConfigUnion.Pack(builder, _o.CompleteMontage) : 0);
		Offset<IPlayFlow> enterFlowOffset = ((_o.EnterFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.EnterFlow));
		Offset<IPlayFlow> deliverSuccessFlowOffset = ((_o.DeliverSuccessFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.DeliverSuccessFlow));
		Offset<IPlayFlow> completeFlowOffset = ((_o.CompleteFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.CompleteFlow));
		return CreateINpcUiInteractOnVillageInfr(builder, _o.Type, enterMontage_type, enterMontageOffset, deliverSuccessMontage_type, deliverSuccessMontageOffset, completeMontage_type, completeMontageOffset, enterFlowOffset, deliverSuccessFlowOffset, completeFlowOffset);
	}
}

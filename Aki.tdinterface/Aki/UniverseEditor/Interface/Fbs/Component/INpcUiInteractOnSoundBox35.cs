using System;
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public Span<byte> GetEnterMontageBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEnterMontageArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetStandByMontageBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetStandByMontageArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetShopSuccessMontageBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetShopSuccessMontageArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetUpgradeSequenceBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetUpgradeSequenceArray()
	{
		return __p.__vector_as_array<byte>(18);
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

	public static Offset<INpcUiInteractOnSoundBox35> CreateINpcUiInteractOnSoundBox35(FlatBufferBuilder builder, ENpcUiInteractType Type = ENpcUiInteractType.HandInItem, StringOffset EnterMontageOffset = default(StringOffset), StringOffset StandByMontageOffset = default(StringOffset), StringOffset ShopSuccessMontageOffset = default(StringOffset), Offset<IPlayFlow> EnterFlowOffset = default(Offset<IPlayFlow>), Offset<IPlayFlow> ShopSuccessFlowOffset = default(Offset<IPlayFlow>), Offset<IPlayFlow> ShopFailedFlowOffset = default(Offset<IPlayFlow>), StringOffset UpgradeSequenceOffset = default(StringOffset), Offset<IPlayFlow> UpgradeFlowOffset = default(Offset<IPlayFlow>), TMontageConfig ExitMontage_type = TMontageConfig.NONE, int ExitMontageOffset = 0, Offset<IPlayFlow> ExitFlowOffset = default(Offset<IPlayFlow>))
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(12);
		AddExitFlow(builder, ExitFlowOffset);
		AddExitMontage(builder, ExitMontageOffset);
		AddUpgradeFlow(builder, UpgradeFlowOffset);
		AddUpgradeSequence(builder, UpgradeSequenceOffset);
		AddShopFailedFlow(builder, ShopFailedFlowOffset);
		AddShopSuccessFlow(builder, ShopSuccessFlowOffset);
		AddEnterFlow(builder, EnterFlowOffset);
		AddShopSuccessMontage(builder, ShopSuccessMontageOffset);
		AddStandByMontage(builder, StandByMontageOffset);
		AddEnterMontage(builder, EnterMontageOffset);
		AddExitMontageType(builder, ExitMontage_type);
		AddType(builder, Type);
		return EndINpcUiInteractOnSoundBox35(builder);
	}

	public static void StartINpcUiInteractOnSoundBox35(FlatBufferBuilder builder)
	{
		builder.StartTable(12);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcUiInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEnterMontage(FlatBufferBuilder builder, StringOffset enterMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, enterMontageOffset.Value, 0);
	}

	public static void AddStandByMontage(FlatBufferBuilder builder, StringOffset standByMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, standByMontageOffset.Value, 0);
	}

	public static void AddShopSuccessMontage(FlatBufferBuilder builder, StringOffset shopSuccessMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, shopSuccessMontageOffset.Value, 0);
	}

	public static void AddEnterFlow(FlatBufferBuilder builder, Offset<IPlayFlow> enterFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, enterFlowOffset.Value, 0);
	}

	public static void AddShopSuccessFlow(FlatBufferBuilder builder, Offset<IPlayFlow> shopSuccessFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, shopSuccessFlowOffset.Value, 0);
	}

	public static void AddShopFailedFlow(FlatBufferBuilder builder, Offset<IPlayFlow> shopFailedFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, shopFailedFlowOffset.Value, 0);
	}

	public static void AddUpgradeSequence(FlatBufferBuilder builder, StringOffset upgradeSequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, upgradeSequenceOffset.Value, 0);
	}

	public static void AddUpgradeFlow(FlatBufferBuilder builder, Offset<IPlayFlow> upgradeFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, upgradeFlowOffset.Value, 0);
	}

	public static void AddExitMontageType(FlatBufferBuilder builder, TMontageConfig exitMontageType)
	{
		builder.AddByte(9, (byte)exitMontageType, (byte)0);
	}

	public static void AddExitMontage(FlatBufferBuilder builder, int exitMontageOffset)
	{
		builder.AddOffset(10, exitMontageOffset, 0);
	}

	public static void AddExitFlow(FlatBufferBuilder builder, Offset<IPlayFlow> exitFlowOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, exitFlowOffset.Value, 0);
	}

	public static Offset<INpcUiInteractOnSoundBox35> EndINpcUiInteractOnSoundBox35(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcUiInteractOnSoundBox35>(builder.EndTable());
	}

	public INpcUiInteractOnSoundBox35T UnPack()
	{
		INpcUiInteractOnSoundBox35T npcUiInteractOnSoundBox35T = new INpcUiInteractOnSoundBox35T();
		UnPackTo(npcUiInteractOnSoundBox35T);
		return npcUiInteractOnSoundBox35T;
	}

	public void UnPackTo(INpcUiInteractOnSoundBox35T _o)
	{
		_o.Type = Type;
		_o.EnterMontage = EnterMontage;
		_o.StandByMontage = StandByMontage;
		_o.ShopSuccessMontage = ShopSuccessMontage;
		_o.EnterFlow = (EnterFlow.HasValue ? EnterFlow.Value.UnPack() : null);
		_o.ShopSuccessFlow = (ShopSuccessFlow.HasValue ? ShopSuccessFlow.Value.UnPack() : null);
		_o.ShopFailedFlow = (ShopFailedFlow.HasValue ? ShopFailedFlow.Value.UnPack() : null);
		_o.UpgradeSequence = UpgradeSequence;
		_o.UpgradeFlow = (UpgradeFlow.HasValue ? UpgradeFlow.Value.UnPack() : null);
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

	public static Offset<INpcUiInteractOnSoundBox35> Pack(FlatBufferBuilder builder, INpcUiInteractOnSoundBox35T _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset enterMontageOffset = ((_o.EnterMontage == null) ? default(StringOffset) : builder.CreateString(_o.EnterMontage));
		StringOffset standByMontageOffset = ((_o.StandByMontage == null) ? default(StringOffset) : builder.CreateString(_o.StandByMontage));
		StringOffset shopSuccessMontageOffset = ((_o.ShopSuccessMontage == null) ? default(StringOffset) : builder.CreateString(_o.ShopSuccessMontage));
		Offset<IPlayFlow> enterFlowOffset = ((_o.EnterFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.EnterFlow));
		Offset<IPlayFlow> shopSuccessFlowOffset = ((_o.ShopSuccessFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.ShopSuccessFlow));
		Offset<IPlayFlow> shopFailedFlowOffset = ((_o.ShopFailedFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.ShopFailedFlow));
		StringOffset upgradeSequenceOffset = ((_o.UpgradeSequence == null) ? default(StringOffset) : builder.CreateString(_o.UpgradeSequence));
		Offset<IPlayFlow> upgradeFlowOffset = ((_o.UpgradeFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.UpgradeFlow));
		TMontageConfig exitMontage_type = ((_o.ExitMontage != null) ? _o.ExitMontage.Type : TMontageConfig.NONE);
		int exitMontageOffset = ((_o.ExitMontage != null) ? TMontageConfigUnion.Pack(builder, _o.ExitMontage) : 0);
		Offset<IPlayFlow> exitFlowOffset = ((_o.ExitFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.ExitFlow));
		return CreateINpcUiInteractOnSoundBox35(builder, _o.Type, enterMontageOffset, standByMontageOffset, shopSuccessMontageOffset, enterFlowOffset, shopSuccessFlowOffset, shopFailedFlowOffset, upgradeSequenceOffset, upgradeFlowOffset, exitMontage_type, exitMontageOffset, exitFlowOffset);
	}
}

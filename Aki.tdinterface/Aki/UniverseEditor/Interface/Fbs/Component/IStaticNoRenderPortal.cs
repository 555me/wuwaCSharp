using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStaticNoRenderPortal : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENoRenderPortalType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENoRenderPortalType.Static;
			}
			return (ENoRenderPortalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPortalModel PortalModel
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPortalModel.A;
			}
			return (EPortalModel)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LinkPortalEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ICubeMapBinding? CubeMapBinding
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ICubeMapBinding).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITeleportSceneEffect? TeleportSceneEffect
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ITeleportSceneEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TTeleportTransitionOption TeleportLoadingEffectType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return TTeleportTransitionOption.NONE;
			}
			return (TTeleportTransitionOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? TeleportToSelfPos
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IGravityFlipTeleportConfig? GravityConfig
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IGravityFlipTeleportConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool NoBlindSpot
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ETeleportActionType ActionAfterTeleport
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return ETeleportActionType.Dodge;
			}
			return (ETeleportActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int NpcMonsterEntityIdsLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IAfterTeleportConfig? AfterTeleportConfig
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return default(IAfterTeleportConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int TeleportStreamRadius
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStaticNoRenderPortal GetRootAsIStaticNoRenderPortal(ByteBuffer _bb)
	{
		return GetRootAsIStaticNoRenderPortal(_bb, default);
	}

	public static IStaticNoRenderPortal GetRootAsIStaticNoRenderPortal(ByteBuffer _bb, IStaticNoRenderPortal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStaticNoRenderPortal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TeleportLoadingEffect<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITeleportTransitionInDigitalScreen TeleportLoadingEffectAsITeleportTransitionInDigitalScreen()
	{
		return this.TeleportLoadingEffect<ITeleportTransitionInDigitalScreen>().Value;
	}

	public ITeleportTransitionInSeamlessType TeleportLoadingEffectAsITeleportTransitionInSeamlessType()
	{
		return this.TeleportLoadingEffect<ITeleportTransitionInSeamlessType>().Value;
	}

	public ITeleportTransitionWithCenterText TeleportLoadingEffectAsITeleportTransitionWithCenterText()
	{
		return this.TeleportLoadingEffect<ITeleportTransitionWithCenterText>().Value;
	}

	public ITeleportTransitionWithCharacterDisplay TeleportLoadingEffectAsITeleportTransitionWithCharacterDisplay()
	{
		return this.TeleportLoadingEffect<ITeleportTransitionWithCharacterDisplay>().Value;
	}

	public ITeleportTransitionWithCustomLoading TeleportLoadingEffectAsITeleportTransitionWithCustomLoading()
	{
		return this.TeleportLoadingEffect<ITeleportTransitionWithCustomLoading>().Value;
	}

	public ITeleportTransitionWithCustomScreen TeleportLoadingEffectAsITeleportTransitionWithCustomScreen()
	{
		return this.TeleportLoadingEffect<ITeleportTransitionWithCustomScreen>().Value;
	}

	public ITeleportTransitionWithEffect TeleportLoadingEffectAsITeleportTransitionWithEffect()
	{
		return this.TeleportLoadingEffect<ITeleportTransitionWithEffect>().Value;
	}

	public ITeleportTransitionWithFadeInScreen TeleportLoadingEffectAsITeleportTransitionWithFadeInScreen()
	{
		return this.TeleportLoadingEffect<ITeleportTransitionWithFadeInScreen>().Value;
	}

	public ITeleportTransitionWithMp4 TeleportLoadingEffectAsITeleportTransitionWithMp4()
	{
		return this.TeleportLoadingEffect<ITeleportTransitionWithMp4>().Value;
	}

	public ITeleportTransitionWithPlayFlow TeleportLoadingEffectAsITeleportTransitionWithPlayFlow()
	{
		return this.TeleportLoadingEffect<ITeleportTransitionWithPlayFlow>().Value;
	}

	public ITeleportTransitionWithSpecialCustomLoading TeleportLoadingEffectAsITeleportTransitionWithSpecialCustomLoading()
	{
		return this.TeleportLoadingEffect<ITeleportTransitionWithSpecialCustomLoading>().Value;
	}

	public int NpcMonsterEntityIds(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetNpcMonsterEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetNpcMonsterEntityIdsArray()
	{
		return __p.__vector_as_array<int>(28);
	}

	public static Offset<IStaticNoRenderPortal> CreateIStaticNoRenderPortal(FlatBufferBuilder builder, ENoRenderPortalType Type = ENoRenderPortalType.Static, EPortalModel PortalModel = EPortalModel.A, int LinkPortalEntityId = 0, Offset<ICubeMapBinding> CubeMapBindingOffset = default(Offset<ICubeMapBinding>), Offset<ITeleportSceneEffect> TeleportSceneEffectOffset = default(Offset<ITeleportSceneEffect>), TTeleportTransitionOption TeleportLoadingEffect_type = TTeleportTransitionOption.NONE, int TeleportLoadingEffectOffset = 0, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), Offset<IVectorInfo> TeleportToSelfPosOffset = default(Offset<IVectorInfo>), Offset<IGravityFlipTeleportConfig> GravityConfigOffset = default(Offset<IGravityFlipTeleportConfig>), bool NoBlindSpot = false, ETeleportActionType ActionAfterTeleport = ETeleportActionType.Dodge, VectorOffset NpcMonsterEntityIdsOffset = default(VectorOffset), Offset<IAfterTeleportConfig> AfterTeleportConfigOffset = default(Offset<IAfterTeleportConfig>), int TeleportStreamRadius = 0, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(16);
		AddTeleportStreamRadius(builder, TeleportStreamRadius);
		AddAfterTeleportConfig(builder, AfterTeleportConfigOffset);
		AddNpcMonsterEntityIds(builder, NpcMonsterEntityIdsOffset);
		AddGravityConfig(builder, GravityConfigOffset);
		AddTeleportToSelfPos(builder, TeleportToSelfPosOffset);
		AddCondition(builder, ConditionOffset);
		AddTeleportLoadingEffect(builder, TeleportLoadingEffectOffset);
		AddTeleportSceneEffect(builder, TeleportSceneEffectOffset);
		AddCubeMapBinding(builder, CubeMapBindingOffset);
		AddLinkPortalEntityId(builder, LinkPortalEntityId);
		AddNullMask(builder, NullMask);
		AddActionAfterTeleport(builder, ActionAfterTeleport);
		AddNoBlindSpot(builder, NoBlindSpot);
		AddTeleportLoadingEffectType(builder, TeleportLoadingEffect_type);
		AddPortalModel(builder, PortalModel);
		AddType(builder, Type);
		return EndIStaticNoRenderPortal(builder);
	}

	public static void StartIStaticNoRenderPortal(FlatBufferBuilder builder)
	{
		builder.StartTable(16);
	}

	public static void AddType(FlatBufferBuilder builder, ENoRenderPortalType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPortalModel(FlatBufferBuilder builder, EPortalModel portalModel)
	{
		builder.AddByte(1, (byte)portalModel, (byte)0);
	}

	public static void AddLinkPortalEntityId(FlatBufferBuilder builder, int linkPortalEntityId)
	{
		builder.AddInt(2, linkPortalEntityId, 0);
	}

	public static void AddCubeMapBinding(FlatBufferBuilder builder, Offset<ICubeMapBinding> cubeMapBindingOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, cubeMapBindingOffset.Value, 0);
	}

	public static void AddTeleportSceneEffect(FlatBufferBuilder builder, Offset<ITeleportSceneEffect> teleportSceneEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, teleportSceneEffectOffset.Value, 0);
	}

	public static void AddTeleportLoadingEffectType(FlatBufferBuilder builder, TTeleportTransitionOption teleportLoadingEffectType)
	{
		builder.AddByte(5, (byte)teleportLoadingEffectType, (byte)0);
	}

	public static void AddTeleportLoadingEffect(FlatBufferBuilder builder, int teleportLoadingEffectOffset)
	{
		builder.AddOffset(6, teleportLoadingEffectOffset, 0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, conditionOffset.Value, 0);
	}

	public static void AddTeleportToSelfPos(FlatBufferBuilder builder, Offset<IVectorInfo> teleportToSelfPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, teleportToSelfPosOffset.Value, 0);
	}

	public static void AddGravityConfig(FlatBufferBuilder builder, Offset<IGravityFlipTeleportConfig> gravityConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, gravityConfigOffset.Value, 0);
	}

	public static void AddNoBlindSpot(FlatBufferBuilder builder, bool noBlindSpot)
	{
		builder.AddBool(10, noBlindSpot, false);
	}

	public static void AddActionAfterTeleport(FlatBufferBuilder builder, ETeleportActionType actionAfterTeleport)
	{
		builder.AddByte(11, (byte)actionAfterTeleport, (byte)0);
	}

	public static void AddNpcMonsterEntityIds(FlatBufferBuilder builder, VectorOffset npcMonsterEntityIdsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, npcMonsterEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateNpcMonsterEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcMonsterEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcMonsterEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcMonsterEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNpcMonsterEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAfterTeleportConfig(FlatBufferBuilder builder, Offset<IAfterTeleportConfig> afterTeleportConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, afterTeleportConfigOffset.Value, 0);
	}

	public static void AddTeleportStreamRadius(FlatBufferBuilder builder, int teleportStreamRadius)
	{
		builder.AddInt(14, teleportStreamRadius, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(15, nullMask, (byte)0);
	}

	public static Offset<IStaticNoRenderPortal> EndIStaticNoRenderPortal(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStaticNoRenderPortal>(builder.EndTable());
	}

	public IStaticNoRenderPortalT UnPack()
	{
		IStaticNoRenderPortalT staticNoRenderPortalT = new IStaticNoRenderPortalT();
		UnPackTo(staticNoRenderPortalT);
		return staticNoRenderPortalT;
	}

	public void UnPackTo(IStaticNoRenderPortalT _o)
	{
		_o.Type = Type;
		_o.PortalModel = PortalModel;
		_o.LinkPortalEntityId = LinkPortalEntityId;
		_o.CubeMapBinding = (CubeMapBinding.HasValue ? CubeMapBinding.Value.UnPack() : null);
		_o.TeleportSceneEffect = (TeleportSceneEffect.HasValue ? TeleportSceneEffect.Value.UnPack() : null);
		_o.TeleportLoadingEffect = new TTeleportTransitionOptionUnion();
		_o.TeleportLoadingEffect.Type = TeleportLoadingEffectType;
		switch (TeleportLoadingEffectType)
		{
		case TTeleportTransitionOption.ITeleportTransitionInDigitalScreen:
			_o.TeleportLoadingEffect.Value = (this.TeleportLoadingEffect<ITeleportTransitionInDigitalScreen>().HasValue ? this.TeleportLoadingEffect<ITeleportTransitionInDigitalScreen>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionInSeamlessType:
			_o.TeleportLoadingEffect.Value = (this.TeleportLoadingEffect<ITeleportTransitionInSeamlessType>().HasValue ? this.TeleportLoadingEffect<ITeleportTransitionInSeamlessType>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCenterText:
			_o.TeleportLoadingEffect.Value = (this.TeleportLoadingEffect<ITeleportTransitionWithCenterText>().HasValue ? this.TeleportLoadingEffect<ITeleportTransitionWithCenterText>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCharacterDisplay:
			_o.TeleportLoadingEffect.Value = (this.TeleportLoadingEffect<ITeleportTransitionWithCharacterDisplay>().HasValue ? this.TeleportLoadingEffect<ITeleportTransitionWithCharacterDisplay>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCustomLoading:
			_o.TeleportLoadingEffect.Value = (this.TeleportLoadingEffect<ITeleportTransitionWithCustomLoading>().HasValue ? this.TeleportLoadingEffect<ITeleportTransitionWithCustomLoading>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCustomScreen:
			_o.TeleportLoadingEffect.Value = (this.TeleportLoadingEffect<ITeleportTransitionWithCustomScreen>().HasValue ? this.TeleportLoadingEffect<ITeleportTransitionWithCustomScreen>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithEffect:
			_o.TeleportLoadingEffect.Value = (this.TeleportLoadingEffect<ITeleportTransitionWithEffect>().HasValue ? this.TeleportLoadingEffect<ITeleportTransitionWithEffect>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithFadeInScreen:
			_o.TeleportLoadingEffect.Value = (this.TeleportLoadingEffect<ITeleportTransitionWithFadeInScreen>().HasValue ? this.TeleportLoadingEffect<ITeleportTransitionWithFadeInScreen>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithMp4:
			_o.TeleportLoadingEffect.Value = (this.TeleportLoadingEffect<ITeleportTransitionWithMp4>().HasValue ? this.TeleportLoadingEffect<ITeleportTransitionWithMp4>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithPlayFlow:
			_o.TeleportLoadingEffect.Value = (this.TeleportLoadingEffect<ITeleportTransitionWithPlayFlow>().HasValue ? this.TeleportLoadingEffect<ITeleportTransitionWithPlayFlow>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithSpecialCustomLoading:
			_o.TeleportLoadingEffect.Value = (this.TeleportLoadingEffect<ITeleportTransitionWithSpecialCustomLoading>().HasValue ? this.TeleportLoadingEffect<ITeleportTransitionWithSpecialCustomLoading>().Value.UnPack() : null);
			break;
		}
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.TeleportToSelfPos = (TeleportToSelfPos.HasValue ? TeleportToSelfPos.Value.UnPack() : null);
		_o.GravityConfig = (GravityConfig.HasValue ? GravityConfig.Value.UnPack() : null);
		_o.NoBlindSpot = NoBlindSpot;
		_o.ActionAfterTeleport = ActionAfterTeleport;
		_o.NpcMonsterEntityIds = new List<int>();
		for (int i = 0; i < NpcMonsterEntityIdsLength; i++)
		{
			_o.NpcMonsterEntityIds.Add(NpcMonsterEntityIds(i));
		}
		_o.AfterTeleportConfig = (AfterTeleportConfig.HasValue ? AfterTeleportConfig.Value.UnPack() : null);
		_o.TeleportStreamRadius = TeleportStreamRadius;
		_o.NullMask = NullMask;
	}

	public static Offset<IStaticNoRenderPortal> Pack(FlatBufferBuilder builder, IStaticNoRenderPortalT _o)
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
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICubeMapBinding> cubeMapBindingOffset = ((_o.CubeMapBinding == null) ? default(Offset<ICubeMapBinding>) : ICubeMapBinding.Pack(builder, _o.CubeMapBinding));
		Offset<ITeleportSceneEffect> teleportSceneEffectOffset = ((_o.TeleportSceneEffect == null) ? default(Offset<ITeleportSceneEffect>) : ITeleportSceneEffect.Pack(builder, _o.TeleportSceneEffect));
		TTeleportTransitionOption teleportLoadingEffect_type = ((_o.TeleportLoadingEffect != null) ? _o.TeleportLoadingEffect.Type : TTeleportTransitionOption.NONE);
		int teleportLoadingEffectOffset = ((_o.TeleportLoadingEffect != null) ? TTeleportTransitionOptionUnion.Pack(builder, _o.TeleportLoadingEffect) : 0);
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		Offset<IVectorInfo> teleportToSelfPosOffset = ((_o.TeleportToSelfPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.TeleportToSelfPos));
		Offset<IGravityFlipTeleportConfig> gravityConfigOffset = ((_o.GravityConfig == null) ? default(Offset<IGravityFlipTeleportConfig>) : IGravityFlipTeleportConfig.Pack(builder, _o.GravityConfig));
		VectorOffset npcMonsterEntityIdsOffset = default;
		if (_o.NpcMonsterEntityIds != null)
		{
			int[] data = _o.NpcMonsterEntityIds.ToArray();
			npcMonsterEntityIdsOffset = CreateNpcMonsterEntityIdsVector(builder, data);
		}
		Offset<IAfterTeleportConfig> afterTeleportConfigOffset = ((_o.AfterTeleportConfig == null) ? default(Offset<IAfterTeleportConfig>) : IAfterTeleportConfig.Pack(builder, _o.AfterTeleportConfig));
		return CreateIStaticNoRenderPortal(builder, _o.Type, _o.PortalModel, _o.LinkPortalEntityId, cubeMapBindingOffset, teleportSceneEffectOffset, teleportLoadingEffect_type, teleportLoadingEffectOffset, conditionOffset, teleportToSelfPosOffset, gravityConfigOffset, _o.NoBlindSpot, _o.ActionAfterTeleport, npcMonsterEntityIdsOffset, afterTeleportConfigOffset, _o.TeleportStreamRadius, _o.NullMask);
	}
}

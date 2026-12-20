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
}

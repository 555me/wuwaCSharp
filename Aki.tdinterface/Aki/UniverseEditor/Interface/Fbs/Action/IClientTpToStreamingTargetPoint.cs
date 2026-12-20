using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientTpToStreamingTargetPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientTeleportType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientTeleportType.RelativeEntityPos;
			}
			return (EClientTeleportType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IClientTpToStreamingTargetSuccessEffect? StreamingSuccessEffect
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IClientTpToStreamingTargetSuccessEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TTeleportTransitionOption StreamingTimeoutEffectType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TTeleportTransitionOption.NONE;
			}
			return (TTeleportTransitionOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? LocationOffset
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? RotationOffset
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IClientTpToStreamingTargetPoint GetRootAsIClientTpToStreamingTargetPoint(ByteBuffer _bb)
	{
		return GetRootAsIClientTpToStreamingTargetPoint(_bb, default);
	}

	public static IClientTpToStreamingTargetPoint GetRootAsIClientTpToStreamingTargetPoint(ByteBuffer _bb, IClientTpToStreamingTargetPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientTpToStreamingTargetPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? StreamingTimeoutEffect<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITeleportTransitionInDigitalScreen StreamingTimeoutEffectAsITeleportTransitionInDigitalScreen()
	{
		return this.StreamingTimeoutEffect<ITeleportTransitionInDigitalScreen>().Value;
	}

	public ITeleportTransitionInSeamlessType StreamingTimeoutEffectAsITeleportTransitionInSeamlessType()
	{
		return this.StreamingTimeoutEffect<ITeleportTransitionInSeamlessType>().Value;
	}

	public ITeleportTransitionWithCenterText StreamingTimeoutEffectAsITeleportTransitionWithCenterText()
	{
		return this.StreamingTimeoutEffect<ITeleportTransitionWithCenterText>().Value;
	}

	public ITeleportTransitionWithCharacterDisplay StreamingTimeoutEffectAsITeleportTransitionWithCharacterDisplay()
	{
		return this.StreamingTimeoutEffect<ITeleportTransitionWithCharacterDisplay>().Value;
	}

	public ITeleportTransitionWithCustomLoading StreamingTimeoutEffectAsITeleportTransitionWithCustomLoading()
	{
		return this.StreamingTimeoutEffect<ITeleportTransitionWithCustomLoading>().Value;
	}

	public ITeleportTransitionWithCustomScreen StreamingTimeoutEffectAsITeleportTransitionWithCustomScreen()
	{
		return this.StreamingTimeoutEffect<ITeleportTransitionWithCustomScreen>().Value;
	}

	public ITeleportTransitionWithEffect StreamingTimeoutEffectAsITeleportTransitionWithEffect()
	{
		return this.StreamingTimeoutEffect<ITeleportTransitionWithEffect>().Value;
	}

	public ITeleportTransitionWithFadeInScreen StreamingTimeoutEffectAsITeleportTransitionWithFadeInScreen()
	{
		return this.StreamingTimeoutEffect<ITeleportTransitionWithFadeInScreen>().Value;
	}

	public ITeleportTransitionWithMp4 StreamingTimeoutEffectAsITeleportTransitionWithMp4()
	{
		return this.StreamingTimeoutEffect<ITeleportTransitionWithMp4>().Value;
	}

	public ITeleportTransitionWithPlayFlow StreamingTimeoutEffectAsITeleportTransitionWithPlayFlow()
	{
		return this.StreamingTimeoutEffect<ITeleportTransitionWithPlayFlow>().Value;
	}

	public ITeleportTransitionWithSpecialCustomLoading StreamingTimeoutEffectAsITeleportTransitionWithSpecialCustomLoading()
	{
		return this.StreamingTimeoutEffect<ITeleportTransitionWithSpecialCustomLoading>().Value;
	}
}

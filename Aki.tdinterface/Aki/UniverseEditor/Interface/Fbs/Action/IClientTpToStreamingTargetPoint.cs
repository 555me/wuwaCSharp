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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IClientTpToStreamingTargetPoint> CreateIClientTpToStreamingTargetPoint(FlatBufferBuilder builder, EClientTeleportType Type = EClientTeleportType.RelativeEntityPos, Offset<IClientTpToStreamingTargetSuccessEffect> StreamingSuccessEffectOffset = default(Offset<IClientTpToStreamingTargetSuccessEffect>), TTeleportTransitionOption StreamingTimeoutEffect_type = TTeleportTransitionOption.NONE, int StreamingTimeoutEffectOffset = 0, Offset<IVectorInfo> LocationOffsetOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RotationOffsetOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddRotationOffset(builder, RotationOffsetOffset);
		AddLocationOffset(builder, LocationOffsetOffset);
		AddStreamingTimeoutEffect(builder, StreamingTimeoutEffectOffset);
		AddStreamingSuccessEffect(builder, StreamingSuccessEffectOffset);
		AddStreamingTimeoutEffectType(builder, StreamingTimeoutEffect_type);
		AddType(builder, Type);
		return EndIClientTpToStreamingTargetPoint(builder);
	}

	public static void StartIClientTpToStreamingTargetPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EClientTeleportType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStreamingSuccessEffect(FlatBufferBuilder builder, Offset<IClientTpToStreamingTargetSuccessEffect> streamingSuccessEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, streamingSuccessEffectOffset.Value, 0);
	}

	public static void AddStreamingTimeoutEffectType(FlatBufferBuilder builder, TTeleportTransitionOption streamingTimeoutEffectType)
	{
		builder.AddByte(2, (byte)streamingTimeoutEffectType, (byte)0);
	}

	public static void AddStreamingTimeoutEffect(FlatBufferBuilder builder, int streamingTimeoutEffectOffset)
	{
		builder.AddOffset(3, streamingTimeoutEffectOffset, 0);
	}

	public static void AddLocationOffset(FlatBufferBuilder builder, Offset<IVectorInfo> locationOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, locationOffsetOffset.Value, 0);
	}

	public static void AddRotationOffset(FlatBufferBuilder builder, Offset<IVectorInfo> rotationOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, rotationOffsetOffset.Value, 0);
	}

	public static Offset<IClientTpToStreamingTargetPoint> EndIClientTpToStreamingTargetPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientTpToStreamingTargetPoint>(builder.EndTable());
	}

	public IClientTpToStreamingTargetPointT UnPack()
	{
		IClientTpToStreamingTargetPointT clientTpToStreamingTargetPointT = new IClientTpToStreamingTargetPointT();
		UnPackTo(clientTpToStreamingTargetPointT);
		return clientTpToStreamingTargetPointT;
	}

	public void UnPackTo(IClientTpToStreamingTargetPointT _o)
	{
		_o.Type = Type;
		_o.StreamingSuccessEffect = (StreamingSuccessEffect.HasValue ? StreamingSuccessEffect.Value.UnPack() : null);
		_o.StreamingTimeoutEffect = new TTeleportTransitionOptionUnion();
		_o.StreamingTimeoutEffect.Type = StreamingTimeoutEffectType;
		switch (StreamingTimeoutEffectType)
		{
		case TTeleportTransitionOption.ITeleportTransitionInDigitalScreen:
			_o.StreamingTimeoutEffect.Value = (this.StreamingTimeoutEffect<ITeleportTransitionInDigitalScreen>().HasValue ? this.StreamingTimeoutEffect<ITeleportTransitionInDigitalScreen>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionInSeamlessType:
			_o.StreamingTimeoutEffect.Value = (this.StreamingTimeoutEffect<ITeleportTransitionInSeamlessType>().HasValue ? this.StreamingTimeoutEffect<ITeleportTransitionInSeamlessType>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCenterText:
			_o.StreamingTimeoutEffect.Value = (this.StreamingTimeoutEffect<ITeleportTransitionWithCenterText>().HasValue ? this.StreamingTimeoutEffect<ITeleportTransitionWithCenterText>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCharacterDisplay:
			_o.StreamingTimeoutEffect.Value = (this.StreamingTimeoutEffect<ITeleportTransitionWithCharacterDisplay>().HasValue ? this.StreamingTimeoutEffect<ITeleportTransitionWithCharacterDisplay>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCustomLoading:
			_o.StreamingTimeoutEffect.Value = (this.StreamingTimeoutEffect<ITeleportTransitionWithCustomLoading>().HasValue ? this.StreamingTimeoutEffect<ITeleportTransitionWithCustomLoading>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCustomScreen:
			_o.StreamingTimeoutEffect.Value = (this.StreamingTimeoutEffect<ITeleportTransitionWithCustomScreen>().HasValue ? this.StreamingTimeoutEffect<ITeleportTransitionWithCustomScreen>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithEffect:
			_o.StreamingTimeoutEffect.Value = (this.StreamingTimeoutEffect<ITeleportTransitionWithEffect>().HasValue ? this.StreamingTimeoutEffect<ITeleportTransitionWithEffect>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithFadeInScreen:
			_o.StreamingTimeoutEffect.Value = (this.StreamingTimeoutEffect<ITeleportTransitionWithFadeInScreen>().HasValue ? this.StreamingTimeoutEffect<ITeleportTransitionWithFadeInScreen>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithMp4:
			_o.StreamingTimeoutEffect.Value = (this.StreamingTimeoutEffect<ITeleportTransitionWithMp4>().HasValue ? this.StreamingTimeoutEffect<ITeleportTransitionWithMp4>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithPlayFlow:
			_o.StreamingTimeoutEffect.Value = (this.StreamingTimeoutEffect<ITeleportTransitionWithPlayFlow>().HasValue ? this.StreamingTimeoutEffect<ITeleportTransitionWithPlayFlow>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithSpecialCustomLoading:
			_o.StreamingTimeoutEffect.Value = (this.StreamingTimeoutEffect<ITeleportTransitionWithSpecialCustomLoading>().HasValue ? this.StreamingTimeoutEffect<ITeleportTransitionWithSpecialCustomLoading>().Value.UnPack() : null);
			break;
		}
		_o.LocationOffset = (LocationOffset.HasValue ? LocationOffset.Value.UnPack() : null);
		_o.RotationOffset = (RotationOffset.HasValue ? RotationOffset.Value.UnPack() : null);
	}

	public static Offset<IClientTpToStreamingTargetPoint> Pack(FlatBufferBuilder builder, IClientTpToStreamingTargetPointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IClientTpToStreamingTargetSuccessEffect> streamingSuccessEffectOffset = ((_o.StreamingSuccessEffect == null) ? default(Offset<IClientTpToStreamingTargetSuccessEffect>) : IClientTpToStreamingTargetSuccessEffect.Pack(builder, _o.StreamingSuccessEffect));
		TTeleportTransitionOption streamingTimeoutEffect_type = ((_o.StreamingTimeoutEffect != null) ? _o.StreamingTimeoutEffect.Type : TTeleportTransitionOption.NONE);
		int streamingTimeoutEffectOffset = ((_o.StreamingTimeoutEffect != null) ? TTeleportTransitionOptionUnion.Pack(builder, _o.StreamingTimeoutEffect) : 0);
		Offset<IVectorInfo> locationOffsetOffset = ((_o.LocationOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.LocationOffset));
		Offset<IVectorInfo> rotationOffsetOffset = ((_o.RotationOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RotationOffset));
		return CreateIClientTpToStreamingTargetPoint(builder, _o.Type, streamingSuccessEffectOffset, streamingTimeoutEffect_type, streamingTimeoutEffectOffset, locationOffsetOffset, rotationOffsetOffset);
	}
}

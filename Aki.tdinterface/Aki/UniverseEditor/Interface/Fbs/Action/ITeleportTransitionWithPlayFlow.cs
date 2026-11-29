using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportTransitionWithPlayFlow : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return (ETeleportTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPlayFlow? Flow
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IFadeBackgroundFadeInEffect? FadeInEffect
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IFadeBackgroundFadeInEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IFadeBackgroundFadeOutEffect? FadeOutEffect
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IFadeBackgroundFadeOutEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITeleportTransitionWithPlayFlow GetRootAsITeleportTransitionWithPlayFlow(ByteBuffer _bb)
	{
		return GetRootAsITeleportTransitionWithPlayFlow(_bb, default);
	}

	public static ITeleportTransitionWithPlayFlow GetRootAsITeleportTransitionWithPlayFlow(ByteBuffer _bb, ITeleportTransitionWithPlayFlow obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportTransitionWithPlayFlow __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportTransitionWithPlayFlow> CreateITeleportTransitionWithPlayFlow(FlatBufferBuilder builder, ETeleportTransitionType Type = ETeleportTransitionType.PlayMp4, Offset<IPlayFlow> FlowOffset = default(Offset<IPlayFlow>), Offset<IFadeBackgroundFadeInEffect> FadeInEffectOffset = default(Offset<IFadeBackgroundFadeInEffect>), Offset<IFadeBackgroundFadeOutEffect> FadeOutEffectOffset = default(Offset<IFadeBackgroundFadeOutEffect>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddFadeOutEffect(builder, FadeOutEffectOffset);
		AddFadeInEffect(builder, FadeInEffectOffset);
		AddFlow(builder, FlowOffset);
		AddType(builder, Type);
		return EndITeleportTransitionWithPlayFlow(builder);
	}

	public static void StartITeleportTransitionWithPlayFlow(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleportTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFlow(FlatBufferBuilder builder, Offset<IPlayFlow> flowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, flowOffset.Value, 0);
	}

	public static void AddFadeInEffect(FlatBufferBuilder builder, Offset<IFadeBackgroundFadeInEffect> fadeInEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, fadeInEffectOffset.Value, 0);
	}

	public static void AddFadeOutEffect(FlatBufferBuilder builder, Offset<IFadeBackgroundFadeOutEffect> fadeOutEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, fadeOutEffectOffset.Value, 0);
	}

	public static Offset<ITeleportTransitionWithPlayFlow> EndITeleportTransitionWithPlayFlow(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportTransitionWithPlayFlow>(builder.EndTable());
	}

	public ITeleportTransitionWithPlayFlowT UnPack()
	{
		ITeleportTransitionWithPlayFlowT teleportTransitionWithPlayFlowT = new ITeleportTransitionWithPlayFlowT();
		UnPackTo(teleportTransitionWithPlayFlowT);
		return teleportTransitionWithPlayFlowT;
	}

	public void UnPackTo(ITeleportTransitionWithPlayFlowT _o)
	{
		_o.Type = Type;
		_o.Flow = (Flow.HasValue ? Flow.Value.UnPack() : null);
		_o.FadeInEffect = (FadeInEffect.HasValue ? FadeInEffect.Value.UnPack() : null);
		_o.FadeOutEffect = (FadeOutEffect.HasValue ? FadeOutEffect.Value.UnPack() : null);
	}

	public static Offset<ITeleportTransitionWithPlayFlow> Pack(FlatBufferBuilder builder, ITeleportTransitionWithPlayFlowT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlayFlow> flowOffset = ((_o.Flow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.Flow));
		Offset<IFadeBackgroundFadeInEffect> fadeInEffectOffset = ((_o.FadeInEffect == null) ? default(Offset<IFadeBackgroundFadeInEffect>) : IFadeBackgroundFadeInEffect.Pack(builder, _o.FadeInEffect));
		Offset<IFadeBackgroundFadeOutEffect> fadeOutEffectOffset = ((_o.FadeOutEffect == null) ? default(Offset<IFadeBackgroundFadeOutEffect>) : IFadeBackgroundFadeOutEffect.Pack(builder, _o.FadeOutEffect));
		return CreateITeleportTransitionWithPlayFlow(builder, _o.Type, flowOffset, fadeInEffectOffset, fadeOutEffectOffset);
	}
}

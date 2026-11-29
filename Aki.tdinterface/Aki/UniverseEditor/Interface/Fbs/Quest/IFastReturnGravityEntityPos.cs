using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFastReturnGravityEntityPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFastReturnPosType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFastReturnPosType.EntityPos;
			}
			return (EFastReturnPosType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TTeleportTransitionOption TransitionOptionType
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFastReturnGravityEntityPos GetRootAsIFastReturnGravityEntityPos(ByteBuffer _bb)
	{
		return GetRootAsIFastReturnGravityEntityPos(_bb, default);
	}

	public static IFastReturnGravityEntityPos GetRootAsIFastReturnGravityEntityPos(ByteBuffer _bb, IFastReturnGravityEntityPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFastReturnGravityEntityPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TransitionOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITeleportTransitionInDigitalScreen TransitionOptionAsITeleportTransitionInDigitalScreen()
	{
		return this.TransitionOption<ITeleportTransitionInDigitalScreen>().Value;
	}

	public ITeleportTransitionInSeamlessType TransitionOptionAsITeleportTransitionInSeamlessType()
	{
		return this.TransitionOption<ITeleportTransitionInSeamlessType>().Value;
	}

	public ITeleportTransitionWithCenterText TransitionOptionAsITeleportTransitionWithCenterText()
	{
		return this.TransitionOption<ITeleportTransitionWithCenterText>().Value;
	}

	public ITeleportTransitionWithCharacterDisplay TransitionOptionAsITeleportTransitionWithCharacterDisplay()
	{
		return this.TransitionOption<ITeleportTransitionWithCharacterDisplay>().Value;
	}

	public ITeleportTransitionWithCustomLoading TransitionOptionAsITeleportTransitionWithCustomLoading()
	{
		return this.TransitionOption<ITeleportTransitionWithCustomLoading>().Value;
	}

	public ITeleportTransitionWithCustomScreen TransitionOptionAsITeleportTransitionWithCustomScreen()
	{
		return this.TransitionOption<ITeleportTransitionWithCustomScreen>().Value;
	}

	public ITeleportTransitionWithEffect TransitionOptionAsITeleportTransitionWithEffect()
	{
		return this.TransitionOption<ITeleportTransitionWithEffect>().Value;
	}

	public ITeleportTransitionWithFadeInScreen TransitionOptionAsITeleportTransitionWithFadeInScreen()
	{
		return this.TransitionOption<ITeleportTransitionWithFadeInScreen>().Value;
	}

	public ITeleportTransitionWithMp4 TransitionOptionAsITeleportTransitionWithMp4()
	{
		return this.TransitionOption<ITeleportTransitionWithMp4>().Value;
	}

	public ITeleportTransitionWithPlayFlow TransitionOptionAsITeleportTransitionWithPlayFlow()
	{
		return this.TransitionOption<ITeleportTransitionWithPlayFlow>().Value;
	}

	public ITeleportTransitionWithSpecialCustomLoading TransitionOptionAsITeleportTransitionWithSpecialCustomLoading()
	{
		return this.TransitionOption<ITeleportTransitionWithSpecialCustomLoading>().Value;
	}

	public static Offset<IFastReturnGravityEntityPos> CreateIFastReturnGravityEntityPos(FlatBufferBuilder builder, EFastReturnPosType Type = EFastReturnPosType.EntityPos, int EntityId = 0, TTeleportTransitionOption TransitionOption_type = TTeleportTransitionOption.NONE, int TransitionOptionOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTransitionOption(builder, TransitionOptionOffset);
		AddEntityId(builder, EntityId);
		AddTransitionOptionType(builder, TransitionOption_type);
		AddType(builder, Type);
		return EndIFastReturnGravityEntityPos(builder);
	}

	public static void StartIFastReturnGravityEntityPos(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EFastReturnPosType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddTransitionOptionType(FlatBufferBuilder builder, TTeleportTransitionOption transitionOptionType)
	{
		builder.AddByte(2, (byte)transitionOptionType, (byte)0);
	}

	public static void AddTransitionOption(FlatBufferBuilder builder, int transitionOptionOffset)
	{
		builder.AddOffset(3, transitionOptionOffset, 0);
	}

	public static Offset<IFastReturnGravityEntityPos> EndIFastReturnGravityEntityPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFastReturnGravityEntityPos>(builder.EndTable());
	}

	public IFastReturnGravityEntityPosT UnPack()
	{
		IFastReturnGravityEntityPosT fastReturnGravityEntityPosT = new IFastReturnGravityEntityPosT();
		UnPackTo(fastReturnGravityEntityPosT);
		return fastReturnGravityEntityPosT;
	}

	public void UnPackTo(IFastReturnGravityEntityPosT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.TransitionOption = new TTeleportTransitionOptionUnion();
		_o.TransitionOption.Type = TransitionOptionType;
		switch (TransitionOptionType)
		{
		case TTeleportTransitionOption.ITeleportTransitionInDigitalScreen:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionInDigitalScreen>().HasValue ? this.TransitionOption<ITeleportTransitionInDigitalScreen>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionInSeamlessType:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionInSeamlessType>().HasValue ? this.TransitionOption<ITeleportTransitionInSeamlessType>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCenterText:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithCenterText>().HasValue ? this.TransitionOption<ITeleportTransitionWithCenterText>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCharacterDisplay:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithCharacterDisplay>().HasValue ? this.TransitionOption<ITeleportTransitionWithCharacterDisplay>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCustomLoading:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithCustomLoading>().HasValue ? this.TransitionOption<ITeleportTransitionWithCustomLoading>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithCustomScreen:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithCustomScreen>().HasValue ? this.TransitionOption<ITeleportTransitionWithCustomScreen>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithEffect:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithEffect>().HasValue ? this.TransitionOption<ITeleportTransitionWithEffect>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithFadeInScreen:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithFadeInScreen>().HasValue ? this.TransitionOption<ITeleportTransitionWithFadeInScreen>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithMp4:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithMp4>().HasValue ? this.TransitionOption<ITeleportTransitionWithMp4>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithPlayFlow:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithPlayFlow>().HasValue ? this.TransitionOption<ITeleportTransitionWithPlayFlow>().Value.UnPack() : null);
			break;
		case TTeleportTransitionOption.ITeleportTransitionWithSpecialCustomLoading:
			_o.TransitionOption.Value = (this.TransitionOption<ITeleportTransitionWithSpecialCustomLoading>().HasValue ? this.TransitionOption<ITeleportTransitionWithSpecialCustomLoading>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IFastReturnGravityEntityPos> Pack(FlatBufferBuilder builder, IFastReturnGravityEntityPosT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTeleportTransitionOption transitionOption_type = ((_o.TransitionOption != null) ? _o.TransitionOption.Type : TTeleportTransitionOption.NONE);
		int transitionOptionOffset = ((_o.TransitionOption != null) ? TTeleportTransitionOptionUnion.Pack(builder, _o.TransitionOption) : 0);
		return CreateIFastReturnGravityEntityPos(builder, _o.Type, _o.EntityId, transitionOption_type, transitionOptionOffset);
	}
}

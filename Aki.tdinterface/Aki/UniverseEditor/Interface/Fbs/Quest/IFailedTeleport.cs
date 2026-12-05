using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFailedTeleport : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPosA? Position
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int PositionEntityId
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

	public bool IsConfirm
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

	public int ConfirmId
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TTeleportTransitionOption.NONE;
			}
			return (TTeleportTransitionOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool GravityFlip
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IFailedTeleport GetRootAsIFailedTeleport(ByteBuffer _bb)
	{
		return GetRootAsIFailedTeleport(_bb, default);
	}

	public static IFailedTeleport GetRootAsIFailedTeleport(ByteBuffer _bb, IFailedTeleport obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFailedTeleport __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TransitionOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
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

	public static Offset<IFailedTeleport> CreateIFailedTeleport(FlatBufferBuilder builder, Offset<IPosA> PositionOffset = default(Offset<IPosA>), int PositionEntityId = 0, bool IsConfirm = false, int ConfirmId = 0, TTeleportTransitionOption TransitionOption_type = TTeleportTransitionOption.NONE, int TransitionOptionOffset = 0, bool GravityFlip = false, byte NullMask = 0)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddTransitionOption(builder, TransitionOptionOffset);
		AddConfirmId(builder, ConfirmId);
		AddPositionEntityId(builder, PositionEntityId);
		AddPosition(builder, PositionOffset);
		AddNullMask(builder, NullMask);
		AddGravityFlip(builder, GravityFlip);
		AddTransitionOptionType(builder, TransitionOption_type);
		AddIsConfirm(builder, IsConfirm);
		return EndIFailedTeleport(builder);
	}

	public static void StartIFailedTeleport(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IPosA> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, positionOffset.Value, 0);
	}

	public static void AddPositionEntityId(FlatBufferBuilder builder, int positionEntityId)
	{
		builder.AddInt(1, positionEntityId, 0);
	}

	public static void AddIsConfirm(FlatBufferBuilder builder, bool isConfirm)
	{
		builder.AddBool(2, isConfirm, false);
	}

	public static void AddConfirmId(FlatBufferBuilder builder, int confirmId)
	{
		builder.AddInt(3, confirmId, 0);
	}

	public static void AddTransitionOptionType(FlatBufferBuilder builder, TTeleportTransitionOption transitionOptionType)
	{
		builder.AddByte(4, (byte)transitionOptionType, (byte)0);
	}

	public static void AddTransitionOption(FlatBufferBuilder builder, int transitionOptionOffset)
	{
		builder.AddOffset(5, transitionOptionOffset, 0);
	}

	public static void AddGravityFlip(FlatBufferBuilder builder, bool gravityFlip)
	{
		builder.AddBool(6, gravityFlip, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IFailedTeleport> EndIFailedTeleport(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFailedTeleport>(builder.EndTable());
	}

	public IFailedTeleportT UnPack()
	{
		IFailedTeleportT failedTeleportT = new IFailedTeleportT();
		UnPackTo(failedTeleportT);
		return failedTeleportT;
	}

	public void UnPackTo(IFailedTeleportT _o)
	{
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.PositionEntityId = PositionEntityId;
		_o.IsConfirm = IsConfirm;
		_o.ConfirmId = ConfirmId;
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
		_o.GravityFlip = GravityFlip;
		_o.NullMask = NullMask;
	}

	public static Offset<IFailedTeleport> Pack(FlatBufferBuilder builder, IFailedTeleportT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosA> positionOffset = ((_o.Position == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.Position));
		TTeleportTransitionOption transitionOption_type = ((_o.TransitionOption != null) ? _o.TransitionOption.Type : TTeleportTransitionOption.NONE);
		int transitionOptionOffset = ((_o.TransitionOption != null) ? TTeleportTransitionOptionUnion.Pack(builder, _o.TransitionOption) : 0);
		return CreateIFailedTeleport(builder, positionOffset, _o.PositionEntityId, _o.IsConfirm, _o.ConfirmId, transitionOption_type, transitionOptionOffset, _o.GravityFlip, _o.NullMask);
	}
}

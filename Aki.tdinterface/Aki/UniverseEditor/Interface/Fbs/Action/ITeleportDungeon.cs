using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportDungeon : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int DungeonId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsRegroup
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int LocationEntityId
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

	public TTeleportTransitionOption TransitionOptionType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TTeleportTransitionOption.NONE;
			}
			return (TTeleportTransitionOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsNeedSecondaryConfirmation
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool UseLocationEntityGravity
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

	public bool ContinueSave
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsBanMapSound
	{
		get
		{
			int num = __p.__offset(20);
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
			int num = __p.__offset(22);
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

	public static ITeleportDungeon GetRootAsITeleportDungeon(ByteBuffer _bb)
	{
		return GetRootAsITeleportDungeon(_bb, default);
	}

	public static ITeleportDungeon GetRootAsITeleportDungeon(ByteBuffer _bb, ITeleportDungeon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportDungeon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TransitionOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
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

	public static Offset<ITeleportDungeon> CreateITeleportDungeon(FlatBufferBuilder builder, int DungeonId = 0, bool IsRegroup = false, int LocationEntityId = 0, TTeleportTransitionOption TransitionOption_type = TTeleportTransitionOption.NONE, int TransitionOptionOffset = 0, bool IsNeedSecondaryConfirmation = false, bool UseLocationEntityGravity = false, bool ContinueSave = false, bool IsBanMapSound = false, byte NullMask = 0)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddTransitionOption(builder, TransitionOptionOffset);
		AddLocationEntityId(builder, LocationEntityId);
		AddDungeonId(builder, DungeonId);
		AddNullMask(builder, NullMask);
		AddIsBanMapSound(builder, IsBanMapSound);
		AddContinueSave(builder, ContinueSave);
		AddUseLocationEntityGravity(builder, UseLocationEntityGravity);
		AddIsNeedSecondaryConfirmation(builder, IsNeedSecondaryConfirmation);
		AddTransitionOptionType(builder, TransitionOption_type);
		AddIsRegroup(builder, IsRegroup);
		return EndITeleportDungeon(builder);
	}

	public static void StartITeleportDungeon(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(0, dungeonId, 0);
	}

	public static void AddIsRegroup(FlatBufferBuilder builder, bool isRegroup)
	{
		builder.AddBool(1, isRegroup, false);
	}

	public static void AddLocationEntityId(FlatBufferBuilder builder, int locationEntityId)
	{
		builder.AddInt(2, locationEntityId, 0);
	}

	public static void AddTransitionOptionType(FlatBufferBuilder builder, TTeleportTransitionOption transitionOptionType)
	{
		builder.AddByte(3, (byte)transitionOptionType, (byte)0);
	}

	public static void AddTransitionOption(FlatBufferBuilder builder, int transitionOptionOffset)
	{
		builder.AddOffset(4, transitionOptionOffset, 0);
	}

	public static void AddIsNeedSecondaryConfirmation(FlatBufferBuilder builder, bool isNeedSecondaryConfirmation)
	{
		builder.AddBool(5, isNeedSecondaryConfirmation, false);
	}

	public static void AddUseLocationEntityGravity(FlatBufferBuilder builder, bool useLocationEntityGravity)
	{
		builder.AddBool(6, useLocationEntityGravity, false);
	}

	public static void AddContinueSave(FlatBufferBuilder builder, bool continueSave)
	{
		builder.AddBool(7, continueSave, false);
	}

	public static void AddIsBanMapSound(FlatBufferBuilder builder, bool isBanMapSound)
	{
		builder.AddBool(8, isBanMapSound, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<ITeleportDungeon> EndITeleportDungeon(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportDungeon>(builder.EndTable());
	}

	public ITeleportDungeonT UnPack()
	{
		ITeleportDungeonT teleportDungeonT = new ITeleportDungeonT();
		UnPackTo(teleportDungeonT);
		return teleportDungeonT;
	}

	public void UnPackTo(ITeleportDungeonT _o)
	{
		_o.DungeonId = DungeonId;
		_o.IsRegroup = IsRegroup;
		_o.LocationEntityId = LocationEntityId;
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
		_o.IsNeedSecondaryConfirmation = IsNeedSecondaryConfirmation;
		_o.UseLocationEntityGravity = UseLocationEntityGravity;
		_o.ContinueSave = ContinueSave;
		_o.IsBanMapSound = IsBanMapSound;
		_o.NullMask = NullMask;
	}

	public static Offset<ITeleportDungeon> Pack(FlatBufferBuilder builder, ITeleportDungeonT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTeleportTransitionOption transitionOption_type = ((_o.TransitionOption != null) ? _o.TransitionOption.Type : TTeleportTransitionOption.NONE);
		int transitionOptionOffset = ((_o.TransitionOption != null) ? TTeleportTransitionOptionUnion.Pack(builder, _o.TransitionOption) : 0);
		return CreateITeleportDungeon(builder, _o.DungeonId, _o.IsRegroup, _o.LocationEntityId, transitionOption_type, transitionOptionOffset, _o.IsNeedSecondaryConfirmation, _o.UseLocationEntityGravity, _o.ContinueSave, _o.IsBanMapSound, _o.NullMask);
	}
}

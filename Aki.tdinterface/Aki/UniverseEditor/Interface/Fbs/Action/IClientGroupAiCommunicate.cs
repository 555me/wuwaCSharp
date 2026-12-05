using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientGroupAiCommunicate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExecClientBattleActionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExecClientBattleActionType.SendTagEventToControlCharacter;
			}
			return (EExecClientBattleActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int GroupEntityId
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

	public TGroupAiCommunicateOption OptionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TGroupAiCommunicateOption.NONE;
			}
			return (TGroupAiCommunicateOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientGroupAiCommunicate GetRootAsIClientGroupAiCommunicate(ByteBuffer _bb)
	{
		return GetRootAsIClientGroupAiCommunicate(_bb, default);
	}

	public static IClientGroupAiCommunicate GetRootAsIClientGroupAiCommunicate(ByteBuffer _bb, IClientGroupAiCommunicate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientGroupAiCommunicate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IGroupAiCommunicateAddTag OptionAsIGroupAiCommunicateAddTag()
	{
		return this.Option<IGroupAiCommunicateAddTag>().Value;
	}

	public IGroupAiCommunicateRemoveTag OptionAsIGroupAiCommunicateRemoveTag()
	{
		return this.Option<IGroupAiCommunicateRemoveTag>().Value;
	}

	public static Offset<IClientGroupAiCommunicate> CreateIClientGroupAiCommunicate(FlatBufferBuilder builder, EExecClientBattleActionType Type = EExecClientBattleActionType.SendTagEventToControlCharacter, int GroupEntityId = 0, TGroupAiCommunicateOption Option_type = TGroupAiCommunicateOption.NONE, int OptionOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddOption(builder, OptionOffset);
		AddGroupEntityId(builder, GroupEntityId);
		AddOptionType(builder, Option_type);
		AddType(builder, Type);
		return EndIClientGroupAiCommunicate(builder);
	}

	public static void StartIClientGroupAiCommunicate(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EExecClientBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGroupEntityId(FlatBufferBuilder builder, int groupEntityId)
	{
		builder.AddInt(1, groupEntityId, 0);
	}

	public static void AddOptionType(FlatBufferBuilder builder, TGroupAiCommunicateOption optionType)
	{
		builder.AddByte(2, (byte)optionType, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, int optionOffset)
	{
		builder.AddOffset(3, optionOffset, 0);
	}

	public static Offset<IClientGroupAiCommunicate> EndIClientGroupAiCommunicate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientGroupAiCommunicate>(builder.EndTable());
	}

	public IClientGroupAiCommunicateT UnPack()
	{
		IClientGroupAiCommunicateT clientGroupAiCommunicateT = new IClientGroupAiCommunicateT();
		UnPackTo(clientGroupAiCommunicateT);
		return clientGroupAiCommunicateT;
	}

	public void UnPackTo(IClientGroupAiCommunicateT _o)
	{
		_o.Type = Type;
		_o.GroupEntityId = GroupEntityId;
		_o.Option = new TGroupAiCommunicateOptionUnion();
		_o.Option.Type = OptionType;
		switch (OptionType)
		{
		case TGroupAiCommunicateOption.IGroupAiCommunicateAddTag:
			_o.Option.Value = (this.Option<IGroupAiCommunicateAddTag>().HasValue ? this.Option<IGroupAiCommunicateAddTag>().Value.UnPack() : null);
			break;
		case TGroupAiCommunicateOption.IGroupAiCommunicateRemoveTag:
			_o.Option.Value = (this.Option<IGroupAiCommunicateRemoveTag>().HasValue ? this.Option<IGroupAiCommunicateRemoveTag>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IClientGroupAiCommunicate> Pack(FlatBufferBuilder builder, IClientGroupAiCommunicateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TGroupAiCommunicateOption option_type = ((_o.Option != null) ? _o.Option.Type : TGroupAiCommunicateOption.NONE);
		int optionOffset = ((_o.Option != null) ? TGroupAiCommunicateOptionUnion.Pack(builder, _o.Option) : 0);
		return CreateIClientGroupAiCommunicate(builder, _o.Type, _o.GroupEntityId, option_type, optionOffset);
	}
}

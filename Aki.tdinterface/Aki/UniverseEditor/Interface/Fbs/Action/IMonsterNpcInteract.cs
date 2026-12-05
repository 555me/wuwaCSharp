using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMonsterNpcInteract : IFlatbufferObject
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

	public int MonsterNpcEntityId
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

	public IMonsterNpcInteractTriggerHook? Config
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMonsterNpcInteractTriggerHook).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMonsterNpcInteract GetRootAsIMonsterNpcInteract(ByteBuffer _bb)
	{
		return GetRootAsIMonsterNpcInteract(_bb, default);
	}

	public static IMonsterNpcInteract GetRootAsIMonsterNpcInteract(ByteBuffer _bb, IMonsterNpcInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterNpcInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterNpcInteract> CreateIMonsterNpcInteract(FlatBufferBuilder builder, EExecClientBattleActionType Type = EExecClientBattleActionType.SendTagEventToControlCharacter, int MonsterNpcEntityId = 0, Offset<IMonsterNpcInteractTriggerHook> ConfigOffset = default(Offset<IMonsterNpcInteractTriggerHook>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddConfig(builder, ConfigOffset);
		AddMonsterNpcEntityId(builder, MonsterNpcEntityId);
		AddType(builder, Type);
		return EndIMonsterNpcInteract(builder);
	}

	public static void StartIMonsterNpcInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EExecClientBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMonsterNpcEntityId(FlatBufferBuilder builder, int monsterNpcEntityId)
	{
		builder.AddInt(1, monsterNpcEntityId, 0);
	}

	public static void AddConfig(FlatBufferBuilder builder, Offset<IMonsterNpcInteractTriggerHook> configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, configOffset.Value, 0);
	}

	public static Offset<IMonsterNpcInteract> EndIMonsterNpcInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterNpcInteract>(builder.EndTable());
	}

	public IMonsterNpcInteractT UnPack()
	{
		IMonsterNpcInteractT monsterNpcInteractT = new IMonsterNpcInteractT();
		UnPackTo(monsterNpcInteractT);
		return monsterNpcInteractT;
	}

	public void UnPackTo(IMonsterNpcInteractT _o)
	{
		_o.Type = Type;
		_o.MonsterNpcEntityId = MonsterNpcEntityId;
		_o.Config = (Config.HasValue ? Config.Value.UnPack() : null);
	}

	public static Offset<IMonsterNpcInteract> Pack(FlatBufferBuilder builder, IMonsterNpcInteractT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMonsterNpcInteractTriggerHook> configOffset = ((_o.Config == null) ? default(Offset<IMonsterNpcInteractTriggerHook>) : IMonsterNpcInteractTriggerHook.Pack(builder, _o.Config));
		return CreateIMonsterNpcInteract(builder, _o.Type, _o.MonsterNpcEntityId, configOffset);
	}
}

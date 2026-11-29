using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMonsterNpcInteractTriggerHook : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMonsterNpcInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMonsterNpcInteractType.TriggerHook;
			}
			return (EMonsterNpcInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int HookEntityId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMonsterNpcInteractTriggerHook GetRootAsIMonsterNpcInteractTriggerHook(ByteBuffer _bb)
	{
		return GetRootAsIMonsterNpcInteractTriggerHook(_bb, default);
	}

	public static IMonsterNpcInteractTriggerHook GetRootAsIMonsterNpcInteractTriggerHook(ByteBuffer _bb, IMonsterNpcInteractTriggerHook obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterNpcInteractTriggerHook __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterNpcInteractTriggerHook> CreateIMonsterNpcInteractTriggerHook(FlatBufferBuilder builder, EMonsterNpcInteractType Type = EMonsterNpcInteractType.TriggerHook, int HookEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddHookEntityId(builder, HookEntityId);
		AddType(builder, Type);
		return EndIMonsterNpcInteractTriggerHook(builder);
	}

	public static void StartIMonsterNpcInteractTriggerHook(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMonsterNpcInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHookEntityId(FlatBufferBuilder builder, int hookEntityId)
	{
		builder.AddInt(1, hookEntityId, 0);
	}

	public static Offset<IMonsterNpcInteractTriggerHook> EndIMonsterNpcInteractTriggerHook(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterNpcInteractTriggerHook>(builder.EndTable());
	}

	public IMonsterNpcInteractTriggerHookT UnPack()
	{
		IMonsterNpcInteractTriggerHookT monsterNpcInteractTriggerHookT = new IMonsterNpcInteractTriggerHookT();
		UnPackTo(monsterNpcInteractTriggerHookT);
		return monsterNpcInteractTriggerHookT;
	}

	public void UnPackTo(IMonsterNpcInteractTriggerHookT _o)
	{
		_o.Type = Type;
		_o.HookEntityId = HookEntityId;
	}

	public static Offset<IMonsterNpcInteractTriggerHook> Pack(FlatBufferBuilder builder, IMonsterNpcInteractTriggerHookT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMonsterNpcInteractTriggerHook(builder, _o.Type, _o.HookEntityId);
	}
}

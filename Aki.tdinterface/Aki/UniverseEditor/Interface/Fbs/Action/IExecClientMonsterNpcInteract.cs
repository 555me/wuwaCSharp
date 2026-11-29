using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExecClientMonsterNpcInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MonsterNpcEntityId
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

	public IMonsterNpcInteractTriggerHook? Config
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IExecClientMonsterNpcInteract GetRootAsIExecClientMonsterNpcInteract(ByteBuffer _bb)
	{
		return GetRootAsIExecClientMonsterNpcInteract(_bb, default);
	}

	public static IExecClientMonsterNpcInteract GetRootAsIExecClientMonsterNpcInteract(ByteBuffer _bb, IExecClientMonsterNpcInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExecClientMonsterNpcInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IExecClientMonsterNpcInteract> CreateIExecClientMonsterNpcInteract(FlatBufferBuilder builder, int MonsterNpcEntityId = 0, Offset<IMonsterNpcInteractTriggerHook> ConfigOffset = default(Offset<IMonsterNpcInteractTriggerHook>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfig(builder, ConfigOffset);
		AddMonsterNpcEntityId(builder, MonsterNpcEntityId);
		return EndIExecClientMonsterNpcInteract(builder);
	}

	public static void StartIExecClientMonsterNpcInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMonsterNpcEntityId(FlatBufferBuilder builder, int monsterNpcEntityId)
	{
		builder.AddInt(0, monsterNpcEntityId, 0);
	}

	public static void AddConfig(FlatBufferBuilder builder, Offset<IMonsterNpcInteractTriggerHook> configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, configOffset.Value, 0);
	}

	public static Offset<IExecClientMonsterNpcInteract> EndIExecClientMonsterNpcInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExecClientMonsterNpcInteract>(builder.EndTable());
	}

	public IExecClientMonsterNpcInteractT UnPack()
	{
		IExecClientMonsterNpcInteractT execClientMonsterNpcInteractT = new IExecClientMonsterNpcInteractT();
		UnPackTo(execClientMonsterNpcInteractT);
		return execClientMonsterNpcInteractT;
	}

	public void UnPackTo(IExecClientMonsterNpcInteractT _o)
	{
		_o.MonsterNpcEntityId = MonsterNpcEntityId;
		_o.Config = (Config.HasValue ? Config.Value.UnPack() : null);
	}

	public static Offset<IExecClientMonsterNpcInteract> Pack(FlatBufferBuilder builder, IExecClientMonsterNpcInteractT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMonsterNpcInteractTriggerHook> configOffset = ((_o.Config == null) ? default(Offset<IMonsterNpcInteractTriggerHook>) : IMonsterNpcInteractTriggerHook.Pack(builder, _o.Config));
		return CreateIExecClientMonsterNpcInteract(builder, _o.MonsterNpcEntityId, configOffset);
	}
}

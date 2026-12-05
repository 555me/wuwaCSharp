using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IKuroSimpleCombatKillMonsterSystemConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnableSystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnableSystemType.GradingSystem;
			}
			return (EEnableSystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IKuroSimpleCombatKillMonsterSystemConfig GetRootAsIKuroSimpleCombatKillMonsterSystemConfig(ByteBuffer _bb)
	{
		return GetRootAsIKuroSimpleCombatKillMonsterSystemConfig(_bb, default);
	}

	public static IKuroSimpleCombatKillMonsterSystemConfig GetRootAsIKuroSimpleCombatKillMonsterSystemConfig(ByteBuffer _bb, IKuroSimpleCombatKillMonsterSystemConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IKuroSimpleCombatKillMonsterSystemConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IKuroSimpleCombatKillMonsterSystemConfig> CreateIKuroSimpleCombatKillMonsterSystemConfig(FlatBufferBuilder builder, EEnableSystemType Type = EEnableSystemType.GradingSystem)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIKuroSimpleCombatKillMonsterSystemConfig(builder);
	}

	public static void StartIKuroSimpleCombatKillMonsterSystemConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EEnableSystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IKuroSimpleCombatKillMonsterSystemConfig> EndIKuroSimpleCombatKillMonsterSystemConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IKuroSimpleCombatKillMonsterSystemConfig>(builder.EndTable());
	}

	public IKuroSimpleCombatKillMonsterSystemConfigT UnPack()
	{
		IKuroSimpleCombatKillMonsterSystemConfigT kuroSimpleCombatKillMonsterSystemConfigT = new IKuroSimpleCombatKillMonsterSystemConfigT();
		UnPackTo(kuroSimpleCombatKillMonsterSystemConfigT);
		return kuroSimpleCombatKillMonsterSystemConfigT;
	}

	public void UnPackTo(IKuroSimpleCombatKillMonsterSystemConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IKuroSimpleCombatKillMonsterSystemConfig> Pack(FlatBufferBuilder builder, IKuroSimpleCombatKillMonsterSystemConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIKuroSimpleCombatKillMonsterSystemConfig(builder, _o.Type);
	}
}

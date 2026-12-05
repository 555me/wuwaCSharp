using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterCombatInteractionWaterBoxStagnation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMonsterCombatInteractionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMonsterCombatInteractionType.WaterBoxStagnation;
			}
			return (EMonsterCombatInteractionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMonsterCombatInteractionWaterBoxStagnation GetRootAsIMonsterCombatInteractionWaterBoxStagnation(ByteBuffer _bb)
	{
		return GetRootAsIMonsterCombatInteractionWaterBoxStagnation(_bb, default);
	}

	public static IMonsterCombatInteractionWaterBoxStagnation GetRootAsIMonsterCombatInteractionWaterBoxStagnation(ByteBuffer _bb, IMonsterCombatInteractionWaterBoxStagnation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterCombatInteractionWaterBoxStagnation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterCombatInteractionWaterBoxStagnation> CreateIMonsterCombatInteractionWaterBoxStagnation(FlatBufferBuilder builder, EMonsterCombatInteractionType Type = EMonsterCombatInteractionType.WaterBoxStagnation)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMonsterCombatInteractionWaterBoxStagnation(builder);
	}

	public static void StartIMonsterCombatInteractionWaterBoxStagnation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMonsterCombatInteractionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMonsterCombatInteractionWaterBoxStagnation> EndIMonsterCombatInteractionWaterBoxStagnation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterCombatInteractionWaterBoxStagnation>(builder.EndTable());
	}

	public IMonsterCombatInteractionWaterBoxStagnationT UnPack()
	{
		IMonsterCombatInteractionWaterBoxStagnationT monsterCombatInteractionWaterBoxStagnationT = new IMonsterCombatInteractionWaterBoxStagnationT();
		UnPackTo(monsterCombatInteractionWaterBoxStagnationT);
		return monsterCombatInteractionWaterBoxStagnationT;
	}

	public void UnPackTo(IMonsterCombatInteractionWaterBoxStagnationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMonsterCombatInteractionWaterBoxStagnation> Pack(FlatBufferBuilder builder, IMonsterCombatInteractionWaterBoxStagnationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMonsterCombatInteractionWaterBoxStagnation(builder, _o.Type);
	}
}

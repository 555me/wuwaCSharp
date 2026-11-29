using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterCombatInteractionFrequencyPaint : IFlatbufferObject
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

	public int FrequencyPaintTableId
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

	public static IMonsterCombatInteractionFrequencyPaint GetRootAsIMonsterCombatInteractionFrequencyPaint(ByteBuffer _bb)
	{
		return GetRootAsIMonsterCombatInteractionFrequencyPaint(_bb, default);
	}

	public static IMonsterCombatInteractionFrequencyPaint GetRootAsIMonsterCombatInteractionFrequencyPaint(ByteBuffer _bb, IMonsterCombatInteractionFrequencyPaint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterCombatInteractionFrequencyPaint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterCombatInteractionFrequencyPaint> CreateIMonsterCombatInteractionFrequencyPaint(FlatBufferBuilder builder, EMonsterCombatInteractionType Type = EMonsterCombatInteractionType.WaterBoxStagnation, int FrequencyPaintTableId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFrequencyPaintTableId(builder, FrequencyPaintTableId);
		AddType(builder, Type);
		return EndIMonsterCombatInteractionFrequencyPaint(builder);
	}

	public static void StartIMonsterCombatInteractionFrequencyPaint(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMonsterCombatInteractionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFrequencyPaintTableId(FlatBufferBuilder builder, int frequencyPaintTableId)
	{
		builder.AddInt(1, frequencyPaintTableId, 0);
	}

	public static Offset<IMonsterCombatInteractionFrequencyPaint> EndIMonsterCombatInteractionFrequencyPaint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterCombatInteractionFrequencyPaint>(builder.EndTable());
	}

	public IMonsterCombatInteractionFrequencyPaintT UnPack()
	{
		IMonsterCombatInteractionFrequencyPaintT monsterCombatInteractionFrequencyPaintT = new IMonsterCombatInteractionFrequencyPaintT();
		UnPackTo(monsterCombatInteractionFrequencyPaintT);
		return monsterCombatInteractionFrequencyPaintT;
	}

	public void UnPackTo(IMonsterCombatInteractionFrequencyPaintT _o)
	{
		_o.Type = Type;
		_o.FrequencyPaintTableId = FrequencyPaintTableId;
	}

	public static Offset<IMonsterCombatInteractionFrequencyPaint> Pack(FlatBufferBuilder builder, IMonsterCombatInteractionFrequencyPaintT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMonsterCombatInteractionFrequencyPaint(builder, _o.Type, _o.FrequencyPaintTableId);
	}
}

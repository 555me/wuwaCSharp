using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IConditionDebugData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EConditionLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EConditionLogicType.BaseAccessQuest;
			}
			return (EConditionLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConditionDebugData GetRootAsIConditionDebugData(ByteBuffer _bb)
	{
		return GetRootAsIConditionDebugData(_bb, default);
	}

	public static IConditionDebugData GetRootAsIConditionDebugData(ByteBuffer _bb, IConditionDebugData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditionDebugData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IConditionDebugData> CreateIConditionDebugData(FlatBufferBuilder builder, EConditionLogicType Type = EConditionLogicType.BaseAccessQuest)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIConditionDebugData(builder);
	}

	public static void StartIConditionDebugData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EConditionLogicType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IConditionDebugData> EndIConditionDebugData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConditionDebugData>(builder.EndTable());
	}

	public IConditionDebugDataT UnPack()
	{
		IConditionDebugDataT conditionDebugDataT = new IConditionDebugDataT();
		UnPackTo(conditionDebugDataT);
		return conditionDebugDataT;
	}

	public void UnPackTo(IConditionDebugDataT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IConditionDebugData> Pack(FlatBufferBuilder builder, IConditionDebugDataT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIConditionDebugData(builder, _o.Type);
	}
}

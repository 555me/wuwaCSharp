using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrapDefenseConditionStepBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrapDefenseConditionStep Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrapDefenseConditionStep.Reward;
			}
			return (ETrapDefenseConditionStep)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrapDefenseConditionStepBase GetRootAsITrapDefenseConditionStepBase(ByteBuffer _bb)
	{
		return GetRootAsITrapDefenseConditionStepBase(_bb, default);
	}

	public static ITrapDefenseConditionStepBase GetRootAsITrapDefenseConditionStepBase(ByteBuffer _bb, ITrapDefenseConditionStepBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefenseConditionStepBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrapDefenseConditionStepBase> CreateITrapDefenseConditionStepBase(FlatBufferBuilder builder, ETrapDefenseConditionStep Type = ETrapDefenseConditionStep.Reward)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITrapDefenseConditionStepBase(builder);
	}

	public static void StartITrapDefenseConditionStepBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETrapDefenseConditionStep type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITrapDefenseConditionStepBase> EndITrapDefenseConditionStepBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefenseConditionStepBase>(builder.EndTable());
	}

	public ITrapDefenseConditionStepBaseT UnPack()
	{
		ITrapDefenseConditionStepBaseT trapDefenseConditionStepBaseT = new ITrapDefenseConditionStepBaseT();
		UnPackTo(trapDefenseConditionStepBaseT);
		return trapDefenseConditionStepBaseT;
	}

	public void UnPackTo(ITrapDefenseConditionStepBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITrapDefenseConditionStepBase> Pack(FlatBufferBuilder builder, ITrapDefenseConditionStepBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrapDefenseConditionStepBase(builder, _o.Type);
	}
}

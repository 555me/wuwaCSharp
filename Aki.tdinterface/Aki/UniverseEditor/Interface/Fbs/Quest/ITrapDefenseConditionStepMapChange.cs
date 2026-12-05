using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrapDefenseConditionStepMapChange : IFlatbufferObject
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

	public static ITrapDefenseConditionStepMapChange GetRootAsITrapDefenseConditionStepMapChange(ByteBuffer _bb)
	{
		return GetRootAsITrapDefenseConditionStepMapChange(_bb, default);
	}

	public static ITrapDefenseConditionStepMapChange GetRootAsITrapDefenseConditionStepMapChange(ByteBuffer _bb, ITrapDefenseConditionStepMapChange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefenseConditionStepMapChange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrapDefenseConditionStepMapChange> CreateITrapDefenseConditionStepMapChange(FlatBufferBuilder builder, ETrapDefenseConditionStep Type = ETrapDefenseConditionStep.Reward)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITrapDefenseConditionStepMapChange(builder);
	}

	public static void StartITrapDefenseConditionStepMapChange(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETrapDefenseConditionStep type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITrapDefenseConditionStepMapChange> EndITrapDefenseConditionStepMapChange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefenseConditionStepMapChange>(builder.EndTable());
	}

	public ITrapDefenseConditionStepMapChangeT UnPack()
	{
		ITrapDefenseConditionStepMapChangeT trapDefenseConditionStepMapChangeT = new ITrapDefenseConditionStepMapChangeT();
		UnPackTo(trapDefenseConditionStepMapChangeT);
		return trapDefenseConditionStepMapChangeT;
	}

	public void UnPackTo(ITrapDefenseConditionStepMapChangeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITrapDefenseConditionStepMapChange> Pack(FlatBufferBuilder builder, ITrapDefenseConditionStepMapChangeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrapDefenseConditionStepMapChange(builder, _o.Type);
	}
}

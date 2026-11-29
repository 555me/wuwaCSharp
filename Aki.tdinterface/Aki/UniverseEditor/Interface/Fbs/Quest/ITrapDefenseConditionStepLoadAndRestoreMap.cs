using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrapDefenseConditionStepLoadAndRestoreMap : IFlatbufferObject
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

	public static ITrapDefenseConditionStepLoadAndRestoreMap GetRootAsITrapDefenseConditionStepLoadAndRestoreMap(ByteBuffer _bb)
	{
		return GetRootAsITrapDefenseConditionStepLoadAndRestoreMap(_bb, default);
	}

	public static ITrapDefenseConditionStepLoadAndRestoreMap GetRootAsITrapDefenseConditionStepLoadAndRestoreMap(ByteBuffer _bb, ITrapDefenseConditionStepLoadAndRestoreMap obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefenseConditionStepLoadAndRestoreMap __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrapDefenseConditionStepLoadAndRestoreMap> CreateITrapDefenseConditionStepLoadAndRestoreMap(FlatBufferBuilder builder, ETrapDefenseConditionStep Type = ETrapDefenseConditionStep.Reward)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITrapDefenseConditionStepLoadAndRestoreMap(builder);
	}

	public static void StartITrapDefenseConditionStepLoadAndRestoreMap(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETrapDefenseConditionStep type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITrapDefenseConditionStepLoadAndRestoreMap> EndITrapDefenseConditionStepLoadAndRestoreMap(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefenseConditionStepLoadAndRestoreMap>(builder.EndTable());
	}

	public ITrapDefenseConditionStepLoadAndRestoreMapT UnPack()
	{
		ITrapDefenseConditionStepLoadAndRestoreMapT trapDefenseConditionStepLoadAndRestoreMapT = new ITrapDefenseConditionStepLoadAndRestoreMapT();
		UnPackTo(trapDefenseConditionStepLoadAndRestoreMapT);
		return trapDefenseConditionStepLoadAndRestoreMapT;
	}

	public void UnPackTo(ITrapDefenseConditionStepLoadAndRestoreMapT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITrapDefenseConditionStepLoadAndRestoreMap> Pack(FlatBufferBuilder builder, ITrapDefenseConditionStepLoadAndRestoreMapT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrapDefenseConditionStepLoadAndRestoreMap(builder, _o.Type);
	}
}

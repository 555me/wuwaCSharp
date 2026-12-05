using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ISurvivorsRougeConditionStepEnd : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESurvivorsRougeConditionStep Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESurvivorsRougeConditionStep.Prepare;
			}
			return (ESurvivorsRougeConditionStep)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISurvivorsRougeConditionStepEnd GetRootAsISurvivorsRougeConditionStepEnd(ByteBuffer _bb)
	{
		return GetRootAsISurvivorsRougeConditionStepEnd(_bb, default);
	}

	public static ISurvivorsRougeConditionStepEnd GetRootAsISurvivorsRougeConditionStepEnd(ByteBuffer _bb, ISurvivorsRougeConditionStepEnd obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISurvivorsRougeConditionStepEnd __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISurvivorsRougeConditionStepEnd> CreateISurvivorsRougeConditionStepEnd(FlatBufferBuilder builder, ESurvivorsRougeConditionStep Type = ESurvivorsRougeConditionStep.Prepare)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISurvivorsRougeConditionStepEnd(builder);
	}

	public static void StartISurvivorsRougeConditionStepEnd(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESurvivorsRougeConditionStep type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISurvivorsRougeConditionStepEnd> EndISurvivorsRougeConditionStepEnd(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISurvivorsRougeConditionStepEnd>(builder.EndTable());
	}

	public ISurvivorsRougeConditionStepEndT UnPack()
	{
		ISurvivorsRougeConditionStepEndT survivorsRougeConditionStepEndT = new ISurvivorsRougeConditionStepEndT();
		UnPackTo(survivorsRougeConditionStepEndT);
		return survivorsRougeConditionStepEndT;
	}

	public void UnPackTo(ISurvivorsRougeConditionStepEndT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISurvivorsRougeConditionStepEnd> Pack(FlatBufferBuilder builder, ISurvivorsRougeConditionStepEndT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISurvivorsRougeConditionStepEnd(builder, _o.Type);
	}
}

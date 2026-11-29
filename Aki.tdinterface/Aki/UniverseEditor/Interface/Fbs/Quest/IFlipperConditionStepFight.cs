using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFlipperConditionStepFight : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFlipperConditionStep Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFlipperConditionStep.Fight;
			}
			return (EFlipperConditionStep)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFlipperConditionStepFight GetRootAsIFlipperConditionStepFight(ByteBuffer _bb)
	{
		return GetRootAsIFlipperConditionStepFight(_bb, default);
	}

	public static IFlipperConditionStepFight GetRootAsIFlipperConditionStepFight(ByteBuffer _bb, IFlipperConditionStepFight obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlipperConditionStepFight __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFlipperConditionStepFight> CreateIFlipperConditionStepFight(FlatBufferBuilder builder, EFlipperConditionStep Type = EFlipperConditionStep.Fight)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFlipperConditionStepFight(builder);
	}

	public static void StartIFlipperConditionStepFight(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFlipperConditionStep type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFlipperConditionStepFight> EndIFlipperConditionStepFight(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlipperConditionStepFight>(builder.EndTable());
	}

	public IFlipperConditionStepFightT UnPack()
	{
		IFlipperConditionStepFightT flipperConditionStepFightT = new IFlipperConditionStepFightT();
		UnPackTo(flipperConditionStepFightT);
		return flipperConditionStepFightT;
	}

	public void UnPackTo(IFlipperConditionStepFightT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFlipperConditionStepFight> Pack(FlatBufferBuilder builder, IFlipperConditionStepFightT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFlipperConditionStepFight(builder, _o.Type);
	}
}

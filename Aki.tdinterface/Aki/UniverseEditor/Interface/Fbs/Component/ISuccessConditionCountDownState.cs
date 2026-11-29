using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISuccessConditionCountDownState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetGearGroupSuccessCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetGearGroupSuccessCondition.SameSpecificState;
			}
			return (ETargetGearGroupSuccessCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISuccessConditionCountDownState GetRootAsISuccessConditionCountDownState(ByteBuffer _bb)
	{
		return GetRootAsISuccessConditionCountDownState(_bb, default);
	}

	public static ISuccessConditionCountDownState GetRootAsISuccessConditionCountDownState(ByteBuffer _bb, ISuccessConditionCountDownState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISuccessConditionCountDownState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISuccessConditionCountDownState> CreateISuccessConditionCountDownState(FlatBufferBuilder builder, ETargetGearGroupSuccessCondition Type = ETargetGearGroupSuccessCondition.SameSpecificState)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISuccessConditionCountDownState(builder);
	}

	public static void StartISuccessConditionCountDownState(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetGearGroupSuccessCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISuccessConditionCountDownState> EndISuccessConditionCountDownState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISuccessConditionCountDownState>(builder.EndTable());
	}

	public ISuccessConditionCountDownStateT UnPack()
	{
		ISuccessConditionCountDownStateT successConditionCountDownStateT = new ISuccessConditionCountDownStateT();
		UnPackTo(successConditionCountDownStateT);
		return successConditionCountDownStateT;
	}

	public void UnPackTo(ISuccessConditionCountDownStateT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISuccessConditionCountDownState> Pack(FlatBufferBuilder builder, ISuccessConditionCountDownStateT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISuccessConditionCountDownState(builder, _o.Type);
	}
}

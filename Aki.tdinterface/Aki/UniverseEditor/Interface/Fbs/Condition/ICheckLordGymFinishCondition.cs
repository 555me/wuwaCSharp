using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckLordGymFinishCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LordGymId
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

	public static ICheckLordGymFinishCondition GetRootAsICheckLordGymFinishCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckLordGymFinishCondition(_bb, default);
	}

	public static ICheckLordGymFinishCondition GetRootAsICheckLordGymFinishCondition(ByteBuffer _bb, ICheckLordGymFinishCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckLordGymFinishCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckLordGymFinishCondition> CreateICheckLordGymFinishCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int LordGymId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLordGymId(builder, LordGymId);
		AddType(builder, Type);
		return EndICheckLordGymFinishCondition(builder);
	}

	public static void StartICheckLordGymFinishCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLordGymId(FlatBufferBuilder builder, int lordGymId)
	{
		builder.AddInt(1, lordGymId, 0);
	}

	public static Offset<ICheckLordGymFinishCondition> EndICheckLordGymFinishCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckLordGymFinishCondition>(builder.EndTable());
	}

	public ICheckLordGymFinishConditionT UnPack()
	{
		ICheckLordGymFinishConditionT checkLordGymFinishConditionT = new ICheckLordGymFinishConditionT();
		UnPackTo(checkLordGymFinishConditionT);
		return checkLordGymFinishConditionT;
	}

	public void UnPackTo(ICheckLordGymFinishConditionT _o)
	{
		_o.Type = Type;
		_o.LordGymId = LordGymId;
	}

	public static Offset<ICheckLordGymFinishCondition> Pack(FlatBufferBuilder builder, ICheckLordGymFinishConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckLordGymFinishCondition(builder, _o.Type, _o.LordGymId);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckDataLayerCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int DataLayerId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsLoad
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckDataLayerCondition GetRootAsICheckDataLayerCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckDataLayerCondition(_bb, default);
	}

	public static ICheckDataLayerCondition GetRootAsICheckDataLayerCondition(ByteBuffer _bb, ICheckDataLayerCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckDataLayerCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckDataLayerCondition> CreateICheckDataLayerCondition(FlatBufferBuilder builder, int DataLayerId = 0, bool IsLoad = false, ECondition Type = ECondition.CompareVar)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDataLayerId(builder, DataLayerId);
		AddType(builder, Type);
		AddIsLoad(builder, IsLoad);
		return EndICheckDataLayerCondition(builder);
	}

	public static void StartICheckDataLayerCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDataLayerId(FlatBufferBuilder builder, int dataLayerId)
	{
		builder.AddInt(0, dataLayerId, 0);
	}

	public static void AddIsLoad(FlatBufferBuilder builder, bool isLoad)
	{
		builder.AddBool(1, isLoad, false);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(2, (byte)type, (byte)0);
	}

	public static Offset<ICheckDataLayerCondition> EndICheckDataLayerCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckDataLayerCondition>(builder.EndTable());
	}

	public ICheckDataLayerConditionT UnPack()
	{
		ICheckDataLayerConditionT checkDataLayerConditionT = new ICheckDataLayerConditionT();
		UnPackTo(checkDataLayerConditionT);
		return checkDataLayerConditionT;
	}

	public void UnPackTo(ICheckDataLayerConditionT _o)
	{
		_o.DataLayerId = DataLayerId;
		_o.IsLoad = IsLoad;
		_o.Type = Type;
	}

	public static Offset<ICheckDataLayerCondition> Pack(FlatBufferBuilder builder, ICheckDataLayerConditionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckDataLayerCondition(builder, _o.DataLayerId, _o.IsLoad, _o.Type);
	}
}

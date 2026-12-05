using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckSystemFunction : IFlatbufferObject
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

	public int SystemId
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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckSystemFunction GetRootAsICheckSystemFunction(ByteBuffer _bb)
	{
		return GetRootAsICheckSystemFunction(_bb, default);
	}

	public static ICheckSystemFunction GetRootAsICheckSystemFunction(ByteBuffer _bb, ICheckSystemFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckSystemFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckSystemFunction> CreateICheckSystemFunction(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int SystemId = 0, ECompare Compare = ECompare.Eq)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSystemId(builder, SystemId);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckSystemFunction(builder);
	}

	public static void StartICheckSystemFunction(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSystemId(FlatBufferBuilder builder, int systemId)
	{
		builder.AddInt(1, systemId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static Offset<ICheckSystemFunction> EndICheckSystemFunction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckSystemFunction>(builder.EndTable());
	}

	public ICheckSystemFunctionT UnPack()
	{
		ICheckSystemFunctionT checkSystemFunctionT = new ICheckSystemFunctionT();
		UnPackTo(checkSystemFunctionT);
		return checkSystemFunctionT;
	}

	public void UnPackTo(ICheckSystemFunctionT _o)
	{
		_o.Type = Type;
		_o.SystemId = SystemId;
		_o.Compare = Compare;
	}

	public static Offset<ICheckSystemFunction> Pack(FlatBufferBuilder builder, ICheckSystemFunctionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckSystemFunction(builder, _o.Type, _o.SystemId, _o.Compare);
	}
}

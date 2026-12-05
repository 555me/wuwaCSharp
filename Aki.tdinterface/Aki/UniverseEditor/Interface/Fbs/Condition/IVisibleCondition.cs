using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IVisibleCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisibleCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisibleCondition.Weather;
			}
			return (EVisibleCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IVisibleCondition GetRootAsIVisibleCondition(ByteBuffer _bb)
	{
		return GetRootAsIVisibleCondition(_bb, default);
	}

	public static IVisibleCondition GetRootAsIVisibleCondition(ByteBuffer _bb, IVisibleCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisibleCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisibleCondition> CreateIVisibleCondition(FlatBufferBuilder builder, EVisibleCondition Type = EVisibleCondition.Weather, ECompare Compare = ECompare.Eq)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndIVisibleCondition(builder);
	}

	public static void StartIVisibleCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EVisibleCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static Offset<IVisibleCondition> EndIVisibleCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisibleCondition>(builder.EndTable());
	}

	public IVisibleConditionT UnPack()
	{
		IVisibleConditionT visibleConditionT = new IVisibleConditionT();
		UnPackTo(visibleConditionT);
		return visibleConditionT;
	}

	public void UnPackTo(IVisibleConditionT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
	}

	public static Offset<IVisibleCondition> Pack(FlatBufferBuilder builder, IVisibleConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisibleCondition(builder, _o.Type, _o.Compare);
	}
}

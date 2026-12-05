using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IHourToHourCondition : IFlatbufferObject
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

	public IHour? Start
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IHour).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IHour? End
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IHour).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IHourToHourCondition GetRootAsIHourToHourCondition(ByteBuffer _bb)
	{
		return GetRootAsIHourToHourCondition(_bb, default);
	}

	public static IHourToHourCondition GetRootAsIHourToHourCondition(ByteBuffer _bb, IHourToHourCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHourToHourCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHourToHourCondition> CreateIHourToHourCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, Offset<IHour> StartOffset = default(Offset<IHour>), Offset<IHour> EndOffset = default(Offset<IHour>), ECompare Compare = ECompare.Eq)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEnd(builder, EndOffset);
		AddStart(builder, StartOffset);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndIHourToHourCondition(builder);
	}

	public static void StartIHourToHourCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStart(FlatBufferBuilder builder, Offset<IHour> startOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, startOffset.Value, 0);
	}

	public static void AddEnd(FlatBufferBuilder builder, Offset<IHour> endOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, endOffset.Value, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(3, (byte)compare, (byte)0);
	}

	public static Offset<IHourToHourCondition> EndIHourToHourCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHourToHourCondition>(builder.EndTable());
	}

	public IHourToHourConditionT UnPack()
	{
		IHourToHourConditionT hourToHourConditionT = new IHourToHourConditionT();
		UnPackTo(hourToHourConditionT);
		return hourToHourConditionT;
	}

	public void UnPackTo(IHourToHourConditionT _o)
	{
		_o.Type = Type;
		_o.Start = (Start.HasValue ? Start.Value.UnPack() : null);
		_o.End = (End.HasValue ? End.Value.UnPack() : null);
		_o.Compare = Compare;
	}

	public static Offset<IHourToHourCondition> Pack(FlatBufferBuilder builder, IHourToHourConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IHour> startOffset = ((_o.Start == null) ? default(Offset<IHour>) : IHour.Pack(builder, _o.Start));
		Offset<IHour> endOffset = ((_o.End == null) ? default(Offset<IHour>) : IHour.Pack(builder, _o.End));
		return CreateIHourToHourCondition(builder, _o.Type, startOffset, endOffset, _o.Compare);
	}
}

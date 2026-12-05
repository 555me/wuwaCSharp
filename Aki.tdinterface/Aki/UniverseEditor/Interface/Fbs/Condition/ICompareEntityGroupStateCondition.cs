using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareEntityGroupStateCondition : IFlatbufferObject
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

	public IEntityGroupCondition? GroupCondition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityGroupCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICompareEntityGroupStateCondition GetRootAsICompareEntityGroupStateCondition(ByteBuffer _bb)
	{
		return GetRootAsICompareEntityGroupStateCondition(_bb, default);
	}

	public static ICompareEntityGroupStateCondition GetRootAsICompareEntityGroupStateCondition(ByteBuffer _bb, ICompareEntityGroupStateCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareEntityGroupStateCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareEntityGroupStateCondition> CreateICompareEntityGroupStateCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, Offset<IEntityGroupCondition> GroupConditionOffset = default(Offset<IEntityGroupCondition>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGroupCondition(builder, GroupConditionOffset);
		AddType(builder, Type);
		return EndICompareEntityGroupStateCondition(builder);
	}

	public static void StartICompareEntityGroupStateCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGroupCondition(FlatBufferBuilder builder, Offset<IEntityGroupCondition> groupConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, groupConditionOffset.Value, 0);
	}

	public static Offset<ICompareEntityGroupStateCondition> EndICompareEntityGroupStateCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareEntityGroupStateCondition>(builder.EndTable());
	}

	public ICompareEntityGroupStateConditionT UnPack()
	{
		ICompareEntityGroupStateConditionT compareEntityGroupStateConditionT = new ICompareEntityGroupStateConditionT();
		UnPackTo(compareEntityGroupStateConditionT);
		return compareEntityGroupStateConditionT;
	}

	public void UnPackTo(ICompareEntityGroupStateConditionT _o)
	{
		_o.Type = Type;
		_o.GroupCondition = (GroupCondition.HasValue ? GroupCondition.Value.UnPack() : null);
	}

	public static Offset<ICompareEntityGroupStateCondition> Pack(FlatBufferBuilder builder, ICompareEntityGroupStateConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEntityGroupCondition> groupConditionOffset = ((_o.GroupCondition == null) ? default(Offset<IEntityGroupCondition>) : IEntityGroupCondition.Pack(builder, _o.GroupCondition));
		return CreateICompareEntityGroupStateCondition(builder, _o.Type, groupConditionOffset);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckDollGrabShowcaseItemComboAchieved : IFlatbufferObject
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

	public int ShowcaseEntityId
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

	public int Count
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ICheckDollGrabShowcaseItemComboAchieved GetRootAsICheckDollGrabShowcaseItemComboAchieved(ByteBuffer _bb)
	{
		return GetRootAsICheckDollGrabShowcaseItemComboAchieved(_bb, default);
	}

	public static ICheckDollGrabShowcaseItemComboAchieved GetRootAsICheckDollGrabShowcaseItemComboAchieved(ByteBuffer _bb, ICheckDollGrabShowcaseItemComboAchieved obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckDollGrabShowcaseItemComboAchieved __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckDollGrabShowcaseItemComboAchieved> CreateICheckDollGrabShowcaseItemComboAchieved(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int ShowcaseEntityId = 0, ECompare Compare = ECompare.Eq, int Count = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCount(builder, Count);
		AddShowcaseEntityId(builder, ShowcaseEntityId);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckDollGrabShowcaseItemComboAchieved(builder);
	}

	public static void StartICheckDollGrabShowcaseItemComboAchieved(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddShowcaseEntityId(FlatBufferBuilder builder, int showcaseEntityId)
	{
		builder.AddInt(1, showcaseEntityId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static void AddCount(FlatBufferBuilder builder, int count)
	{
		builder.AddInt(3, count, 0);
	}

	public static Offset<ICheckDollGrabShowcaseItemComboAchieved> EndICheckDollGrabShowcaseItemComboAchieved(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckDollGrabShowcaseItemComboAchieved>(builder.EndTable());
	}

	public ICheckDollGrabShowcaseItemComboAchievedT UnPack()
	{
		ICheckDollGrabShowcaseItemComboAchievedT checkDollGrabShowcaseItemComboAchievedT = new ICheckDollGrabShowcaseItemComboAchievedT();
		UnPackTo(checkDollGrabShowcaseItemComboAchievedT);
		return checkDollGrabShowcaseItemComboAchievedT;
	}

	public void UnPackTo(ICheckDollGrabShowcaseItemComboAchievedT _o)
	{
		_o.Type = Type;
		_o.ShowcaseEntityId = ShowcaseEntityId;
		_o.Compare = Compare;
		_o.Count = Count;
	}

	public static Offset<ICheckDollGrabShowcaseItemComboAchieved> Pack(FlatBufferBuilder builder, ICheckDollGrabShowcaseItemComboAchievedT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckDollGrabShowcaseItemComboAchieved(builder, _o.Type, _o.ShowcaseEntityId, _o.Compare, _o.Count);
	}
}

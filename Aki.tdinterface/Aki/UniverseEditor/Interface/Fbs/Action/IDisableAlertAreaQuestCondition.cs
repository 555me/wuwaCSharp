using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableAlertAreaQuestCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDisableAlertAreaCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDisableAlertAreaCondition.DungeonCondition;
			}
			return (EDisableAlertAreaCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RelatedQuestId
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

	public static IDisableAlertAreaQuestCondition GetRootAsIDisableAlertAreaQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIDisableAlertAreaQuestCondition(_bb, default);
	}

	public static IDisableAlertAreaQuestCondition GetRootAsIDisableAlertAreaQuestCondition(ByteBuffer _bb, IDisableAlertAreaQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableAlertAreaQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDisableAlertAreaQuestCondition> CreateIDisableAlertAreaQuestCondition(FlatBufferBuilder builder, EDisableAlertAreaCondition Type = EDisableAlertAreaCondition.DungeonCondition, int RelatedQuestId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRelatedQuestId(builder, RelatedQuestId);
		AddType(builder, Type);
		return EndIDisableAlertAreaQuestCondition(builder);
	}

	public static void StartIDisableAlertAreaQuestCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EDisableAlertAreaCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRelatedQuestId(FlatBufferBuilder builder, int relatedQuestId)
	{
		builder.AddInt(1, relatedQuestId, 0);
	}

	public static Offset<IDisableAlertAreaQuestCondition> EndIDisableAlertAreaQuestCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDisableAlertAreaQuestCondition>(builder.EndTable());
	}

	public IDisableAlertAreaQuestConditionT UnPack()
	{
		IDisableAlertAreaQuestConditionT disableAlertAreaQuestConditionT = new IDisableAlertAreaQuestConditionT();
		UnPackTo(disableAlertAreaQuestConditionT);
		return disableAlertAreaQuestConditionT;
	}

	public void UnPackTo(IDisableAlertAreaQuestConditionT _o)
	{
		_o.Type = Type;
		_o.RelatedQuestId = RelatedQuestId;
	}

	public static Offset<IDisableAlertAreaQuestCondition> Pack(FlatBufferBuilder builder, IDisableAlertAreaQuestConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDisableAlertAreaQuestCondition(builder, _o.Type, _o.RelatedQuestId);
	}
}

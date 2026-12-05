using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckLevelPlayChildQuestFinished : IFlatbufferObject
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

	public int ChildQuestId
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

	public static ICheckLevelPlayChildQuestFinished GetRootAsICheckLevelPlayChildQuestFinished(ByteBuffer _bb)
	{
		return GetRootAsICheckLevelPlayChildQuestFinished(_bb, default);
	}

	public static ICheckLevelPlayChildQuestFinished GetRootAsICheckLevelPlayChildQuestFinished(ByteBuffer _bb, ICheckLevelPlayChildQuestFinished obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckLevelPlayChildQuestFinished __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckLevelPlayChildQuestFinished> CreateICheckLevelPlayChildQuestFinished(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int ChildQuestId = 0, ECompare Compare = ECompare.Eq)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddChildQuestId(builder, ChildQuestId);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckLevelPlayChildQuestFinished(builder);
	}

	public static void StartICheckLevelPlayChildQuestFinished(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddChildQuestId(FlatBufferBuilder builder, int childQuestId)
	{
		builder.AddInt(1, childQuestId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static Offset<ICheckLevelPlayChildQuestFinished> EndICheckLevelPlayChildQuestFinished(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckLevelPlayChildQuestFinished>(builder.EndTable());
	}

	public ICheckLevelPlayChildQuestFinishedT UnPack()
	{
		ICheckLevelPlayChildQuestFinishedT checkLevelPlayChildQuestFinishedT = new ICheckLevelPlayChildQuestFinishedT();
		UnPackTo(checkLevelPlayChildQuestFinishedT);
		return checkLevelPlayChildQuestFinishedT;
	}

	public void UnPackTo(ICheckLevelPlayChildQuestFinishedT _o)
	{
		_o.Type = Type;
		_o.ChildQuestId = ChildQuestId;
		_o.Compare = Compare;
	}

	public static Offset<ICheckLevelPlayChildQuestFinished> Pack(FlatBufferBuilder builder, ICheckLevelPlayChildQuestFinishedT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckLevelPlayChildQuestFinished(builder, _o.Type, _o.ChildQuestId, _o.Compare);
	}
}

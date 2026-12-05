using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsTrackingCurrentQuest : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckIsTrackingCurrentQuest GetRootAsICheckIsTrackingCurrentQuest(ByteBuffer _bb)
	{
		return GetRootAsICheckIsTrackingCurrentQuest(_bb, default);
	}

	public static ICheckIsTrackingCurrentQuest GetRootAsICheckIsTrackingCurrentQuest(ByteBuffer _bb, ICheckIsTrackingCurrentQuest obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsTrackingCurrentQuest __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckIsTrackingCurrentQuest> CreateICheckIsTrackingCurrentQuest(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICheckIsTrackingCurrentQuest(builder);
	}

	public static void StartICheckIsTrackingCurrentQuest(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICheckIsTrackingCurrentQuest> EndICheckIsTrackingCurrentQuest(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckIsTrackingCurrentQuest>(builder.EndTable());
	}

	public ICheckIsTrackingCurrentQuestT UnPack()
	{
		ICheckIsTrackingCurrentQuestT checkIsTrackingCurrentQuestT = new ICheckIsTrackingCurrentQuestT();
		UnPackTo(checkIsTrackingCurrentQuestT);
		return checkIsTrackingCurrentQuestT;
	}

	public void UnPackTo(ICheckIsTrackingCurrentQuestT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICheckIsTrackingCurrentQuest> Pack(FlatBufferBuilder builder, ICheckIsTrackingCurrentQuestT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckIsTrackingCurrentQuest(builder, _o.Type);
	}
}

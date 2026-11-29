using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompleteCertainFishingEntrust : IFlatbufferObject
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

	public int Id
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

	public int Count
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ICompleteCertainFishingEntrust GetRootAsICompleteCertainFishingEntrust(ByteBuffer _bb)
	{
		return GetRootAsICompleteCertainFishingEntrust(_bb, default);
	}

	public static ICompleteCertainFishingEntrust GetRootAsICompleteCertainFishingEntrust(ByteBuffer _bb, ICompleteCertainFishingEntrust obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompleteCertainFishingEntrust __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompleteCertainFishingEntrust> CreateICompleteCertainFishingEntrust(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int Id = 0, int Count = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCount(builder, Count);
		AddId(builder, Id);
		AddType(builder, Type);
		return EndICompleteCertainFishingEntrust(builder);
	}

	public static void StartICompleteCertainFishingEntrust(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddCount(FlatBufferBuilder builder, int count)
	{
		builder.AddInt(2, count, 0);
	}

	public static Offset<ICompleteCertainFishingEntrust> EndICompleteCertainFishingEntrust(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompleteCertainFishingEntrust>(builder.EndTable());
	}

	public ICompleteCertainFishingEntrustT UnPack()
	{
		ICompleteCertainFishingEntrustT completeCertainFishingEntrustT = new ICompleteCertainFishingEntrustT();
		UnPackTo(completeCertainFishingEntrustT);
		return completeCertainFishingEntrustT;
	}

	public void UnPackTo(ICompleteCertainFishingEntrustT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.Count = Count;
	}

	public static Offset<ICompleteCertainFishingEntrust> Pack(FlatBufferBuilder builder, ICompleteCertainFishingEntrustT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompleteCertainFishingEntrust(builder, _o.Type, _o.Id, _o.Count);
	}
}

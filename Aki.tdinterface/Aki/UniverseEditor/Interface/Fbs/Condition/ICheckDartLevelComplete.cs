using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckDartLevelComplete : IFlatbufferObject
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

	public bool IsCompleted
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

	public int LevelId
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

	public static ICheckDartLevelComplete GetRootAsICheckDartLevelComplete(ByteBuffer _bb)
	{
		return GetRootAsICheckDartLevelComplete(_bb, default);
	}

	public static ICheckDartLevelComplete GetRootAsICheckDartLevelComplete(ByteBuffer _bb, ICheckDartLevelComplete obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckDartLevelComplete __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckDartLevelComplete> CreateICheckDartLevelComplete(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool IsCompleted = false, int LevelId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLevelId(builder, LevelId);
		AddIsCompleted(builder, IsCompleted);
		AddType(builder, Type);
		return EndICheckDartLevelComplete(builder);
	}

	public static void StartICheckDartLevelComplete(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsCompleted(FlatBufferBuilder builder, bool isCompleted)
	{
		builder.AddBool(1, isCompleted, false);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(2, levelId, 0);
	}

	public static Offset<ICheckDartLevelComplete> EndICheckDartLevelComplete(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckDartLevelComplete>(builder.EndTable());
	}

	public ICheckDartLevelCompleteT UnPack()
	{
		ICheckDartLevelCompleteT checkDartLevelCompleteT = new ICheckDartLevelCompleteT();
		UnPackTo(checkDartLevelCompleteT);
		return checkDartLevelCompleteT;
	}

	public void UnPackTo(ICheckDartLevelCompleteT _o)
	{
		_o.Type = Type;
		_o.IsCompleted = IsCompleted;
		_o.LevelId = LevelId;
	}

	public static Offset<ICheckDartLevelComplete> Pack(FlatBufferBuilder builder, ICheckDartLevelCompleteT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckDartLevelComplete(builder, _o.Type, _o.IsCompleted, _o.LevelId);
	}
}

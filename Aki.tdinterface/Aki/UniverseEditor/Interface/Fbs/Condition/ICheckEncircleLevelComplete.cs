using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckEncircleLevelComplete : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EncircleLevelId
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

	public bool IsCompleted
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckEncircleLevelComplete GetRootAsICheckEncircleLevelComplete(ByteBuffer _bb)
	{
		return GetRootAsICheckEncircleLevelComplete(_bb, default);
	}

	public static ICheckEncircleLevelComplete GetRootAsICheckEncircleLevelComplete(ByteBuffer _bb, ICheckEncircleLevelComplete obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckEncircleLevelComplete __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckEncircleLevelComplete> CreateICheckEncircleLevelComplete(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, int EncircleLevelId = 0, bool IsCompleted = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEncircleLevelId(builder, EncircleLevelId);
		AddIsCompleted(builder, IsCompleted);
		AddType(builder, Type);
		return EndICheckEncircleLevelComplete(builder);
	}

	public static void StartICheckEncircleLevelComplete(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEncircleLevelId(FlatBufferBuilder builder, int encircleLevelId)
	{
		builder.AddInt(1, encircleLevelId, 0);
	}

	public static void AddIsCompleted(FlatBufferBuilder builder, bool isCompleted)
	{
		builder.AddBool(2, isCompleted, false);
	}

	public static Offset<ICheckEncircleLevelComplete> EndICheckEncircleLevelComplete(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckEncircleLevelComplete>(builder.EndTable());
	}

	public ICheckEncircleLevelCompleteT UnPack()
	{
		ICheckEncircleLevelCompleteT checkEncircleLevelCompleteT = new ICheckEncircleLevelCompleteT();
		UnPackTo(checkEncircleLevelCompleteT);
		return checkEncircleLevelCompleteT;
	}

	public void UnPackTo(ICheckEncircleLevelCompleteT _o)
	{
		_o.Type = Type;
		_o.EncircleLevelId = EncircleLevelId;
		_o.IsCompleted = IsCompleted;
	}

	public static Offset<ICheckEncircleLevelComplete> Pack(FlatBufferBuilder builder, ICheckEncircleLevelCompleteT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckEncircleLevelComplete(builder, _o.Type, _o.EncircleLevelId, _o.IsCompleted);
	}
}

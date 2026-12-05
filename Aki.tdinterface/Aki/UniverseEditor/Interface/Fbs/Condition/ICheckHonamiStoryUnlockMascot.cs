using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckHonamiStoryUnlockMascot : IFlatbufferObject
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

	public int MascotId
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

	public bool IsUnlocked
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

	public static ICheckHonamiStoryUnlockMascot GetRootAsICheckHonamiStoryUnlockMascot(ByteBuffer _bb)
	{
		return GetRootAsICheckHonamiStoryUnlockMascot(_bb, default);
	}

	public static ICheckHonamiStoryUnlockMascot GetRootAsICheckHonamiStoryUnlockMascot(ByteBuffer _bb, ICheckHonamiStoryUnlockMascot obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckHonamiStoryUnlockMascot __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckHonamiStoryUnlockMascot> CreateICheckHonamiStoryUnlockMascot(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int MascotId = 0, bool IsUnlocked = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMascotId(builder, MascotId);
		AddIsUnlocked(builder, IsUnlocked);
		AddType(builder, Type);
		return EndICheckHonamiStoryUnlockMascot(builder);
	}

	public static void StartICheckHonamiStoryUnlockMascot(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMascotId(FlatBufferBuilder builder, int mascotId)
	{
		builder.AddInt(1, mascotId, 0);
	}

	public static void AddIsUnlocked(FlatBufferBuilder builder, bool isUnlocked)
	{
		builder.AddBool(2, isUnlocked, false);
	}

	public static Offset<ICheckHonamiStoryUnlockMascot> EndICheckHonamiStoryUnlockMascot(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckHonamiStoryUnlockMascot>(builder.EndTable());
	}

	public ICheckHonamiStoryUnlockMascotT UnPack()
	{
		ICheckHonamiStoryUnlockMascotT checkHonamiStoryUnlockMascotT = new ICheckHonamiStoryUnlockMascotT();
		UnPackTo(checkHonamiStoryUnlockMascotT);
		return checkHonamiStoryUnlockMascotT;
	}

	public void UnPackTo(ICheckHonamiStoryUnlockMascotT _o)
	{
		_o.Type = Type;
		_o.MascotId = MascotId;
		_o.IsUnlocked = IsUnlocked;
	}

	public static Offset<ICheckHonamiStoryUnlockMascot> Pack(FlatBufferBuilder builder, ICheckHonamiStoryUnlockMascotT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckHonamiStoryUnlockMascot(builder, _o.Type, _o.MascotId, _o.IsUnlocked);
	}
}

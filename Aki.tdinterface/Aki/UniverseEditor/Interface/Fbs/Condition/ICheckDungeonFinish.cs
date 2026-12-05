using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckDungeonFinish : IFlatbufferObject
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

	public int DungeonId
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

	public bool IsFinished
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckDungeonFinish GetRootAsICheckDungeonFinish(ByteBuffer _bb)
	{
		return GetRootAsICheckDungeonFinish(_bb, default);
	}

	public static ICheckDungeonFinish GetRootAsICheckDungeonFinish(ByteBuffer _bb, ICheckDungeonFinish obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckDungeonFinish __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckDungeonFinish> CreateICheckDungeonFinish(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int DungeonId = 0, bool IsFinished = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDungeonId(builder, DungeonId);
		AddNullMask(builder, NullMask);
		AddIsFinished(builder, IsFinished);
		AddType(builder, Type);
		return EndICheckDungeonFinish(builder);
	}

	public static void StartICheckDungeonFinish(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(1, dungeonId, 0);
	}

	public static void AddIsFinished(FlatBufferBuilder builder, bool isFinished)
	{
		builder.AddBool(2, isFinished, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ICheckDungeonFinish> EndICheckDungeonFinish(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckDungeonFinish>(builder.EndTable());
	}

	public ICheckDungeonFinishT UnPack()
	{
		ICheckDungeonFinishT checkDungeonFinishT = new ICheckDungeonFinishT();
		UnPackTo(checkDungeonFinishT);
		return checkDungeonFinishT;
	}

	public void UnPackTo(ICheckDungeonFinishT _o)
	{
		_o.Type = Type;
		_o.DungeonId = DungeonId;
		_o.IsFinished = IsFinished;
		_o.NullMask = NullMask;
	}

	public static Offset<ICheckDungeonFinish> Pack(FlatBufferBuilder builder, ICheckDungeonFinishT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckDungeonFinish(builder, _o.Type, _o.DungeonId, _o.IsFinished, _o.NullMask);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct ILevelPlayAreaConflictSelector : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAreaConflictSelector Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAreaConflictSelector.Quest;
			}
			return (EAreaConflictSelector)__p.bb.Get(num + __p.bb_pos);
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

	public bool CheckEnterArea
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

	public static ILevelPlayAreaConflictSelector GetRootAsILevelPlayAreaConflictSelector(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayAreaConflictSelector(_bb, default);
	}

	public static ILevelPlayAreaConflictSelector GetRootAsILevelPlayAreaConflictSelector(ByteBuffer _bb, ILevelPlayAreaConflictSelector obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayAreaConflictSelector __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelPlayAreaConflictSelector> CreateILevelPlayAreaConflictSelector(FlatBufferBuilder builder, EAreaConflictSelector Type = EAreaConflictSelector.Quest, int Id = 0, bool CheckEnterArea = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddId(builder, Id);
		AddCheckEnterArea(builder, CheckEnterArea);
		AddType(builder, Type);
		return EndILevelPlayAreaConflictSelector(builder);
	}

	public static void StartILevelPlayAreaConflictSelector(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EAreaConflictSelector type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddCheckEnterArea(FlatBufferBuilder builder, bool checkEnterArea)
	{
		builder.AddBool(2, checkEnterArea, false);
	}

	public static Offset<ILevelPlayAreaConflictSelector> EndILevelPlayAreaConflictSelector(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayAreaConflictSelector>(builder.EndTable());
	}

	public ILevelPlayAreaConflictSelectorT UnPack()
	{
		ILevelPlayAreaConflictSelectorT levelPlayAreaConflictSelectorT = new ILevelPlayAreaConflictSelectorT();
		UnPackTo(levelPlayAreaConflictSelectorT);
		return levelPlayAreaConflictSelectorT;
	}

	public void UnPackTo(ILevelPlayAreaConflictSelectorT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.CheckEnterArea = CheckEnterArea;
	}

	public static Offset<ILevelPlayAreaConflictSelector> Pack(FlatBufferBuilder builder, ILevelPlayAreaConflictSelectorT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILevelPlayAreaConflictSelector(builder, _o.Type, _o.Id, _o.CheckEnterArea);
	}
}

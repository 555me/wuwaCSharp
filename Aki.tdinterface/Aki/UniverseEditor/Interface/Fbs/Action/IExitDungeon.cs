using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExitDungeon : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsNeedSecondaryConfirmation
	{
		get
		{
			int num = __p.__offset(4);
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
			int num = __p.__offset(6);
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

	public static IExitDungeon GetRootAsIExitDungeon(ByteBuffer _bb)
	{
		return GetRootAsIExitDungeon(_bb, default);
	}

	public static IExitDungeon GetRootAsIExitDungeon(ByteBuffer _bb, IExitDungeon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExitDungeon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IExitDungeon> CreateIExitDungeon(FlatBufferBuilder builder, bool IsNeedSecondaryConfirmation = false, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNullMask(builder, NullMask);
		AddIsNeedSecondaryConfirmation(builder, IsNeedSecondaryConfirmation);
		return EndIExitDungeon(builder);
	}

	public static void StartIExitDungeon(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIsNeedSecondaryConfirmation(FlatBufferBuilder builder, bool isNeedSecondaryConfirmation)
	{
		builder.AddBool(0, isNeedSecondaryConfirmation, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IExitDungeon> EndIExitDungeon(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExitDungeon>(builder.EndTable());
	}

	public IExitDungeonT UnPack()
	{
		IExitDungeonT exitDungeonT = new IExitDungeonT();
		UnPackTo(exitDungeonT);
		return exitDungeonT;
	}

	public void UnPackTo(IExitDungeonT _o)
	{
		_o.IsNeedSecondaryConfirmation = IsNeedSecondaryConfirmation;
		_o.NullMask = NullMask;
	}

	public static Offset<IExitDungeon> Pack(FlatBufferBuilder builder, IExitDungeonT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIExitDungeon(builder, _o.IsNeedSecondaryConfirmation, _o.NullMask);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrackQuestBranchBoardConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool EnableAnimation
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ITrackQuestBranchBoardConfig GetRootAsITrackQuestBranchBoardConfig(ByteBuffer _bb)
	{
		return GetRootAsITrackQuestBranchBoardConfig(_bb, default);
	}

	public static ITrackQuestBranchBoardConfig GetRootAsITrackQuestBranchBoardConfig(ByteBuffer _bb, ITrackQuestBranchBoardConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrackQuestBranchBoardConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrackQuestBranchBoardConfig> CreateITrackQuestBranchBoardConfig(FlatBufferBuilder builder, int Id = 0, bool EnableAnimation = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddEnableAnimation(builder, EnableAnimation);
		return EndITrackQuestBranchBoardConfig(builder);
	}

	public static void StartITrackQuestBranchBoardConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddEnableAnimation(FlatBufferBuilder builder, bool enableAnimation)
	{
		builder.AddBool(1, enableAnimation, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ITrackQuestBranchBoardConfig> EndITrackQuestBranchBoardConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrackQuestBranchBoardConfig>(builder.EndTable());
	}

	public ITrackQuestBranchBoardConfigT UnPack()
	{
		ITrackQuestBranchBoardConfigT trackQuestBranchBoardConfigT = new ITrackQuestBranchBoardConfigT();
		UnPackTo(trackQuestBranchBoardConfigT);
		return trackQuestBranchBoardConfigT;
	}

	public void UnPackTo(ITrackQuestBranchBoardConfigT _o)
	{
		_o.Id = Id;
		_o.EnableAnimation = EnableAnimation;
		_o.NullMask = NullMask;
	}

	public static Offset<ITrackQuestBranchBoardConfig> Pack(FlatBufferBuilder builder, ITrackQuestBranchBoardConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrackQuestBranchBoardConfig(builder, _o.Id, _o.EnableAnimation, _o.NullMask);
	}
}

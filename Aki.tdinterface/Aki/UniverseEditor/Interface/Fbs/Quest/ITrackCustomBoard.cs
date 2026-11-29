using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrackCustomBoard : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPhoneMessageBoardConfig? TrackPhoneMessageBoard
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPhoneMessageBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITrackQuestBranchBoardConfig? TrackQuestBranchBoard
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITrackQuestBranchBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISheriffAnomalyProgressBoardConfig? SheriffAnomalyProgressBoard
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISheriffAnomalyProgressBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISheriffReasoningBoardConfig? SheriffReasoningBoard
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISheriffReasoningBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISheriffMainBoardConfig? SheriffMainBoard
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ISheriffMainBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISheriffClueDetailBoardConfig? SheriffClueDetailBoard
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ISheriffClueDetailBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITrackReturnDungeon? TrackReturnDungeon
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ITrackReturnDungeon).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITrackHandBookBoardConfig? TrackHandBookBoard
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ITrackHandBookBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrackCustomBoard GetRootAsITrackCustomBoard(ByteBuffer _bb)
	{
		return GetRootAsITrackCustomBoard(_bb, default);
	}

	public static ITrackCustomBoard GetRootAsITrackCustomBoard(ByteBuffer _bb, ITrackCustomBoard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrackCustomBoard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrackCustomBoard> CreateITrackCustomBoard(FlatBufferBuilder builder, Offset<IPhoneMessageBoardConfig> TrackPhoneMessageBoardOffset = default(Offset<IPhoneMessageBoardConfig>), Offset<ITrackQuestBranchBoardConfig> TrackQuestBranchBoardOffset = default(Offset<ITrackQuestBranchBoardConfig>), Offset<ISheriffAnomalyProgressBoardConfig> SheriffAnomalyProgressBoardOffset = default(Offset<ISheriffAnomalyProgressBoardConfig>), Offset<ISheriffReasoningBoardConfig> SheriffReasoningBoardOffset = default(Offset<ISheriffReasoningBoardConfig>), Offset<ISheriffMainBoardConfig> SheriffMainBoardOffset = default(Offset<ISheriffMainBoardConfig>), Offset<ISheriffClueDetailBoardConfig> SheriffClueDetailBoardOffset = default(Offset<ISheriffClueDetailBoardConfig>), Offset<ITrackReturnDungeon> TrackReturnDungeonOffset = default(Offset<ITrackReturnDungeon>), Offset<ITrackHandBookBoardConfig> TrackHandBookBoardOffset = default(Offset<ITrackHandBookBoardConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddTrackHandBookBoard(builder, TrackHandBookBoardOffset);
		AddTrackReturnDungeon(builder, TrackReturnDungeonOffset);
		AddSheriffClueDetailBoard(builder, SheriffClueDetailBoardOffset);
		AddSheriffMainBoard(builder, SheriffMainBoardOffset);
		AddSheriffReasoningBoard(builder, SheriffReasoningBoardOffset);
		AddSheriffAnomalyProgressBoard(builder, SheriffAnomalyProgressBoardOffset);
		AddTrackQuestBranchBoard(builder, TrackQuestBranchBoardOffset);
		AddTrackPhoneMessageBoard(builder, TrackPhoneMessageBoardOffset);
		return EndITrackCustomBoard(builder);
	}

	public static void StartITrackCustomBoard(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddTrackPhoneMessageBoard(FlatBufferBuilder builder, Offset<IPhoneMessageBoardConfig> trackPhoneMessageBoardOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, trackPhoneMessageBoardOffset.Value, 0);
	}

	public static void AddTrackQuestBranchBoard(FlatBufferBuilder builder, Offset<ITrackQuestBranchBoardConfig> trackQuestBranchBoardOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, trackQuestBranchBoardOffset.Value, 0);
	}

	public static void AddSheriffAnomalyProgressBoard(FlatBufferBuilder builder, Offset<ISheriffAnomalyProgressBoardConfig> sheriffAnomalyProgressBoardOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, sheriffAnomalyProgressBoardOffset.Value, 0);
	}

	public static void AddSheriffReasoningBoard(FlatBufferBuilder builder, Offset<ISheriffReasoningBoardConfig> sheriffReasoningBoardOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, sheriffReasoningBoardOffset.Value, 0);
	}

	public static void AddSheriffMainBoard(FlatBufferBuilder builder, Offset<ISheriffMainBoardConfig> sheriffMainBoardOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, sheriffMainBoardOffset.Value, 0);
	}

	public static void AddSheriffClueDetailBoard(FlatBufferBuilder builder, Offset<ISheriffClueDetailBoardConfig> sheriffClueDetailBoardOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, sheriffClueDetailBoardOffset.Value, 0);
	}

	public static void AddTrackReturnDungeon(FlatBufferBuilder builder, Offset<ITrackReturnDungeon> trackReturnDungeonOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, trackReturnDungeonOffset.Value, 0);
	}

	public static void AddTrackHandBookBoard(FlatBufferBuilder builder, Offset<ITrackHandBookBoardConfig> trackHandBookBoardOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, trackHandBookBoardOffset.Value, 0);
	}

	public static Offset<ITrackCustomBoard> EndITrackCustomBoard(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrackCustomBoard>(builder.EndTable());
	}

	public ITrackCustomBoardT UnPack()
	{
		ITrackCustomBoardT trackCustomBoardT = new ITrackCustomBoardT();
		UnPackTo(trackCustomBoardT);
		return trackCustomBoardT;
	}

	public void UnPackTo(ITrackCustomBoardT _o)
	{
		_o.TrackPhoneMessageBoard = (TrackPhoneMessageBoard.HasValue ? TrackPhoneMessageBoard.Value.UnPack() : null);
		_o.TrackQuestBranchBoard = (TrackQuestBranchBoard.HasValue ? TrackQuestBranchBoard.Value.UnPack() : null);
		_o.SheriffAnomalyProgressBoard = (SheriffAnomalyProgressBoard.HasValue ? SheriffAnomalyProgressBoard.Value.UnPack() : null);
		_o.SheriffReasoningBoard = (SheriffReasoningBoard.HasValue ? SheriffReasoningBoard.Value.UnPack() : null);
		_o.SheriffMainBoard = (SheriffMainBoard.HasValue ? SheriffMainBoard.Value.UnPack() : null);
		_o.SheriffClueDetailBoard = (SheriffClueDetailBoard.HasValue ? SheriffClueDetailBoard.Value.UnPack() : null);
		_o.TrackReturnDungeon = (TrackReturnDungeon.HasValue ? TrackReturnDungeon.Value.UnPack() : null);
		_o.TrackHandBookBoard = (TrackHandBookBoard.HasValue ? TrackHandBookBoard.Value.UnPack() : null);
	}

	public static Offset<ITrackCustomBoard> Pack(FlatBufferBuilder builder, ITrackCustomBoardT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPhoneMessageBoardConfig> trackPhoneMessageBoardOffset = ((_o.TrackPhoneMessageBoard == null) ? default(Offset<IPhoneMessageBoardConfig>) : IPhoneMessageBoardConfig.Pack(builder, _o.TrackPhoneMessageBoard));
		Offset<ITrackQuestBranchBoardConfig> trackQuestBranchBoardOffset = ((_o.TrackQuestBranchBoard == null) ? default(Offset<ITrackQuestBranchBoardConfig>) : ITrackQuestBranchBoardConfig.Pack(builder, _o.TrackQuestBranchBoard));
		Offset<ISheriffAnomalyProgressBoardConfig> sheriffAnomalyProgressBoardOffset = ((_o.SheriffAnomalyProgressBoard == null) ? default(Offset<ISheriffAnomalyProgressBoardConfig>) : ISheriffAnomalyProgressBoardConfig.Pack(builder, _o.SheriffAnomalyProgressBoard));
		Offset<ISheriffReasoningBoardConfig> sheriffReasoningBoardOffset = ((_o.SheriffReasoningBoard == null) ? default(Offset<ISheriffReasoningBoardConfig>) : ISheriffReasoningBoardConfig.Pack(builder, _o.SheriffReasoningBoard));
		Offset<ISheriffMainBoardConfig> sheriffMainBoardOffset = ((_o.SheriffMainBoard == null) ? default(Offset<ISheriffMainBoardConfig>) : ISheriffMainBoardConfig.Pack(builder, _o.SheriffMainBoard));
		Offset<ISheriffClueDetailBoardConfig> sheriffClueDetailBoardOffset = ((_o.SheriffClueDetailBoard == null) ? default(Offset<ISheriffClueDetailBoardConfig>) : ISheriffClueDetailBoardConfig.Pack(builder, _o.SheriffClueDetailBoard));
		Offset<ITrackReturnDungeon> trackReturnDungeonOffset = ((_o.TrackReturnDungeon == null) ? default(Offset<ITrackReturnDungeon>) : ITrackReturnDungeon.Pack(builder, _o.TrackReturnDungeon));
		Offset<ITrackHandBookBoardConfig> trackHandBookBoardOffset = ((_o.TrackHandBookBoard == null) ? default(Offset<ITrackHandBookBoardConfig>) : ITrackHandBookBoardConfig.Pack(builder, _o.TrackHandBookBoard));
		return CreateITrackCustomBoard(builder, trackPhoneMessageBoardOffset, trackQuestBranchBoardOffset, sheriffAnomalyProgressBoardOffset, sheriffReasoningBoardOffset, sheriffMainBoardOffset, sheriffClueDetailBoardOffset, trackReturnDungeonOffset, trackHandBookBoardOffset);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrackCustomBoardOnBtLogicNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IFastReturnMapPos? FastReturnMapPos
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IFastReturnMapPos).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISheriffAnomalyProgressBoardConfig? SheriffAnomalyProgressBoard
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISheriffAnomalyProgressBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISheriffMainBoardConfig? SheriffMainBoard
	{
		get
		{
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISheriffClueDetailBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrackCustomBoardOnBtLogicNode GetRootAsITrackCustomBoardOnBtLogicNode(ByteBuffer _bb)
	{
		return GetRootAsITrackCustomBoardOnBtLogicNode(_bb, default);
	}

	public static ITrackCustomBoardOnBtLogicNode GetRootAsITrackCustomBoardOnBtLogicNode(ByteBuffer _bb, ITrackCustomBoardOnBtLogicNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrackCustomBoardOnBtLogicNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrackCustomBoardOnBtLogicNode> CreateITrackCustomBoardOnBtLogicNode(FlatBufferBuilder builder, Offset<IFastReturnMapPos> FastReturnMapPosOffset = default(Offset<IFastReturnMapPos>), Offset<ISheriffAnomalyProgressBoardConfig> SheriffAnomalyProgressBoardOffset = default(Offset<ISheriffAnomalyProgressBoardConfig>), Offset<ISheriffMainBoardConfig> SheriffMainBoardOffset = default(Offset<ISheriffMainBoardConfig>), Offset<ISheriffClueDetailBoardConfig> SheriffClueDetailBoardOffset = default(Offset<ISheriffClueDetailBoardConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSheriffClueDetailBoard(builder, SheriffClueDetailBoardOffset);
		AddSheriffMainBoard(builder, SheriffMainBoardOffset);
		AddSheriffAnomalyProgressBoard(builder, SheriffAnomalyProgressBoardOffset);
		AddFastReturnMapPos(builder, FastReturnMapPosOffset);
		return EndITrackCustomBoardOnBtLogicNode(builder);
	}

	public static void StartITrackCustomBoardOnBtLogicNode(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddFastReturnMapPos(FlatBufferBuilder builder, Offset<IFastReturnMapPos> fastReturnMapPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, fastReturnMapPosOffset.Value, 0);
	}

	public static void AddSheriffAnomalyProgressBoard(FlatBufferBuilder builder, Offset<ISheriffAnomalyProgressBoardConfig> sheriffAnomalyProgressBoardOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, sheriffAnomalyProgressBoardOffset.Value, 0);
	}

	public static void AddSheriffMainBoard(FlatBufferBuilder builder, Offset<ISheriffMainBoardConfig> sheriffMainBoardOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, sheriffMainBoardOffset.Value, 0);
	}

	public static void AddSheriffClueDetailBoard(FlatBufferBuilder builder, Offset<ISheriffClueDetailBoardConfig> sheriffClueDetailBoardOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, sheriffClueDetailBoardOffset.Value, 0);
	}

	public static Offset<ITrackCustomBoardOnBtLogicNode> EndITrackCustomBoardOnBtLogicNode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrackCustomBoardOnBtLogicNode>(builder.EndTable());
	}

	public ITrackCustomBoardOnBtLogicNodeT UnPack()
	{
		ITrackCustomBoardOnBtLogicNodeT trackCustomBoardOnBtLogicNodeT = new ITrackCustomBoardOnBtLogicNodeT();
		UnPackTo(trackCustomBoardOnBtLogicNodeT);
		return trackCustomBoardOnBtLogicNodeT;
	}

	public void UnPackTo(ITrackCustomBoardOnBtLogicNodeT _o)
	{
		_o.FastReturnMapPos = (FastReturnMapPos.HasValue ? FastReturnMapPos.Value.UnPack() : null);
		_o.SheriffAnomalyProgressBoard = (SheriffAnomalyProgressBoard.HasValue ? SheriffAnomalyProgressBoard.Value.UnPack() : null);
		_o.SheriffMainBoard = (SheriffMainBoard.HasValue ? SheriffMainBoard.Value.UnPack() : null);
		_o.SheriffClueDetailBoard = (SheriffClueDetailBoard.HasValue ? SheriffClueDetailBoard.Value.UnPack() : null);
	}

	public static Offset<ITrackCustomBoardOnBtLogicNode> Pack(FlatBufferBuilder builder, ITrackCustomBoardOnBtLogicNodeT _o)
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
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFastReturnMapPos> fastReturnMapPosOffset = ((_o.FastReturnMapPos == null) ? default(Offset<IFastReturnMapPos>) : IFastReturnMapPos.Pack(builder, _o.FastReturnMapPos));
		Offset<ISheriffAnomalyProgressBoardConfig> sheriffAnomalyProgressBoardOffset = ((_o.SheriffAnomalyProgressBoard == null) ? default(Offset<ISheriffAnomalyProgressBoardConfig>) : ISheriffAnomalyProgressBoardConfig.Pack(builder, _o.SheriffAnomalyProgressBoard));
		Offset<ISheriffMainBoardConfig> sheriffMainBoardOffset = ((_o.SheriffMainBoard == null) ? default(Offset<ISheriffMainBoardConfig>) : ISheriffMainBoardConfig.Pack(builder, _o.SheriffMainBoard));
		Offset<ISheriffClueDetailBoardConfig> sheriffClueDetailBoardOffset = ((_o.SheriffClueDetailBoard == null) ? default(Offset<ISheriffClueDetailBoardConfig>) : ISheriffClueDetailBoardConfig.Pack(builder, _o.SheriffClueDetailBoard));
		return CreateITrackCustomBoardOnBtLogicNode(builder, fastReturnMapPosOffset, sheriffAnomalyProgressBoardOffset, sheriffMainBoardOffset, sheriffClueDetailBoardOffset);
	}
}

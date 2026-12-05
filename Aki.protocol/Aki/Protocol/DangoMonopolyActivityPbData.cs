using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoMonopolyActivityPbData : IMessage<DangoMonopolyActivityPbData>, IMessage, IEquatable<DangoMonopolyActivityPbData>, IDeepCloneable<DangoMonopolyActivityPbData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BoardIdFieldNumber = 1;

	private int boardId_;

	public const int GridIdFieldNumber = 2;

	private int gridId_;

	public const int RewardedGridIdFieldNumber = 3;

	private int rewardedGridId_;

	public const int RewardedBoardIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_rewardedBoardIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> rewardedBoardIds_ = new RepeatedField<int>();

	public const int TaskDatasFieldNumber = 5;

	private static readonly FieldCodec<DangoMonopolyTaskData> _repeated_taskDatas_codec = FieldCodec.ForMessage<DangoMonopolyTaskData>(42u, DangoMonopolyTaskData.Parser);

	private readonly RepeatedField<DangoMonopolyTaskData> taskDatas_ = new RepeatedField<DangoMonopolyTaskData>();

	public const int TaskRefreshTimeFieldNumber = 6;

	private static readonly Codec<int, long> _map_taskRefreshTime_codec = new Codec<int, long>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt64(16u, 0L), 50u);

	private readonly MapField<int, long> taskRefreshTime_ = new MapField<int, long>();

	public const int BoardUnlockTimeFieldNumber = 7;

	private long boardUnlockTime_;

	public const int BoardRecordsFieldNumber = 8;

	private static readonly Codec<int, DangoMonopolyBoardRecordPb> _map_boardRecords_codec = new Codec<int, DangoMonopolyBoardRecordPb>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<DangoMonopolyBoardRecordPb>(18u, DangoMonopolyBoardRecordPb.Parser), 66u);

	private readonly MapField<int, DangoMonopolyBoardRecordPb> boardRecords_ = new MapField<int, DangoMonopolyBoardRecordPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BoardId
	{
		get
		{
			return boardId_;
		}
		set
		{
			boardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GridId
	{
		get
		{
			return gridId_;
		}
		set
		{
			gridId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardedGridId
	{
		get
		{
			return rewardedGridId_;
		}
		set
		{
			rewardedGridId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardedBoardIds => rewardedBoardIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DangoMonopolyTaskData> TaskDatas => taskDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, long> TaskRefreshTime => taskRefreshTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BoardUnlockTime
	{
		get
		{
			return boardUnlockTime_;
		}
		set
		{
			boardUnlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, DangoMonopolyBoardRecordPb> BoardRecords => boardRecords_;

	public static DangoMonopolyActivityPbData Create()
	{
		return new DangoMonopolyActivityPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyActivityPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyActivityPbData(DangoMonopolyActivityPbData other)
		: this()
	{
		boardId_ = other.boardId_;
		gridId_ = other.gridId_;
		rewardedGridId_ = other.rewardedGridId_;
		rewardedBoardIds_ = other.rewardedBoardIds_.Clone();
		taskDatas_ = other.taskDatas_.Clone();
		taskRefreshTime_ = other.taskRefreshTime_.Clone();
		boardUnlockTime_ = other.boardUnlockTime_;
		boardRecords_ = other.boardRecords_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyActivityPbData Clone()
	{
		return new DangoMonopolyActivityPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoMonopolyActivityPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoMonopolyActivityPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BoardId != other.BoardId)
		{
			return false;
		}
		if (GridId != other.GridId)
		{
			return false;
		}
		if (RewardedGridId != other.RewardedGridId)
		{
			return false;
		}
		if (!rewardedBoardIds_.Equals(other.rewardedBoardIds_))
		{
			return false;
		}
		if (!taskDatas_.Equals(other.taskDatas_))
		{
			return false;
		}
		if (!TaskRefreshTime.Equals(other.TaskRefreshTime))
		{
			return false;
		}
		if (BoardUnlockTime != other.BoardUnlockTime)
		{
			return false;
		}
		if (!BoardRecords.Equals(other.BoardRecords))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BoardId != 0)
		{
			num ^= BoardId.GetHashCode();
		}
		if (GridId != 0)
		{
			num ^= GridId.GetHashCode();
		}
		if (RewardedGridId != 0)
		{
			num ^= RewardedGridId.GetHashCode();
		}
		num ^= ((object)rewardedBoardIds_).GetHashCode();
		num ^= ((object)taskDatas_).GetHashCode();
		num ^= ((object)TaskRefreshTime).GetHashCode();
		if (BoardUnlockTime != 0L)
		{
			num ^= BoardUnlockTime.GetHashCode();
		}
		num ^= ((object)BoardRecords).GetHashCode();
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (BoardId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BoardId);
		}
		if (GridId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(GridId);
		}
		if (RewardedGridId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RewardedGridId);
		}
		rewardedBoardIds_.WriteTo(ref output, _repeated_rewardedBoardIds_codec);
		taskDatas_.WriteTo(ref output, _repeated_taskDatas_codec);
		taskRefreshTime_.WriteTo(ref output, _map_taskRefreshTime_codec);
		if (BoardUnlockTime != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(BoardUnlockTime);
		}
		boardRecords_.WriteTo(ref output, _map_boardRecords_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BoardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoardId);
		}
		if (GridId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridId);
		}
		if (RewardedGridId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardedGridId);
		}
		num += rewardedBoardIds_.CalculateSize(_repeated_rewardedBoardIds_codec);
		num += taskDatas_.CalculateSize(_repeated_taskDatas_codec);
		num += taskRefreshTime_.CalculateSize(_map_taskRefreshTime_codec);
		if (BoardUnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BoardUnlockTime);
		}
		num += boardRecords_.CalculateSize(_map_boardRecords_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoMonopolyActivityPbData other)
	{
		if (other != null)
		{
			if (other.BoardId != 0)
			{
				BoardId = other.BoardId;
			}
			if (other.GridId != 0)
			{
				GridId = other.GridId;
			}
			if (other.RewardedGridId != 0)
			{
				RewardedGridId = other.RewardedGridId;
			}
			rewardedBoardIds_.Add((IEnumerable<int>)other.rewardedBoardIds_);
			taskDatas_.Add((IEnumerable<DangoMonopolyTaskData>)other.taskDatas_);
			taskRefreshTime_.MergeFrom((IDictionary<int, long>)other.taskRefreshTime_);
			if (other.BoardUnlockTime != 0L)
			{
				BoardUnlockTime = other.BoardUnlockTime;
			}
			boardRecords_.MergeFrom((IDictionary<int, DangoMonopolyBoardRecordPb>)other.boardRecords_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				BoardId = input.ReadInt32();
				break;
			case 16u:
				GridId = input.ReadInt32();
				break;
			case 24u:
				RewardedGridId = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				rewardedBoardIds_.AddEntriesFrom(ref input, _repeated_rewardedBoardIds_codec);
				break;
			case 42u:
				taskDatas_.AddEntriesFrom(ref input, _repeated_taskDatas_codec);
				break;
			case 50u:
				taskRefreshTime_.AddEntriesFrom(ref input, _map_taskRefreshTime_codec);
				break;
			case 56u:
				BoardUnlockTime = input.ReadInt64();
				break;
			case 66u:
				boardRecords_.AddEntriesFrom(ref input, _map_boardRecords_codec);
				break;
			}
		}
	}
}

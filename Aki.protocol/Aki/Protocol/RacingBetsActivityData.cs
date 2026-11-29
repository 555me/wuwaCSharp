using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsActivityData : IMessage<RacingBetsActivityData>, IMessage, IEquatable<RacingBetsActivityData>, IDeepCloneable<RacingBetsActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int ActivityStarAndEndTimeFieldNumber = 2;

	private RacingBetsTimeTuple activityStarAndEndTime_;

	public const int MatchInfosFieldNumber = 3;

	private static readonly FieldCodec<RacingBetsGroupMatchesInfo> _repeated_matchInfos_codec = FieldCodec.ForMessage<RacingBetsGroupMatchesInfo>(26u, RacingBetsGroupMatchesInfo.Parser);

	private readonly RepeatedField<RacingBetsGroupMatchesInfo> matchInfos_ = new RepeatedField<RacingBetsGroupMatchesInfo>();

	public const int PlayerInfoFieldNumber = 4;

	private RacingBetPlayerInfo playerInfo_;

	public const int TaskDatasFieldNumber = 5;

	private static readonly FieldCodec<ConditionTaskData> _repeated_taskDatas_codec = FieldCodec.ForMessage<ConditionTaskData>(42u, ConditionTaskData.Parser);

	private readonly RepeatedField<ConditionTaskData> taskDatas_ = new RepeatedField<ConditionTaskData>();

	public const int RankListUpdateTimeFieldNumber = 6;

	private static readonly FieldCodec<long> _repeated_rankListUpdateTime_codec = FieldCodec.ForInt64(50u);

	private readonly RepeatedField<long> rankListUpdateTime_ = new RepeatedField<long>();

	public const int CloseSettleMenuLegMatchListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_closeSettleMenuLegMatchList_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> closeSettleMenuLegMatchList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsTimeTuple ActivityStarAndEndTime
	{
		get
		{
			return activityStarAndEndTime_;
		}
		set
		{
			activityStarAndEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RacingBetsGroupMatchesInfo> MatchInfos => matchInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetPlayerInfo PlayerInfo
	{
		get
		{
			return playerInfo_;
		}
		set
		{
			playerInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTaskData> TaskDatas => taskDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> RankListUpdateTime => rankListUpdateTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CloseSettleMenuLegMatchList => closeSettleMenuLegMatchList_;

	public static RacingBetsActivityData Create()
	{
		return new RacingBetsActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsActivityData(RacingBetsActivityData other)
		: this()
	{
		activityId_ = other.activityId_;
		activityStarAndEndTime_ = ((other.activityStarAndEndTime_ != null) ? other.activityStarAndEndTime_.Clone() : null);
		matchInfos_ = other.matchInfos_.Clone();
		playerInfo_ = ((other.playerInfo_ != null) ? other.playerInfo_.Clone() : null);
		taskDatas_ = other.taskDatas_.Clone();
		rankListUpdateTime_ = other.rankListUpdateTime_.Clone();
		closeSettleMenuLegMatchList_ = other.closeSettleMenuLegMatchList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsActivityData Clone()
	{
		return new RacingBetsActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!object.Equals(ActivityStarAndEndTime, other.ActivityStarAndEndTime))
		{
			return false;
		}
		if (!matchInfos_.Equals(other.matchInfos_))
		{
			return false;
		}
		if (!object.Equals(PlayerInfo, other.PlayerInfo))
		{
			return false;
		}
		if (!taskDatas_.Equals(other.taskDatas_))
		{
			return false;
		}
		if (!rankListUpdateTime_.Equals(other.rankListUpdateTime_))
		{
			return false;
		}
		if (!closeSettleMenuLegMatchList_.Equals(other.closeSettleMenuLegMatchList_))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (activityStarAndEndTime_ != null)
		{
			num ^= ActivityStarAndEndTime.GetHashCode();
		}
		num ^= ((object)matchInfos_).GetHashCode();
		if (playerInfo_ != null)
		{
			num ^= PlayerInfo.GetHashCode();
		}
		num ^= ((object)taskDatas_).GetHashCode();
		num ^= ((object)rankListUpdateTime_).GetHashCode();
		num ^= ((object)closeSettleMenuLegMatchList_).GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ActivityId);
		}
		if (activityStarAndEndTime_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)ActivityStarAndEndTime);
		}
		matchInfos_.WriteTo(ref output, _repeated_matchInfos_codec);
		if (playerInfo_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)PlayerInfo);
		}
		taskDatas_.WriteTo(ref output, _repeated_taskDatas_codec);
		rankListUpdateTime_.WriteTo(ref output, _repeated_rankListUpdateTime_codec);
		closeSettleMenuLegMatchList_.WriteTo(ref output, _repeated_closeSettleMenuLegMatchList_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (activityStarAndEndTime_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivityStarAndEndTime);
		}
		num += matchInfos_.CalculateSize(_repeated_matchInfos_codec);
		if (playerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayerInfo);
		}
		num += taskDatas_.CalculateSize(_repeated_taskDatas_codec);
		num += rankListUpdateTime_.CalculateSize(_repeated_rankListUpdateTime_codec);
		num += closeSettleMenuLegMatchList_.CalculateSize(_repeated_closeSettleMenuLegMatchList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsActivityData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ActivityId != 0)
		{
			ActivityId = other.ActivityId;
		}
		if (other.activityStarAndEndTime_ != null)
		{
			if (activityStarAndEndTime_ == null)
			{
				ActivityStarAndEndTime = new RacingBetsTimeTuple();
			}
			ActivityStarAndEndTime.MergeFrom(other.ActivityStarAndEndTime);
		}
		matchInfos_.Add((IEnumerable<RacingBetsGroupMatchesInfo>)other.matchInfos_);
		if (other.playerInfo_ != null)
		{
			if (playerInfo_ == null)
			{
				PlayerInfo = new RacingBetPlayerInfo();
			}
			PlayerInfo.MergeFrom(other.PlayerInfo);
		}
		taskDatas_.Add((IEnumerable<ConditionTaskData>)other.taskDatas_);
		rankListUpdateTime_.Add((IEnumerable<long>)other.rankListUpdateTime_);
		closeSettleMenuLegMatchList_.Add((IEnumerable<int>)other.closeSettleMenuLegMatchList_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				ActivityId = input.ReadInt32();
				break;
			case 18u:
				if (activityStarAndEndTime_ == null)
				{
					ActivityStarAndEndTime = new RacingBetsTimeTuple();
				}
				input.ReadMessage((IMessage)(object)ActivityStarAndEndTime);
				break;
			case 26u:
				matchInfos_.AddEntriesFrom(ref input, _repeated_matchInfos_codec);
				break;
			case 34u:
				if (playerInfo_ == null)
				{
					PlayerInfo = new RacingBetPlayerInfo();
				}
				input.ReadMessage((IMessage)(object)PlayerInfo);
				break;
			case 42u:
				taskDatas_.AddEntriesFrom(ref input, _repeated_taskDatas_codec);
				break;
			case 48u:
			case 50u:
				rankListUpdateTime_.AddEntriesFrom(ref input, _repeated_rankListUpdateTime_codec);
				break;
			case 56u:
			case 58u:
				closeSettleMenuLegMatchList_.AddEntriesFrom(ref input, _repeated_closeSettleMenuLegMatchList_codec);
				break;
			}
		}
	}
}

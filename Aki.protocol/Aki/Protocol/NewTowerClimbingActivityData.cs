using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewTowerClimbingActivityData : IMessage<NewTowerClimbingActivityData>, IMessage, IEquatable<NewTowerClimbingActivityData>, IDeepCloneable<NewTowerClimbingActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CycleIdFieldNumber = 1;

	private int cycleId_;

	public const int RecordsFieldNumber = 2;

	private static readonly FieldCodec<NewTowerClimbingLevelRecord> _repeated_records_codec = FieldCodec.ForMessage<NewTowerClimbingLevelRecord>(18u, NewTowerClimbingLevelRecord.Parser);

	private readonly RepeatedField<NewTowerClimbingLevelRecord> records_ = new RepeatedField<NewTowerClimbingLevelRecord>();

	public const int ScoreTasksFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_scoreTasks_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> scoreTasks_ = new RepeatedField<int>();

	public const int ActivityTasksFieldNumber = 4;

	private static readonly FieldCodec<ActivityTask> _repeated_activityTasks_codec = FieldCodec.ForMessage<ActivityTask>(34u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> activityTasks_ = new RepeatedField<ActivityTask>();

	public const int CycleBeginTimeFieldNumber = 5;

	private long cycleBeginTime_;

	public const int CycleCloseTimeFieldNumber = 6;

	private long cycleCloseTime_;

	public const int SeasonIdFieldNumber = 7;

	private int seasonId_;

	public const int SeasonBeginTimeFieldNumber = 8;

	private long seasonBeginTime_;

	public const int SeasonCloseTimeFieldNumber = 9;

	private long seasonCloseTime_;

	public const int SeasonTasksFieldNumber = 10;

	private static readonly FieldCodec<ActivityTask> _repeated_seasonTasks_codec = FieldCodec.ForMessage<ActivityTask>(82u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> seasonTasks_ = new RepeatedField<ActivityTask>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CycleId
	{
		get
		{
			return cycleId_;
		}
		set
		{
			cycleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NewTowerClimbingLevelRecord> Records => records_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ScoreTasks => scoreTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> ActivityTasks => activityTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CycleBeginTime
	{
		get
		{
			return cycleBeginTime_;
		}
		set
		{
			cycleBeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CycleCloseTime
	{
		get
		{
			return cycleCloseTime_;
		}
		set
		{
			cycleCloseTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SeasonId
	{
		get
		{
			return seasonId_;
		}
		set
		{
			seasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SeasonBeginTime
	{
		get
		{
			return seasonBeginTime_;
		}
		set
		{
			seasonBeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SeasonCloseTime
	{
		get
		{
			return seasonCloseTime_;
		}
		set
		{
			seasonCloseTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> SeasonTasks => seasonTasks_;

	public static NewTowerClimbingActivityData Create()
	{
		return new NewTowerClimbingActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerClimbingActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerClimbingActivityData(NewTowerClimbingActivityData other)
		: this()
	{
		cycleId_ = other.cycleId_;
		records_ = other.records_.Clone();
		scoreTasks_ = other.scoreTasks_.Clone();
		activityTasks_ = other.activityTasks_.Clone();
		cycleBeginTime_ = other.cycleBeginTime_;
		cycleCloseTime_ = other.cycleCloseTime_;
		seasonId_ = other.seasonId_;
		seasonBeginTime_ = other.seasonBeginTime_;
		seasonCloseTime_ = other.seasonCloseTime_;
		seasonTasks_ = other.seasonTasks_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerClimbingActivityData Clone()
	{
		return new NewTowerClimbingActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTowerClimbingActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTowerClimbingActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CycleId != other.CycleId)
		{
			return false;
		}
		if (!records_.Equals(other.records_))
		{
			return false;
		}
		if (!scoreTasks_.Equals(other.scoreTasks_))
		{
			return false;
		}
		if (!activityTasks_.Equals(other.activityTasks_))
		{
			return false;
		}
		if (CycleBeginTime != other.CycleBeginTime)
		{
			return false;
		}
		if (CycleCloseTime != other.CycleCloseTime)
		{
			return false;
		}
		if (SeasonId != other.SeasonId)
		{
			return false;
		}
		if (SeasonBeginTime != other.SeasonBeginTime)
		{
			return false;
		}
		if (SeasonCloseTime != other.SeasonCloseTime)
		{
			return false;
		}
		if (!seasonTasks_.Equals(other.seasonTasks_))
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
		if (CycleId != 0)
		{
			num ^= CycleId.GetHashCode();
		}
		num ^= ((object)records_).GetHashCode();
		num ^= ((object)scoreTasks_).GetHashCode();
		num ^= ((object)activityTasks_).GetHashCode();
		if (CycleBeginTime != 0L)
		{
			num ^= CycleBeginTime.GetHashCode();
		}
		if (CycleCloseTime != 0L)
		{
			num ^= CycleCloseTime.GetHashCode();
		}
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (SeasonBeginTime != 0L)
		{
			num ^= SeasonBeginTime.GetHashCode();
		}
		if (SeasonCloseTime != 0L)
		{
			num ^= SeasonCloseTime.GetHashCode();
		}
		num ^= ((object)seasonTasks_).GetHashCode();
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
		if (CycleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CycleId);
		}
		records_.WriteTo(ref output, _repeated_records_codec);
		scoreTasks_.WriteTo(ref output, _repeated_scoreTasks_codec);
		activityTasks_.WriteTo(ref output, _repeated_activityTasks_codec);
		if (CycleBeginTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(CycleBeginTime);
		}
		if (CycleCloseTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(CycleCloseTime);
		}
		if (SeasonId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(SeasonId);
		}
		if (SeasonBeginTime != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(SeasonBeginTime);
		}
		if (SeasonCloseTime != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(SeasonCloseTime);
		}
		seasonTasks_.WriteTo(ref output, _repeated_seasonTasks_codec);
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
		if (CycleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CycleId);
		}
		num += records_.CalculateSize(_repeated_records_codec);
		num += scoreTasks_.CalculateSize(_repeated_scoreTasks_codec);
		num += activityTasks_.CalculateSize(_repeated_activityTasks_codec);
		if (CycleBeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CycleBeginTime);
		}
		if (CycleCloseTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CycleCloseTime);
		}
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (SeasonBeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SeasonBeginTime);
		}
		if (SeasonCloseTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SeasonCloseTime);
		}
		num += seasonTasks_.CalculateSize(_repeated_seasonTasks_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTowerClimbingActivityData other)
	{
		if (other != null)
		{
			if (other.CycleId != 0)
			{
				CycleId = other.CycleId;
			}
			records_.Add((IEnumerable<NewTowerClimbingLevelRecord>)other.records_);
			scoreTasks_.Add((IEnumerable<int>)other.scoreTasks_);
			activityTasks_.Add((IEnumerable<ActivityTask>)other.activityTasks_);
			if (other.CycleBeginTime != 0L)
			{
				CycleBeginTime = other.CycleBeginTime;
			}
			if (other.CycleCloseTime != 0L)
			{
				CycleCloseTime = other.CycleCloseTime;
			}
			if (other.SeasonId != 0)
			{
				SeasonId = other.SeasonId;
			}
			if (other.SeasonBeginTime != 0L)
			{
				SeasonBeginTime = other.SeasonBeginTime;
			}
			if (other.SeasonCloseTime != 0L)
			{
				SeasonCloseTime = other.SeasonCloseTime;
			}
			seasonTasks_.Add((IEnumerable<ActivityTask>)other.seasonTasks_);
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
				CycleId = input.ReadInt32();
				break;
			case 18u:
				records_.AddEntriesFrom(ref input, _repeated_records_codec);
				break;
			case 24u:
			case 26u:
				scoreTasks_.AddEntriesFrom(ref input, _repeated_scoreTasks_codec);
				break;
			case 34u:
				activityTasks_.AddEntriesFrom(ref input, _repeated_activityTasks_codec);
				break;
			case 40u:
				CycleBeginTime = input.ReadInt64();
				break;
			case 48u:
				CycleCloseTime = input.ReadInt64();
				break;
			case 56u:
				SeasonId = input.ReadInt32();
				break;
			case 64u:
				SeasonBeginTime = input.ReadInt64();
				break;
			case 72u:
				SeasonCloseTime = input.ReadInt64();
				break;
			case 82u:
				seasonTasks_.AddEntriesFrom(ref input, _repeated_seasonTasks_codec);
				break;
			}
		}
	}
}

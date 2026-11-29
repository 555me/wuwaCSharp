using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CircumFluenceData : IMessage<CircumFluenceData>, IMessage, IEquatable<CircumFluenceData>, IDeepCloneable<CircumFluenceData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityTasksFieldNumber = 1;

	private static readonly FieldCodec<ActivityTask> _repeated_activityTasks_codec = FieldCodec.ForMessage<ActivityTask>(10u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> activityTasks_ = new RepeatedField<ActivityTask>();

	public const int SignRewardsFieldNumber = 2;

	private static readonly FieldCodec<ActivityTask> _repeated_signRewards_codec = FieldCodec.ForMessage<ActivityTask>(18u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> signRewards_ = new RepeatedField<ActivityTask>();

	public const int ScoreRewardsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_scoreRewards_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> scoreRewards_ = new RepeatedField<int>();

	public const int NowRoundOpenFieldNumber = 5;

	private bool nowRoundOpen_;

	public const int EndTimeFieldNumber = 6;

	private long endTime_;

	public const int NextRefreshTimeFieldNumber = 7;

	private long nextRefreshTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> ActivityTasks => activityTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> SignRewards => signRewards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ScoreRewards => scoreRewards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NowRoundOpen
	{
		get
		{
			return nowRoundOpen_;
		}
		set
		{
			nowRoundOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NextRefreshTime
	{
		get
		{
			return nextRefreshTime_;
		}
		set
		{
			nextRefreshTime_ = value;
		}
	}

	public static CircumFluenceData Create()
	{
		return new CircumFluenceData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CircumFluenceData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CircumFluenceData(CircumFluenceData other)
		: this()
	{
		activityTasks_ = other.activityTasks_.Clone();
		signRewards_ = other.signRewards_.Clone();
		scoreRewards_ = other.scoreRewards_.Clone();
		nowRoundOpen_ = other.nowRoundOpen_;
		endTime_ = other.endTime_;
		nextRefreshTime_ = other.nextRefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CircumFluenceData Clone()
	{
		return new CircumFluenceData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CircumFluenceData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CircumFluenceData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!activityTasks_.Equals(other.activityTasks_))
		{
			return false;
		}
		if (!signRewards_.Equals(other.signRewards_))
		{
			return false;
		}
		if (!scoreRewards_.Equals(other.scoreRewards_))
		{
			return false;
		}
		if (NowRoundOpen != other.NowRoundOpen)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (NextRefreshTime != other.NextRefreshTime)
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
		num ^= ((object)activityTasks_).GetHashCode();
		num ^= ((object)signRewards_).GetHashCode();
		num ^= ((object)scoreRewards_).GetHashCode();
		if (NowRoundOpen)
		{
			num ^= NowRoundOpen.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (NextRefreshTime != 0L)
		{
			num ^= NextRefreshTime.GetHashCode();
		}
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
		activityTasks_.WriteTo(ref output, _repeated_activityTasks_codec);
		signRewards_.WriteTo(ref output, _repeated_signRewards_codec);
		scoreRewards_.WriteTo(ref output, _repeated_scoreRewards_codec);
		if (NowRoundOpen)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(NowRoundOpen);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(EndTime);
		}
		if (NextRefreshTime != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(NextRefreshTime);
		}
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
		num += activityTasks_.CalculateSize(_repeated_activityTasks_codec);
		num += signRewards_.CalculateSize(_repeated_signRewards_codec);
		num += scoreRewards_.CalculateSize(_repeated_scoreRewards_codec);
		if (NowRoundOpen)
		{
			num += 2;
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (NextRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextRefreshTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CircumFluenceData other)
	{
		if (other != null)
		{
			activityTasks_.Add((IEnumerable<ActivityTask>)other.activityTasks_);
			signRewards_.Add((IEnumerable<ActivityTask>)other.signRewards_);
			scoreRewards_.Add((IEnumerable<int>)other.scoreRewards_);
			if (other.NowRoundOpen)
			{
				NowRoundOpen = other.NowRoundOpen;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			if (other.NextRefreshTime != 0L)
			{
				NextRefreshTime = other.NextRefreshTime;
			}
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
			case 10u:
				activityTasks_.AddEntriesFrom(ref input, _repeated_activityTasks_codec);
				break;
			case 18u:
				signRewards_.AddEntriesFrom(ref input, _repeated_signRewards_codec);
				break;
			case 24u:
			case 26u:
				scoreRewards_.AddEntriesFrom(ref input, _repeated_scoreRewards_codec);
				break;
			case 40u:
				NowRoundOpen = input.ReadBool();
				break;
			case 48u:
				EndTime = input.ReadInt64();
				break;
			case 56u:
				NextRefreshTime = input.ReadInt64();
				break;
			}
		}
	}
}

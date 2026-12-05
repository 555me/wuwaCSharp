using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LivenessInfo : IMessage<LivenessInfo>, IMessage, IEquatable<LivenessInfo>, IDeepCloneable<LivenessInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LivenessCountFieldNumber = 1;

	private int livenessCount_;

	public const int RewardedLivenessFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_rewardedLiveness_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> rewardedLiveness_ = new RepeatedField<int>();

	public const int TasksFieldNumber = 3;

	private static readonly FieldCodec<LivenessTask> _repeated_tasks_codec = FieldCodec.ForMessage<LivenessTask>(26u, LivenessTask.Parser);

	private readonly RepeatedField<LivenessTask> tasks_ = new RepeatedField<LivenessTask>();

	public const int DayEndFieldNumber = 4;

	private long dayEnd_;

	public const int AreaIdFieldNumber = 5;

	private int areaId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LivenessCount
	{
		get
		{
			return livenessCount_;
		}
		set
		{
			livenessCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardedLiveness => rewardedLiveness_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LivenessTask> Tasks => tasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DayEnd
	{
		get
		{
			return dayEnd_;
		}
		set
		{
			dayEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AreaId
	{
		get
		{
			return areaId_;
		}
		set
		{
			areaId_ = value;
		}
	}

	public static LivenessInfo Create()
	{
		return new LivenessInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LivenessInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LivenessInfo(LivenessInfo other)
		: this()
	{
		livenessCount_ = other.livenessCount_;
		rewardedLiveness_ = other.rewardedLiveness_.Clone();
		tasks_ = other.tasks_.Clone();
		dayEnd_ = other.dayEnd_;
		areaId_ = other.areaId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LivenessInfo Clone()
	{
		return new LivenessInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LivenessInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LivenessInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LivenessCount != other.LivenessCount)
		{
			return false;
		}
		if (!rewardedLiveness_.Equals(other.rewardedLiveness_))
		{
			return false;
		}
		if (!tasks_.Equals(other.tasks_))
		{
			return false;
		}
		if (DayEnd != other.DayEnd)
		{
			return false;
		}
		if (AreaId != other.AreaId)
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
		if (LivenessCount != 0)
		{
			num ^= LivenessCount.GetHashCode();
		}
		num ^= ((object)rewardedLiveness_).GetHashCode();
		num ^= ((object)tasks_).GetHashCode();
		if (DayEnd != 0L)
		{
			num ^= DayEnd.GetHashCode();
		}
		if (AreaId != 0)
		{
			num ^= AreaId.GetHashCode();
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
		if (LivenessCount != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LivenessCount);
		}
		rewardedLiveness_.WriteTo(ref output, _repeated_rewardedLiveness_codec);
		tasks_.WriteTo(ref output, _repeated_tasks_codec);
		if (DayEnd != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(DayEnd);
		}
		if (AreaId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(AreaId);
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
		if (LivenessCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LivenessCount);
		}
		num += rewardedLiveness_.CalculateSize(_repeated_rewardedLiveness_codec);
		num += tasks_.CalculateSize(_repeated_tasks_codec);
		if (DayEnd != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DayEnd);
		}
		if (AreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AreaId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LivenessInfo other)
	{
		if (other != null)
		{
			if (other.LivenessCount != 0)
			{
				LivenessCount = other.LivenessCount;
			}
			rewardedLiveness_.Add((IEnumerable<int>)other.rewardedLiveness_);
			tasks_.Add((IEnumerable<LivenessTask>)other.tasks_);
			if (other.DayEnd != 0L)
			{
				DayEnd = other.DayEnd;
			}
			if (other.AreaId != 0)
			{
				AreaId = other.AreaId;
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
			case 8u:
				LivenessCount = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				rewardedLiveness_.AddEntriesFrom(ref input, _repeated_rewardedLiveness_codec);
				break;
			case 26u:
				tasks_.AddEntriesFrom(ref input, _repeated_tasks_codec);
				break;
			case 32u:
				DayEnd = input.ReadInt64();
				break;
			case 40u:
				AreaId = input.ReadInt32();
				break;
			}
		}
	}
}

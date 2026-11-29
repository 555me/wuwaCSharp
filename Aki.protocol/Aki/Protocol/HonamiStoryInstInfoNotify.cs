using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStoryInstInfoNotify)]
public sealed class HonamiStoryInstInfoNotify : IMessage<HonamiStoryInstInfoNotify>, IMessage, IEquatable<HonamiStoryInstInfoNotify>, IDeepCloneable<HonamiStoryInstInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HonamiStoryBagInfosFieldNumber = 13;

	private static readonly FieldCodec<HonamiStoryBagInfo> _repeated_honamiStoryBagInfos_codec = FieldCodec.ForMessage<HonamiStoryBagInfo>(106u, HonamiStoryBagInfo.Parser);

	private readonly RepeatedField<HonamiStoryBagInfo> honamiStoryBagInfos_ = new RepeatedField<HonamiStoryBagInfo>();

	public const int HonamiStoryAreaIdFieldNumber = 15;

	private int honamiStoryAreaId_;

	public const int DangerLevelIdFieldNumber = 7;

	private int dangerLevelId_;

	public const int PollutionLevelFieldNumber = 8;

	private int pollutionLevel_;

	public const int PollutionStartTimeFieldNumber = 4;

	private long pollutionStartTime_;

	public const int ActivityIdFieldNumber = 2;

	private int activityId_;

	public const int PollutionGroupFieldNumber = 12;

	private int pollutionGroup_;

	public const int CanSafeLeaveFieldNumber = 9;

	private bool canSafeLeave_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HonamiStoryBagInfo> HonamiStoryBagInfos => honamiStoryBagInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HonamiStoryAreaId
	{
		get
		{
			return honamiStoryAreaId_;
		}
		set
		{
			honamiStoryAreaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DangerLevelId
	{
		get
		{
			return dangerLevelId_;
		}
		set
		{
			dangerLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PollutionLevel
	{
		get
		{
			return pollutionLevel_;
		}
		set
		{
			pollutionLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PollutionStartTime
	{
		get
		{
			return pollutionStartTime_;
		}
		set
		{
			pollutionStartTime_ = value;
		}
	}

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
	public int PollutionGroup
	{
		get
		{
			return pollutionGroup_;
		}
		set
		{
			pollutionGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanSafeLeave
	{
		get
		{
			return canSafeLeave_;
		}
		set
		{
			canSafeLeave_ = value;
		}
	}

	public static HonamiStoryInstInfoNotify Create()
	{
		return new HonamiStoryInstInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryInstInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryInstInfoNotify(HonamiStoryInstInfoNotify other)
		: this()
	{
		honamiStoryBagInfos_ = other.honamiStoryBagInfos_.Clone();
		honamiStoryAreaId_ = other.honamiStoryAreaId_;
		dangerLevelId_ = other.dangerLevelId_;
		pollutionLevel_ = other.pollutionLevel_;
		pollutionStartTime_ = other.pollutionStartTime_;
		activityId_ = other.activityId_;
		pollutionGroup_ = other.pollutionGroup_;
		canSafeLeave_ = other.canSafeLeave_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryInstInfoNotify Clone()
	{
		return new HonamiStoryInstInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryInstInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryInstInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!honamiStoryBagInfos_.Equals(other.honamiStoryBagInfos_))
		{
			return false;
		}
		if (HonamiStoryAreaId != other.HonamiStoryAreaId)
		{
			return false;
		}
		if (DangerLevelId != other.DangerLevelId)
		{
			return false;
		}
		if (PollutionLevel != other.PollutionLevel)
		{
			return false;
		}
		if (PollutionStartTime != other.PollutionStartTime)
		{
			return false;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (PollutionGroup != other.PollutionGroup)
		{
			return false;
		}
		if (CanSafeLeave != other.CanSafeLeave)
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
		num ^= ((object)honamiStoryBagInfos_).GetHashCode();
		if (HonamiStoryAreaId != 0)
		{
			num ^= HonamiStoryAreaId.GetHashCode();
		}
		if (DangerLevelId != 0)
		{
			num ^= DangerLevelId.GetHashCode();
		}
		if (PollutionLevel != 0)
		{
			num ^= PollutionLevel.GetHashCode();
		}
		if (PollutionStartTime != 0L)
		{
			num ^= PollutionStartTime.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (PollutionGroup != 0)
		{
			num ^= PollutionGroup.GetHashCode();
		}
		if (CanSafeLeave)
		{
			num ^= CanSafeLeave.GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ActivityId);
		}
		if (PollutionStartTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(PollutionStartTime);
		}
		if (DangerLevelId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(DangerLevelId);
		}
		if (PollutionLevel != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(PollutionLevel);
		}
		if (CanSafeLeave)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(CanSafeLeave);
		}
		if (PollutionGroup != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(PollutionGroup);
		}
		honamiStoryBagInfos_.WriteTo(ref output, _repeated_honamiStoryBagInfos_codec);
		if (HonamiStoryAreaId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(HonamiStoryAreaId);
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
		num += honamiStoryBagInfos_.CalculateSize(_repeated_honamiStoryBagInfos_codec);
		if (HonamiStoryAreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HonamiStoryAreaId);
		}
		if (DangerLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DangerLevelId);
		}
		if (PollutionLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PollutionLevel);
		}
		if (PollutionStartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PollutionStartTime);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (PollutionGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PollutionGroup);
		}
		if (CanSafeLeave)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryInstInfoNotify other)
	{
		if (other != null)
		{
			honamiStoryBagInfos_.Add((IEnumerable<HonamiStoryBagInfo>)other.honamiStoryBagInfos_);
			if (other.HonamiStoryAreaId != 0)
			{
				HonamiStoryAreaId = other.HonamiStoryAreaId;
			}
			if (other.DangerLevelId != 0)
			{
				DangerLevelId = other.DangerLevelId;
			}
			if (other.PollutionLevel != 0)
			{
				PollutionLevel = other.PollutionLevel;
			}
			if (other.PollutionStartTime != 0L)
			{
				PollutionStartTime = other.PollutionStartTime;
			}
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.PollutionGroup != 0)
			{
				PollutionGroup = other.PollutionGroup;
			}
			if (other.CanSafeLeave)
			{
				CanSafeLeave = other.CanSafeLeave;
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
			case 16u:
				ActivityId = input.ReadInt32();
				break;
			case 32u:
				PollutionStartTime = input.ReadInt64();
				break;
			case 56u:
				DangerLevelId = input.ReadInt32();
				break;
			case 64u:
				PollutionLevel = input.ReadInt32();
				break;
			case 72u:
				CanSafeLeave = input.ReadBool();
				break;
			case 96u:
				PollutionGroup = input.ReadInt32();
				break;
			case 106u:
				honamiStoryBagInfos_.AddEntriesFrom(ref input, _repeated_honamiStoryBagInfos_codec);
				break;
			case 120u:
				HonamiStoryAreaId = input.ReadInt32();
				break;
			}
		}
	}
}

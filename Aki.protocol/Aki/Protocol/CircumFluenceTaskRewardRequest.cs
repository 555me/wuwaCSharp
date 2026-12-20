using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CircumFluenceTaskRewardRequest)]
public sealed class CircumFluenceTaskRewardRequest : IMessage<CircumFluenceTaskRewardRequest>, IMessage, IEquatable<CircumFluenceTaskRewardRequest>, IDeepCloneable<CircumFluenceTaskRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RewardTypeFieldNumber = 14;

	private CircumFluenceRewardType rewardType_;

	public const int IdsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_ids_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> ids_ = new RepeatedField<int>();

	public const int ActivityIdFieldNumber = 15;

	private int activityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CircumFluenceRewardType RewardType
	{
		get
		{
			return rewardType_;
		}
		set
		{
			rewardType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Ids => ids_;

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

	public static CircumFluenceTaskRewardRequest Create()
	{
		return new CircumFluenceTaskRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CircumFluenceTaskRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CircumFluenceTaskRewardRequest(CircumFluenceTaskRewardRequest other)
		: this()
	{
		rewardType_ = other.rewardType_;
		ids_ = other.ids_.Clone();
		activityId_ = other.activityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CircumFluenceTaskRewardRequest Clone()
	{
		return new CircumFluenceTaskRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CircumFluenceTaskRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CircumFluenceTaskRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RewardType != other.RewardType)
		{
			return false;
		}
		if (!ids_.Equals(other.ids_))
		{
			return false;
		}
		if (ActivityId != other.ActivityId)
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
		if (RewardType != CircumFluenceRewardType.TaskReward)
		{
			num ^= RewardType.GetHashCode();
		}
		num ^= ((object)ids_).GetHashCode();
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		ids_.WriteTo(ref output, _repeated_ids_codec);
		if (RewardType != CircumFluenceRewardType.TaskReward)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)RewardType);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(ActivityId);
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
		if (RewardType != CircumFluenceRewardType.TaskReward)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RewardType);
		}
		num += ids_.CalculateSize(_repeated_ids_codec);
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CircumFluenceTaskRewardRequest other)
	{
		if (other != null)
		{
			if (other.RewardType != CircumFluenceRewardType.TaskReward)
			{
				RewardType = other.RewardType;
			}
			ids_.Add((IEnumerable<int>)other.ids_);
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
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
			case 96u:
			case 98u:
				ids_.AddEntriesFrom(ref input, _repeated_ids_codec);
				break;
			case 112u:
				RewardType = (CircumFluenceRewardType)input.ReadEnum();
				break;
			case 120u:
				ActivityId = input.ReadInt32();
				break;
			}
		}
	}
}

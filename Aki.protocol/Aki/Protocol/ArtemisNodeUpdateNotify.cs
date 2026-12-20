using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ArtemisNodeUpdateNotify)]
public sealed class ArtemisNodeUpdateNotify : IMessage<ArtemisNodeUpdateNotify>, IMessage, IEquatable<ArtemisNodeUpdateNotify>, IDeepCloneable<ArtemisNodeUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 13;

	private int activityId_;

	public const int UnlockIndexFieldNumber = 12;

	private int unlockIndex_;

	public const int RewardedIndexFieldNumber = 15;

	private int rewardedIndex_;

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
	public int UnlockIndex
	{
		get
		{
			return unlockIndex_;
		}
		set
		{
			unlockIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardedIndex
	{
		get
		{
			return rewardedIndex_;
		}
		set
		{
			rewardedIndex_ = value;
		}
	}

	public static ArtemisNodeUpdateNotify Create()
	{
		return new ArtemisNodeUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ArtemisNodeUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ArtemisNodeUpdateNotify(ArtemisNodeUpdateNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		unlockIndex_ = other.unlockIndex_;
		rewardedIndex_ = other.rewardedIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ArtemisNodeUpdateNotify Clone()
	{
		return new ArtemisNodeUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ArtemisNodeUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ArtemisNodeUpdateNotify other)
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
		if (UnlockIndex != other.UnlockIndex)
		{
			return false;
		}
		if (RewardedIndex != other.RewardedIndex)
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
		if (UnlockIndex != 0)
		{
			num ^= UnlockIndex.GetHashCode();
		}
		if (RewardedIndex != 0)
		{
			num ^= RewardedIndex.GetHashCode();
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
		if (UnlockIndex != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(UnlockIndex);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(ActivityId);
		}
		if (RewardedIndex != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(RewardedIndex);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (UnlockIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockIndex);
		}
		if (RewardedIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardedIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ArtemisNodeUpdateNotify other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.UnlockIndex != 0)
			{
				UnlockIndex = other.UnlockIndex;
			}
			if (other.RewardedIndex != 0)
			{
				RewardedIndex = other.RewardedIndex;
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
				UnlockIndex = input.ReadInt32();
				break;
			case 104u:
				ActivityId = input.ReadInt32();
				break;
			case 120u:
				RewardedIndex = input.ReadInt32();
				break;
			}
		}
	}
}

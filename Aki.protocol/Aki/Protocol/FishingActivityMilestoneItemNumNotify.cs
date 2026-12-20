using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FishingActivityMilestoneItemNumNotify)]
public sealed class FishingActivityMilestoneItemNumNotify : IMessage<FishingActivityMilestoneItemNumNotify>, IMessage, IEquatable<FishingActivityMilestoneItemNumNotify>, IDeepCloneable<FishingActivityMilestoneItemNumNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MilestoneItemNumFieldNumber = 11;

	private int milestoneItemNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MilestoneItemNum
	{
		get
		{
			return milestoneItemNum_;
		}
		set
		{
			milestoneItemNum_ = value;
		}
	}

	public static FishingActivityMilestoneItemNumNotify Create()
	{
		return new FishingActivityMilestoneItemNumNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingActivityMilestoneItemNumNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingActivityMilestoneItemNumNotify(FishingActivityMilestoneItemNumNotify other)
		: this()
	{
		milestoneItemNum_ = other.milestoneItemNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingActivityMilestoneItemNumNotify Clone()
	{
		return new FishingActivityMilestoneItemNumNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingActivityMilestoneItemNumNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingActivityMilestoneItemNumNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MilestoneItemNum != other.MilestoneItemNum)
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
		if (MilestoneItemNum != 0)
		{
			num ^= MilestoneItemNum.GetHashCode();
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
		if (MilestoneItemNum != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(MilestoneItemNum);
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
		if (MilestoneItemNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MilestoneItemNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingActivityMilestoneItemNumNotify other)
	{
		if (other != null)
		{
			if (other.MilestoneItemNum != 0)
			{
				MilestoneItemNum = other.MilestoneItemNum;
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
			if (num != 88)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				MilestoneItemNum = input.ReadInt32();
			}
		}
	}
}

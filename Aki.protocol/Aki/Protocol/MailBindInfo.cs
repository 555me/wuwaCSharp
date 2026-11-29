using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MailBindInfo : IMessage<MailBindInfo>, IMessage, IEquatable<MailBindInfo>, IDeepCloneable<MailBindInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsBindFieldNumber = 1;

	private bool isBind_;

	public const int IsRewardFieldNumber = 2;

	private bool isReward_;

	public const int CloseTimeFieldNumber = 3;

	private long closeTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsBind
	{
		get
		{
			return isBind_;
		}
		set
		{
			isBind_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsReward
	{
		get
		{
			return isReward_;
		}
		set
		{
			isReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CloseTime
	{
		get
		{
			return closeTime_;
		}
		set
		{
			closeTime_ = value;
		}
	}

	public static MailBindInfo Create()
	{
		return new MailBindInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailBindInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailBindInfo(MailBindInfo other)
		: this()
	{
		isBind_ = other.isBind_;
		isReward_ = other.isReward_;
		closeTime_ = other.closeTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailBindInfo Clone()
	{
		return new MailBindInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MailBindInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MailBindInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsBind != other.IsBind)
		{
			return false;
		}
		if (IsReward != other.IsReward)
		{
			return false;
		}
		if (CloseTime != other.CloseTime)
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
		if (IsBind)
		{
			num ^= IsBind.GetHashCode();
		}
		if (IsReward)
		{
			num ^= IsReward.GetHashCode();
		}
		if (CloseTime != 0L)
		{
			num ^= CloseTime.GetHashCode();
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
		if (IsBind)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsBind);
		}
		if (IsReward)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsReward);
		}
		if (CloseTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(CloseTime);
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
		if (IsBind)
		{
			num += 2;
		}
		if (IsReward)
		{
			num += 2;
		}
		if (CloseTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CloseTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MailBindInfo other)
	{
		if (other != null)
		{
			if (other.IsBind)
			{
				IsBind = other.IsBind;
			}
			if (other.IsReward)
			{
				IsReward = other.IsReward;
			}
			if (other.CloseTime != 0L)
			{
				CloseTime = other.CloseTime;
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
				IsBind = input.ReadBool();
				break;
			case 16u:
				IsReward = input.ReadBool();
				break;
			case 24u:
				CloseTime = input.ReadInt64();
				break;
			}
		}
	}
}

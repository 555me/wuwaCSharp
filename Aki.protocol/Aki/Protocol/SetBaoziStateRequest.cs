using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SetBaoziStateRequest)]
public sealed class SetBaoziStateRequest : IMessage<SetBaoziStateRequest>, IMessage, IEquatable<SetBaoziStateRequest>, IDeepCloneable<SetBaoziStateRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FanEntityIdFieldNumber = 3;

	private long fanEntityId_;

	public const int BaoziEntityIdFieldNumber = 10;

	private long baoziEntityId_;

	public const int IsActiveFieldNumber = 14;

	private int isActive_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FanEntityId
	{
		get
		{
			return fanEntityId_;
		}
		set
		{
			fanEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BaoziEntityId
	{
		get
		{
			return baoziEntityId_;
		}
		set
		{
			baoziEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IsActive
	{
		get
		{
			return isActive_;
		}
		set
		{
			isActive_ = value;
		}
	}

	public static SetBaoziStateRequest Create()
	{
		return new SetBaoziStateRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SetBaoziStateRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SetBaoziStateRequest(SetBaoziStateRequest other)
		: this()
	{
		fanEntityId_ = other.fanEntityId_;
		baoziEntityId_ = other.baoziEntityId_;
		isActive_ = other.isActive_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SetBaoziStateRequest Clone()
	{
		return new SetBaoziStateRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SetBaoziStateRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SetBaoziStateRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FanEntityId != other.FanEntityId)
		{
			return false;
		}
		if (BaoziEntityId != other.BaoziEntityId)
		{
			return false;
		}
		if (IsActive != other.IsActive)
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
		if (FanEntityId != 0L)
		{
			num ^= FanEntityId.GetHashCode();
		}
		if (BaoziEntityId != 0L)
		{
			num ^= BaoziEntityId.GetHashCode();
		}
		if (IsActive != 0)
		{
			num ^= IsActive.GetHashCode();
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
		if (FanEntityId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(FanEntityId);
		}
		if (BaoziEntityId != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(BaoziEntityId);
		}
		if (IsActive != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(IsActive);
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
		if (FanEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FanEntityId);
		}
		if (BaoziEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BaoziEntityId);
		}
		if (IsActive != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IsActive);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SetBaoziStateRequest other)
	{
		if (other != null)
		{
			if (other.FanEntityId != 0L)
			{
				FanEntityId = other.FanEntityId;
			}
			if (other.BaoziEntityId != 0L)
			{
				BaoziEntityId = other.BaoziEntityId;
			}
			if (other.IsActive != 0)
			{
				IsActive = other.IsActive;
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
			case 24u:
				FanEntityId = input.ReadInt64();
				break;
			case 80u:
				BaoziEntityId = input.ReadInt64();
				break;
			case 112u:
				IsActive = input.ReadInt32();
				break;
			}
		}
	}
}

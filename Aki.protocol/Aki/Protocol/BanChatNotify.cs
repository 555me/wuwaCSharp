using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BanChatNotify)]
public sealed class BanChatNotify : IMessage<BanChatNotify>, IMessage, IEquatable<BanChatNotify>, IDeepCloneable<BanChatNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BanEndTimeFieldNumber = 3;

	private long banEndTime_;

	public const int BanChatTypeFieldNumber = 15;

	private BanChatType banChatType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BanEndTime
	{
		get
		{
			return banEndTime_;
		}
		set
		{
			banEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BanChatType BanChatType
	{
		get
		{
			return banChatType_;
		}
		set
		{
			banChatType_ = value;
		}
	}

	public static BanChatNotify Create()
	{
		return new BanChatNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BanChatNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BanChatNotify(BanChatNotify other)
		: this()
	{
		banEndTime_ = other.banEndTime_;
		banChatType_ = other.banChatType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BanChatNotify Clone()
	{
		return new BanChatNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BanChatNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BanChatNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BanEndTime != other.BanEndTime)
		{
			return false;
		}
		if (BanChatType != other.BanChatType)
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
		if (BanEndTime != 0L)
		{
			num ^= BanEndTime.GetHashCode();
		}
		if (BanChatType != BanChatType.None)
		{
			num ^= BanChatType.GetHashCode();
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
		if (BanEndTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(BanEndTime);
		}
		if (BanChatType != BanChatType.None)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)BanChatType);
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
		if (BanEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BanEndTime);
		}
		if (BanChatType != BanChatType.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BanChatType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BanChatNotify other)
	{
		if (other != null)
		{
			if (other.BanEndTime != 0L)
			{
				BanEndTime = other.BanEndTime;
			}
			if (other.BanChatType != BanChatType.None)
			{
				BanChatType = other.BanChatType;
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
				BanEndTime = input.ReadInt64();
				break;
			case 120u:
				BanChatType = (BanChatType)input.ReadEnum();
				break;
			}
		}
	}
}

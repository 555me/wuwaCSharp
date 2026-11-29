using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BanItemUseNotify)]
public sealed class BanItemUseNotify : IMessage<BanItemUseNotify>, IMessage, IEquatable<BanItemUseNotify>, IDeepCloneable<BanItemUseNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BanEndTimeFieldNumber = 11;

	private long banEndTime_;

	public const int BanItemUseTypeFieldNumber = 14;

	private BanItemUseType banItemUseType_;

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
	public BanItemUseType BanItemUseType
	{
		get
		{
			return banItemUseType_;
		}
		set
		{
			banItemUseType_ = value;
		}
	}

	public static BanItemUseNotify Create()
	{
		return new BanItemUseNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BanItemUseNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BanItemUseNotify(BanItemUseNotify other)
		: this()
	{
		banEndTime_ = other.banEndTime_;
		banItemUseType_ = other.banItemUseType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BanItemUseNotify Clone()
	{
		return new BanItemUseNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BanItemUseNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BanItemUseNotify other)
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
		if (BanItemUseType != other.BanItemUseType)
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
		if (BanItemUseType != BanItemUseType.BanItemUseNone)
		{
			num ^= BanItemUseType.GetHashCode();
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
			output.WriteRawTag((byte)88);
			output.WriteInt64(BanEndTime);
		}
		if (BanItemUseType != BanItemUseType.BanItemUseNone)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)BanItemUseType);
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
		if (BanItemUseType != BanItemUseType.BanItemUseNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BanItemUseType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BanItemUseNotify other)
	{
		if (other != null)
		{
			if (other.BanEndTime != 0L)
			{
				BanEndTime = other.BanEndTime;
			}
			if (other.BanItemUseType != BanItemUseType.BanItemUseNone)
			{
				BanItemUseType = other.BanItemUseType;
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
			case 88u:
				BanEndTime = input.ReadInt64();
				break;
			case 112u:
				BanItemUseType = (BanItemUseType)input.ReadEnum();
				break;
			}
		}
	}
}

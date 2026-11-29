using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewLinkScoreWindowNotify)]
public sealed class NewLinkScoreWindowNotify : IMessage<NewLinkScoreWindowNotify>, IMessage, IEquatable<NewLinkScoreWindowNotify>, IDeepCloneable<NewLinkScoreWindowNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LinkIdFieldNumber = 14;

	private int linkId_;

	public const int EntityIdFieldNumber = 10;

	private long entityId_;

	public const int RemainTimeFieldNumber = 6;

	private long remainTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LinkId
	{
		get
		{
			return linkId_;
		}
		set
		{
			linkId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RemainTime
	{
		get
		{
			return remainTime_;
		}
		set
		{
			remainTime_ = value;
		}
	}

	public static NewLinkScoreWindowNotify Create()
	{
		return new NewLinkScoreWindowNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewLinkScoreWindowNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewLinkScoreWindowNotify(NewLinkScoreWindowNotify other)
		: this()
	{
		linkId_ = other.linkId_;
		entityId_ = other.entityId_;
		remainTime_ = other.remainTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewLinkScoreWindowNotify Clone()
	{
		return new NewLinkScoreWindowNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewLinkScoreWindowNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewLinkScoreWindowNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LinkId != other.LinkId)
		{
			return false;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (RemainTime != other.RemainTime)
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
		if (LinkId != 0)
		{
			num ^= LinkId.GetHashCode();
		}
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (RemainTime != 0L)
		{
			num ^= RemainTime.GetHashCode();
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
		if (RemainTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(RemainTime);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(EntityId);
		}
		if (LinkId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(LinkId);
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
		if (LinkId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LinkId);
		}
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (RemainTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RemainTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewLinkScoreWindowNotify other)
	{
		if (other != null)
		{
			if (other.LinkId != 0)
			{
				LinkId = other.LinkId;
			}
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.RemainTime != 0L)
			{
				RemainTime = other.RemainTime;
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
			case 48u:
				RemainTime = input.ReadInt64();
				break;
			case 80u:
				EntityId = input.ReadInt64();
				break;
			case 112u:
				LinkId = input.ReadInt32();
				break;
			}
		}
	}
}

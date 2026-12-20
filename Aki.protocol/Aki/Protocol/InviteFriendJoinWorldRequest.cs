using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InviteFriendJoinWorldRequest)]
public sealed class InviteFriendJoinWorldRequest : IMessage<InviteFriendJoinWorldRequest>, IMessage, IEquatable<InviteFriendJoinWorldRequest>, IDeepCloneable<InviteFriendJoinWorldRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InviteeIdFieldNumber = 4;

	private int inviteeId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InviteeId
	{
		get
		{
			return inviteeId_;
		}
		set
		{
			inviteeId_ = value;
		}
	}

	public static InviteFriendJoinWorldRequest Create()
	{
		return new InviteFriendJoinWorldRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InviteFriendJoinWorldRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InviteFriendJoinWorldRequest(InviteFriendJoinWorldRequest other)
		: this()
	{
		inviteeId_ = other.inviteeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InviteFriendJoinWorldRequest Clone()
	{
		return new InviteFriendJoinWorldRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InviteFriendJoinWorldRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InviteFriendJoinWorldRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InviteeId != other.InviteeId)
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
		if (InviteeId != 0)
		{
			num ^= InviteeId.GetHashCode();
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
		if (InviteeId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(InviteeId);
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
		if (InviteeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InviteeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InviteFriendJoinWorldRequest other)
	{
		if (other != null)
		{
			if (other.InviteeId != 0)
			{
				InviteeId = other.InviteeId;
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
			if (num != 32)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				InviteeId = input.ReadInt32();
			}
		}
	}
}

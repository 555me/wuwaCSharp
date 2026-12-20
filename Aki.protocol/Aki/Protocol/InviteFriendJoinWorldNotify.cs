using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InviteFriendJoinWorldNotify)]
public sealed class InviteFriendJoinWorldNotify : IMessage<InviteFriendJoinWorldNotify>, IMessage, IEquatable<InviteFriendJoinWorldNotify>, IDeepCloneable<InviteFriendJoinWorldNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HostIdFieldNumber = 11;

	private int hostId_;

	public const int InviterIdFieldNumber = 15;

	private int inviterId_;

	public const int InviterNameFieldNumber = 14;

	private string inviterName_ = "";

	public const int InviterLevelFieldNumber = 6;

	private int inviterLevel_;

	public const int InviterHeadIdFieldNumber = 9;

	private int inviterHeadId_;

	public const int InviterHeadFrameIdFieldNumber = 5;

	private int inviterHeadFrameId_;

	public const int ExpireTimestampFieldNumber = 2;

	private long expireTimestamp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HostId
	{
		get
		{
			return hostId_;
		}
		set
		{
			hostId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InviterId
	{
		get
		{
			return inviterId_;
		}
		set
		{
			inviterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string InviterName
	{
		get
		{
			return inviterName_;
		}
		set
		{
			inviterName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InviterLevel
	{
		get
		{
			return inviterLevel_;
		}
		set
		{
			inviterLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InviterHeadId
	{
		get
		{
			return inviterHeadId_;
		}
		set
		{
			inviterHeadId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InviterHeadFrameId
	{
		get
		{
			return inviterHeadFrameId_;
		}
		set
		{
			inviterHeadFrameId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ExpireTimestamp
	{
		get
		{
			return expireTimestamp_;
		}
		set
		{
			expireTimestamp_ = value;
		}
	}

	public static InviteFriendJoinWorldNotify Create()
	{
		return new InviteFriendJoinWorldNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InviteFriendJoinWorldNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InviteFriendJoinWorldNotify(InviteFriendJoinWorldNotify other)
		: this()
	{
		hostId_ = other.hostId_;
		inviterId_ = other.inviterId_;
		inviterName_ = other.inviterName_;
		inviterLevel_ = other.inviterLevel_;
		inviterHeadId_ = other.inviterHeadId_;
		inviterHeadFrameId_ = other.inviterHeadFrameId_;
		expireTimestamp_ = other.expireTimestamp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InviteFriendJoinWorldNotify Clone()
	{
		return new InviteFriendJoinWorldNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InviteFriendJoinWorldNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InviteFriendJoinWorldNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HostId != other.HostId)
		{
			return false;
		}
		if (InviterId != other.InviterId)
		{
			return false;
		}
		if (InviterName != other.InviterName)
		{
			return false;
		}
		if (InviterLevel != other.InviterLevel)
		{
			return false;
		}
		if (InviterHeadId != other.InviterHeadId)
		{
			return false;
		}
		if (InviterHeadFrameId != other.InviterHeadFrameId)
		{
			return false;
		}
		if (ExpireTimestamp != other.ExpireTimestamp)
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
		if (HostId != 0)
		{
			num ^= HostId.GetHashCode();
		}
		if (InviterId != 0)
		{
			num ^= InviterId.GetHashCode();
		}
		if (InviterName.Length != 0)
		{
			num ^= InviterName.GetHashCode();
		}
		if (InviterLevel != 0)
		{
			num ^= InviterLevel.GetHashCode();
		}
		if (InviterHeadId != 0)
		{
			num ^= InviterHeadId.GetHashCode();
		}
		if (InviterHeadFrameId != 0)
		{
			num ^= InviterHeadFrameId.GetHashCode();
		}
		if (ExpireTimestamp != 0L)
		{
			num ^= ExpireTimestamp.GetHashCode();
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
		if (ExpireTimestamp != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(ExpireTimestamp);
		}
		if (InviterHeadFrameId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(InviterHeadFrameId);
		}
		if (InviterLevel != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(InviterLevel);
		}
		if (InviterHeadId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(InviterHeadId);
		}
		if (HostId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(HostId);
		}
		if (InviterName.Length != 0)
		{
			output.WriteRawTag((byte)114);
			output.WriteString(InviterName);
		}
		if (InviterId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(InviterId);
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
		if (HostId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HostId);
		}
		if (InviterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InviterId);
		}
		if (InviterName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(InviterName);
		}
		if (InviterLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InviterLevel);
		}
		if (InviterHeadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InviterHeadId);
		}
		if (InviterHeadFrameId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InviterHeadFrameId);
		}
		if (ExpireTimestamp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpireTimestamp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InviteFriendJoinWorldNotify other)
	{
		if (other != null)
		{
			if (other.HostId != 0)
			{
				HostId = other.HostId;
			}
			if (other.InviterId != 0)
			{
				InviterId = other.InviterId;
			}
			if (other.InviterName.Length != 0)
			{
				InviterName = other.InviterName;
			}
			if (other.InviterLevel != 0)
			{
				InviterLevel = other.InviterLevel;
			}
			if (other.InviterHeadId != 0)
			{
				InviterHeadId = other.InviterHeadId;
			}
			if (other.InviterHeadFrameId != 0)
			{
				InviterHeadFrameId = other.InviterHeadFrameId;
			}
			if (other.ExpireTimestamp != 0L)
			{
				ExpireTimestamp = other.ExpireTimestamp;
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
				ExpireTimestamp = input.ReadInt64();
				break;
			case 40u:
				InviterHeadFrameId = input.ReadInt32();
				break;
			case 48u:
				InviterLevel = input.ReadInt32();
				break;
			case 72u:
				InviterHeadId = input.ReadInt32();
				break;
			case 88u:
				HostId = input.ReadInt32();
				break;
			case 114u:
				InviterName = input.ReadString();
				break;
			case 120u:
				InviterId = input.ReadInt32();
				break;
			}
		}
	}
}

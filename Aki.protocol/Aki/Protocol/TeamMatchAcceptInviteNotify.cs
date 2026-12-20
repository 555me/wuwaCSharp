using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TeamMatchAcceptInviteNotify)]
public sealed class TeamMatchAcceptInviteNotify : IMessage<TeamMatchAcceptInviteNotify>, IMessage, IEquatable<TeamMatchAcceptInviteNotify>, IDeepCloneable<TeamMatchAcceptInviteNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AcceptResultFieldNumber = 14;

	private EMatchAcceptInviteResult acceptResult_;

	public const int PlayerIdFieldNumber = 12;

	private int playerId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMatchAcceptInviteResult AcceptResult
	{
		get
		{
			return acceptResult_;
		}
		set
		{
			acceptResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	public static TeamMatchAcceptInviteNotify Create()
	{
		return new TeamMatchAcceptInviteNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamMatchAcceptInviteNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamMatchAcceptInviteNotify(TeamMatchAcceptInviteNotify other)
		: this()
	{
		acceptResult_ = other.acceptResult_;
		playerId_ = other.playerId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamMatchAcceptInviteNotify Clone()
	{
		return new TeamMatchAcceptInviteNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TeamMatchAcceptInviteNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TeamMatchAcceptInviteNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AcceptResult != other.AcceptResult)
		{
			return false;
		}
		if (PlayerId != other.PlayerId)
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
		if (AcceptResult != EMatchAcceptInviteResult.Accept)
		{
			num ^= AcceptResult.GetHashCode();
		}
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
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
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(PlayerId);
		}
		if (AcceptResult != EMatchAcceptInviteResult.Accept)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)AcceptResult);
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
		if (AcceptResult != EMatchAcceptInviteResult.Accept)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AcceptResult);
		}
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TeamMatchAcceptInviteNotify other)
	{
		if (other != null)
		{
			if (other.AcceptResult != EMatchAcceptInviteResult.Accept)
			{
				AcceptResult = other.AcceptResult;
			}
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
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
				PlayerId = input.ReadInt32();
				break;
			case 112u:
				AcceptResult = (EMatchAcceptInviteResult)input.ReadEnum();
				break;
			}
		}
	}
}

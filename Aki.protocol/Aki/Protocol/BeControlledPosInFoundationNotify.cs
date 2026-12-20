using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BeControlledPosInFoundationNotify)]
public sealed class BeControlledPosInFoundationNotify : IMessage<BeControlledPosInFoundationNotify>, IMessage, IEquatable<BeControlledPosInFoundationNotify>, IDeepCloneable<BeControlledPosInFoundationNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FoundationEntityIdFieldNumber = 4;

	private long foundationEntityId_;

	public const int BeControlledEntityIdFieldNumber = 15;

	private long beControlledEntityId_;

	public const int InstIdFieldNumber = 5;

	private int instId_;

	public const int MatchIndexFieldNumber = 14;

	private int matchIndex_;

	public const int ReasonFieldNumber = 3;

	private FoundationLeaveReason reason_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FoundationEntityId
	{
		get
		{
			return foundationEntityId_;
		}
		set
		{
			foundationEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BeControlledEntityId
	{
		get
		{
			return beControlledEntityId_;
		}
		set
		{
			beControlledEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MatchIndex
	{
		get
		{
			return matchIndex_;
		}
		set
		{
			matchIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationLeaveReason Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	public static BeControlledPosInFoundationNotify Create()
	{
		return new BeControlledPosInFoundationNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeControlledPosInFoundationNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeControlledPosInFoundationNotify(BeControlledPosInFoundationNotify other)
		: this()
	{
		foundationEntityId_ = other.foundationEntityId_;
		beControlledEntityId_ = other.beControlledEntityId_;
		instId_ = other.instId_;
		matchIndex_ = other.matchIndex_;
		reason_ = other.reason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeControlledPosInFoundationNotify Clone()
	{
		return new BeControlledPosInFoundationNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BeControlledPosInFoundationNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BeControlledPosInFoundationNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FoundationEntityId != other.FoundationEntityId)
		{
			return false;
		}
		if (BeControlledEntityId != other.BeControlledEntityId)
		{
			return false;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (MatchIndex != other.MatchIndex)
		{
			return false;
		}
		if (Reason != other.Reason)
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
		if (FoundationEntityId != 0L)
		{
			num ^= FoundationEntityId.GetHashCode();
		}
		if (BeControlledEntityId != 0L)
		{
			num ^= BeControlledEntityId.GetHashCode();
		}
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (MatchIndex != 0)
		{
			num ^= MatchIndex.GetHashCode();
		}
		if (Reason != FoundationLeaveReason.None)
		{
			num ^= Reason.GetHashCode();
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
		if (Reason != FoundationLeaveReason.None)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)Reason);
		}
		if (FoundationEntityId != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(FoundationEntityId);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(InstId);
		}
		if (MatchIndex != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(MatchIndex);
		}
		if (BeControlledEntityId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(BeControlledEntityId);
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
		if (FoundationEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FoundationEntityId);
		}
		if (BeControlledEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeControlledEntityId);
		}
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (MatchIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchIndex);
		}
		if (Reason != FoundationLeaveReason.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BeControlledPosInFoundationNotify other)
	{
		if (other != null)
		{
			if (other.FoundationEntityId != 0L)
			{
				FoundationEntityId = other.FoundationEntityId;
			}
			if (other.BeControlledEntityId != 0L)
			{
				BeControlledEntityId = other.BeControlledEntityId;
			}
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.MatchIndex != 0)
			{
				MatchIndex = other.MatchIndex;
			}
			if (other.Reason != FoundationLeaveReason.None)
			{
				Reason = other.Reason;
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
				Reason = (FoundationLeaveReason)input.ReadEnum();
				break;
			case 32u:
				FoundationEntityId = input.ReadInt64();
				break;
			case 40u:
				InstId = input.ReadInt32();
				break;
			case 112u:
				MatchIndex = input.ReadInt32();
				break;
			case 120u:
				BeControlledEntityId = input.ReadInt64();
				break;
			}
		}
	}
}

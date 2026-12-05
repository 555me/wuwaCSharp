using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CombatCommon : IMessage<CombatCommon>, IMessage, IEquatable<CombatCommon>, IDeepCloneable<CombatCommon>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PreMessageIdFieldNumber = 1;

	private long preMessageId_;

	public const int MessageIdFieldNumber = 2;

	private long messageId_;

	public const int OriginatorFieldNumber = 3;

	private long originator_;

	public const int TimeStampFieldNumber = 4;

	private float timeStamp_;

	public const int EntityIdFieldNumber = 5;

	private long entityId_;

	public const int IsServerRequestFieldNumber = 6;

	private bool isServerRequest_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PreMessageId
	{
		get
		{
			return preMessageId_;
		}
		set
		{
			preMessageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MessageId
	{
		get
		{
			return messageId_;
		}
		set
		{
			messageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Originator
	{
		get
		{
			return originator_;
		}
		set
		{
			originator_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float TimeStamp
	{
		get
		{
			return timeStamp_;
		}
		set
		{
			timeStamp_ = value;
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
	public bool IsServerRequest
	{
		get
		{
			return isServerRequest_;
		}
		set
		{
			isServerRequest_ = value;
		}
	}

	public static CombatCommon Create()
	{
		return new CombatCommon();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatCommon()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatCommon(CombatCommon other)
		: this()
	{
		preMessageId_ = other.preMessageId_;
		messageId_ = other.messageId_;
		originator_ = other.originator_;
		timeStamp_ = other.timeStamp_;
		entityId_ = other.entityId_;
		isServerRequest_ = other.isServerRequest_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatCommon Clone()
	{
		return new CombatCommon(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CombatCommon);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CombatCommon other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PreMessageId != other.PreMessageId)
		{
			return false;
		}
		if (MessageId != other.MessageId)
		{
			return false;
		}
		if (Originator != other.Originator)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(TimeStamp, other.TimeStamp))
		{
			return false;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (IsServerRequest != other.IsServerRequest)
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
		if (PreMessageId != 0L)
		{
			num ^= PreMessageId.GetHashCode();
		}
		if (MessageId != 0L)
		{
			num ^= MessageId.GetHashCode();
		}
		if (Originator != 0L)
		{
			num ^= Originator.GetHashCode();
		}
		if (TimeStamp != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(TimeStamp);
		}
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (IsServerRequest)
		{
			num ^= IsServerRequest.GetHashCode();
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
		if (PreMessageId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(PreMessageId);
		}
		if (MessageId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(MessageId);
		}
		if (Originator != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(Originator);
		}
		if (TimeStamp != 0f)
		{
			output.WriteRawTag((byte)37);
			output.WriteFloat(TimeStamp);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(EntityId);
		}
		if (IsServerRequest)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsServerRequest);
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
		if (PreMessageId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PreMessageId);
		}
		if (MessageId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MessageId);
		}
		if (Originator != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Originator);
		}
		if (TimeStamp != 0f)
		{
			num += 5;
		}
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (IsServerRequest)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CombatCommon other)
	{
		if (other != null)
		{
			if (other.PreMessageId != 0L)
			{
				PreMessageId = other.PreMessageId;
			}
			if (other.MessageId != 0L)
			{
				MessageId = other.MessageId;
			}
			if (other.Originator != 0L)
			{
				Originator = other.Originator;
			}
			if (other.TimeStamp != 0f)
			{
				TimeStamp = other.TimeStamp;
			}
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.IsServerRequest)
			{
				IsServerRequest = other.IsServerRequest;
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
				PreMessageId = input.ReadInt64();
				break;
			case 16u:
				MessageId = input.ReadInt64();
				break;
			case 24u:
				Originator = input.ReadInt64();
				break;
			case 37u:
				TimeStamp = input.ReadFloat();
				break;
			case 40u:
				EntityId = input.ReadInt64();
				break;
			case 48u:
				IsServerRequest = input.ReadBool();
				break;
			}
		}
	}
}

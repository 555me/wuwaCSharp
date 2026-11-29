using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneItemSequenceFrameStartRequest)]
public sealed class SceneItemSequenceFrameStartRequest : IMessage<SceneItemSequenceFrameStartRequest>, IMessage, IEquatable<SceneItemSequenceFrameStartRequest>, IDeepCloneable<SceneItemSequenceFrameStartRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HostPlayerIdFieldNumber = 15;

	private int hostPlayerId_;

	public const int EntityIdFieldNumber = 9;

	private long entityId_;

	public const int SeqGuidFieldNumber = 13;

	private string seqGuid_ = "";

	public const int EventNameFieldNumber = 2;

	private string eventName_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HostPlayerId
	{
		get
		{
			return hostPlayerId_;
		}
		set
		{
			hostPlayerId_ = value;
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
	public string SeqGuid
	{
		get
		{
			return seqGuid_;
		}
		set
		{
			seqGuid_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string EventName
	{
		get
		{
			return eventName_;
		}
		set
		{
			eventName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static SceneItemSequenceFrameStartRequest Create()
	{
		return new SceneItemSequenceFrameStartRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemSequenceFrameStartRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemSequenceFrameStartRequest(SceneItemSequenceFrameStartRequest other)
		: this()
	{
		hostPlayerId_ = other.hostPlayerId_;
		entityId_ = other.entityId_;
		seqGuid_ = other.seqGuid_;
		eventName_ = other.eventName_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemSequenceFrameStartRequest Clone()
	{
		return new SceneItemSequenceFrameStartRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneItemSequenceFrameStartRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneItemSequenceFrameStartRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HostPlayerId != other.HostPlayerId)
		{
			return false;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (SeqGuid != other.SeqGuid)
		{
			return false;
		}
		if (EventName != other.EventName)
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
		if (HostPlayerId != 0)
		{
			num ^= HostPlayerId.GetHashCode();
		}
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (SeqGuid.Length != 0)
		{
			num ^= SeqGuid.GetHashCode();
		}
		if (EventName.Length != 0)
		{
			num ^= EventName.GetHashCode();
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
		if (EventName.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(EventName);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(EntityId);
		}
		if (SeqGuid.Length != 0)
		{
			output.WriteRawTag((byte)106);
			output.WriteString(SeqGuid);
		}
		if (HostPlayerId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(HostPlayerId);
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
		if (HostPlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HostPlayerId);
		}
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (SeqGuid.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SeqGuid);
		}
		if (EventName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EventName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneItemSequenceFrameStartRequest other)
	{
		if (other != null)
		{
			if (other.HostPlayerId != 0)
			{
				HostPlayerId = other.HostPlayerId;
			}
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.SeqGuid.Length != 0)
			{
				SeqGuid = other.SeqGuid;
			}
			if (other.EventName.Length != 0)
			{
				EventName = other.EventName;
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
			case 18u:
				EventName = input.ReadString();
				break;
			case 72u:
				EntityId = input.ReadInt64();
				break;
			case 106u:
				SeqGuid = input.ReadString();
				break;
			case 120u:
				HostPlayerId = input.ReadInt32();
				break;
			}
		}
	}
}

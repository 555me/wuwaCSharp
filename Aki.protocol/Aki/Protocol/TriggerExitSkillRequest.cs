using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TriggerExitSkillRequest)]
public sealed class TriggerExitSkillRequest : IMessage<TriggerExitSkillRequest>, IMessage, IEquatable<TriggerExitSkillRequest>, IDeepCloneable<TriggerExitSkillRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EnterEntityIdFieldNumber = 10;

	private long enterEntityId_;

	public const int LeaveEntityIdFieldNumber = 9;

	private long leaveEntityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EnterEntityId
	{
		get
		{
			return enterEntityId_;
		}
		set
		{
			enterEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LeaveEntityId
	{
		get
		{
			return leaveEntityId_;
		}
		set
		{
			leaveEntityId_ = value;
		}
	}

	public static TriggerExitSkillRequest Create()
	{
		return new TriggerExitSkillRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TriggerExitSkillRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TriggerExitSkillRequest(TriggerExitSkillRequest other)
		: this()
	{
		enterEntityId_ = other.enterEntityId_;
		leaveEntityId_ = other.leaveEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TriggerExitSkillRequest Clone()
	{
		return new TriggerExitSkillRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TriggerExitSkillRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TriggerExitSkillRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EnterEntityId != other.EnterEntityId)
		{
			return false;
		}
		if (LeaveEntityId != other.LeaveEntityId)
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
		if (EnterEntityId != 0L)
		{
			num ^= EnterEntityId.GetHashCode();
		}
		if (LeaveEntityId != 0L)
		{
			num ^= LeaveEntityId.GetHashCode();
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
		if (LeaveEntityId != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(LeaveEntityId);
		}
		if (EnterEntityId != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(EnterEntityId);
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
		if (EnterEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EnterEntityId);
		}
		if (LeaveEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LeaveEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TriggerExitSkillRequest other)
	{
		if (other != null)
		{
			if (other.EnterEntityId != 0L)
			{
				EnterEntityId = other.EnterEntityId;
			}
			if (other.LeaveEntityId != 0L)
			{
				LeaveEntityId = other.LeaveEntityId;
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
			case 72u:
				LeaveEntityId = input.ReadInt64();
				break;
			case 80u:
				EnterEntityId = input.ReadInt64();
				break;
			}
		}
	}
}

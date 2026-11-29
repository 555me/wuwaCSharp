using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlowerPollutionRequest)]
public sealed class FlowerPollutionRequest : IMessage<FlowerPollutionRequest>, IMessage, IEquatable<FlowerPollutionRequest>, IDeepCloneable<FlowerPollutionRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ManagerEntityIdFieldNumber = 8;

	private long managerEntityId_;

	public const int SourceEntityIdFieldNumber = 15;

	private long sourceEntityId_;

	public const int TargetEntityIdFieldNumber = 5;

	private long targetEntityId_;

	public const int SwitchToTargetStateFieldNumber = 4;

	private string switchToTargetState_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ManagerEntityId
	{
		get
		{
			return managerEntityId_;
		}
		set
		{
			managerEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SourceEntityId
	{
		get
		{
			return sourceEntityId_;
		}
		set
		{
			sourceEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TargetEntityId
	{
		get
		{
			return targetEntityId_;
		}
		set
		{
			targetEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SwitchToTargetState
	{
		get
		{
			return switchToTargetState_;
		}
		set
		{
			switchToTargetState_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static FlowerPollutionRequest Create()
	{
		return new FlowerPollutionRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowerPollutionRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowerPollutionRequest(FlowerPollutionRequest other)
		: this()
	{
		managerEntityId_ = other.managerEntityId_;
		sourceEntityId_ = other.sourceEntityId_;
		targetEntityId_ = other.targetEntityId_;
		switchToTargetState_ = other.switchToTargetState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowerPollutionRequest Clone()
	{
		return new FlowerPollutionRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlowerPollutionRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlowerPollutionRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ManagerEntityId != other.ManagerEntityId)
		{
			return false;
		}
		if (SourceEntityId != other.SourceEntityId)
		{
			return false;
		}
		if (TargetEntityId != other.TargetEntityId)
		{
			return false;
		}
		if (SwitchToTargetState != other.SwitchToTargetState)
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
		if (ManagerEntityId != 0L)
		{
			num ^= ManagerEntityId.GetHashCode();
		}
		if (SourceEntityId != 0L)
		{
			num ^= SourceEntityId.GetHashCode();
		}
		if (TargetEntityId != 0L)
		{
			num ^= TargetEntityId.GetHashCode();
		}
		if (SwitchToTargetState.Length != 0)
		{
			num ^= SwitchToTargetState.GetHashCode();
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
		if (SwitchToTargetState.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(SwitchToTargetState);
		}
		if (TargetEntityId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(TargetEntityId);
		}
		if (ManagerEntityId != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(ManagerEntityId);
		}
		if (SourceEntityId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(SourceEntityId);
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
		if (ManagerEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ManagerEntityId);
		}
		if (SourceEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SourceEntityId);
		}
		if (TargetEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetEntityId);
		}
		if (SwitchToTargetState.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SwitchToTargetState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlowerPollutionRequest other)
	{
		if (other != null)
		{
			if (other.ManagerEntityId != 0L)
			{
				ManagerEntityId = other.ManagerEntityId;
			}
			if (other.SourceEntityId != 0L)
			{
				SourceEntityId = other.SourceEntityId;
			}
			if (other.TargetEntityId != 0L)
			{
				TargetEntityId = other.TargetEntityId;
			}
			if (other.SwitchToTargetState.Length != 0)
			{
				SwitchToTargetState = other.SwitchToTargetState;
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
			case 34u:
				SwitchToTargetState = input.ReadString();
				break;
			case 40u:
				TargetEntityId = input.ReadInt64();
				break;
			case 64u:
				ManagerEntityId = input.ReadInt64();
				break;
			case 120u:
				SourceEntityId = input.ReadInt64();
				break;
			}
		}
	}
}

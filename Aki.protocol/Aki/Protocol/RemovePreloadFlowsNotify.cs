using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RemovePreloadFlowsNotify)]
public sealed class RemovePreloadFlowsNotify : IMessage<RemovePreloadFlowsNotify>, IMessage, IEquatable<RemovePreloadFlowsNotify>, IDeepCloneable<RemovePreloadFlowsNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FlowIdFieldNumber = 13;

	private int flowId_;

	public const int StateIdFieldNumber = 7;

	private int stateId_;

	public const int FlowListNameFieldNumber = 6;

	private string flowListName_ = "";

	public const int FlowGuidFieldNumber = 11;

	private string flowGuid_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FlowId
	{
		get
		{
			return flowId_;
		}
		set
		{
			flowId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StateId
	{
		get
		{
			return stateId_;
		}
		set
		{
			stateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FlowListName
	{
		get
		{
			return flowListName_;
		}
		set
		{
			flowListName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FlowGuid
	{
		get
		{
			return flowGuid_;
		}
		set
		{
			flowGuid_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static RemovePreloadFlowsNotify Create()
	{
		return new RemovePreloadFlowsNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemovePreloadFlowsNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemovePreloadFlowsNotify(RemovePreloadFlowsNotify other)
		: this()
	{
		flowId_ = other.flowId_;
		stateId_ = other.stateId_;
		flowListName_ = other.flowListName_;
		flowGuid_ = other.flowGuid_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemovePreloadFlowsNotify Clone()
	{
		return new RemovePreloadFlowsNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RemovePreloadFlowsNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RemovePreloadFlowsNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FlowId != other.FlowId)
		{
			return false;
		}
		if (StateId != other.StateId)
		{
			return false;
		}
		if (FlowListName != other.FlowListName)
		{
			return false;
		}
		if (FlowGuid != other.FlowGuid)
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
		if (FlowId != 0)
		{
			num ^= FlowId.GetHashCode();
		}
		if (StateId != 0)
		{
			num ^= StateId.GetHashCode();
		}
		if (FlowListName.Length != 0)
		{
			num ^= FlowListName.GetHashCode();
		}
		if (FlowGuid.Length != 0)
		{
			num ^= FlowGuid.GetHashCode();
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
		if (FlowListName.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(FlowListName);
		}
		if (StateId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(StateId);
		}
		if (FlowGuid.Length != 0)
		{
			output.WriteRawTag((byte)90);
			output.WriteString(FlowGuid);
		}
		if (FlowId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(FlowId);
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
		if (FlowId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FlowId);
		}
		if (StateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StateId);
		}
		if (FlowListName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FlowListName);
		}
		if (FlowGuid.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FlowGuid);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RemovePreloadFlowsNotify other)
	{
		if (other != null)
		{
			if (other.FlowId != 0)
			{
				FlowId = other.FlowId;
			}
			if (other.StateId != 0)
			{
				StateId = other.StateId;
			}
			if (other.FlowListName.Length != 0)
			{
				FlowListName = other.FlowListName;
			}
			if (other.FlowGuid.Length != 0)
			{
				FlowGuid = other.FlowGuid;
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
			case 50u:
				FlowListName = input.ReadString();
				break;
			case 56u:
				StateId = input.ReadInt32();
				break;
			case 90u:
				FlowGuid = input.ReadString();
				break;
			case 104u:
				FlowId = input.ReadInt32();
				break;
			}
		}
	}
}

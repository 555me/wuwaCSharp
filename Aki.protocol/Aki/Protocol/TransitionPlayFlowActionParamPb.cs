using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TransitionPlayFlowActionParamPb : IMessage<TransitionPlayFlowActionParamPb>, IMessage, IEquatable<TransitionPlayFlowActionParamPb>, IDeepCloneable<TransitionPlayFlowActionParamPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FlowListNameFieldNumber = 1;

	private string flowListName_ = "";

	public const int FlowIdFieldNumber = 2;

	private int flowId_;

	public const int StateIdFieldNumber = 3;

	private int stateId_;

	public const int FlowGuidFieldNumber = 4;

	private string flowGuid_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	public static TransitionPlayFlowActionParamPb Create()
	{
		return new TransitionPlayFlowActionParamPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionPlayFlowActionParamPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionPlayFlowActionParamPb(TransitionPlayFlowActionParamPb other)
		: this()
	{
		flowListName_ = other.flowListName_;
		flowId_ = other.flowId_;
		stateId_ = other.stateId_;
		flowGuid_ = other.flowGuid_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionPlayFlowActionParamPb Clone()
	{
		return new TransitionPlayFlowActionParamPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TransitionPlayFlowActionParamPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TransitionPlayFlowActionParamPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FlowListName != other.FlowListName)
		{
			return false;
		}
		if (FlowId != other.FlowId)
		{
			return false;
		}
		if (StateId != other.StateId)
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
		if (FlowListName.Length != 0)
		{
			num ^= FlowListName.GetHashCode();
		}
		if (FlowId != 0)
		{
			num ^= FlowId.GetHashCode();
		}
		if (StateId != 0)
		{
			num ^= StateId.GetHashCode();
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
			output.WriteRawTag((byte)10);
			output.WriteString(FlowListName);
		}
		if (FlowId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(FlowId);
		}
		if (StateId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(StateId);
		}
		if (FlowGuid.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(FlowGuid);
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
		if (FlowListName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FlowListName);
		}
		if (FlowId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FlowId);
		}
		if (StateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StateId);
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
	public void MergeFrom(TransitionPlayFlowActionParamPb other)
	{
		if (other != null)
		{
			if (other.FlowListName.Length != 0)
			{
				FlowListName = other.FlowListName;
			}
			if (other.FlowId != 0)
			{
				FlowId = other.FlowId;
			}
			if (other.StateId != 0)
			{
				StateId = other.StateId;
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
			case 10u:
				FlowListName = input.ReadString();
				break;
			case 16u:
				FlowId = input.ReadInt32();
				break;
			case 24u:
				StateId = input.ReadInt32();
				break;
			case 34u:
				FlowGuid = input.ReadString();
				break;
			}
		}
	}
}

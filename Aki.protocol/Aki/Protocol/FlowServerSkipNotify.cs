using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlowServerSkipNotify)]
public sealed class FlowServerSkipNotify : IMessage<FlowServerSkipNotify>, IMessage, IEquatable<FlowServerSkipNotify>, IDeepCloneable<FlowServerSkipNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FlowListNameFieldNumber = 10;

	private string flowListName_ = "";

	public const int FlowIdFieldNumber = 13;

	private int flowId_;

	public const int StateIdFieldNumber = 7;

	private int stateId_;

	public const int FadeOutScreenFieldNumber = 15;

	private bool fadeOutScreen_;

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
	public bool FadeOutScreen
	{
		get
		{
			return fadeOutScreen_;
		}
		set
		{
			fadeOutScreen_ = value;
		}
	}

	public static FlowServerSkipNotify Create()
	{
		return new FlowServerSkipNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowServerSkipNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowServerSkipNotify(FlowServerSkipNotify other)
		: this()
	{
		flowListName_ = other.flowListName_;
		flowId_ = other.flowId_;
		stateId_ = other.stateId_;
		fadeOutScreen_ = other.fadeOutScreen_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowServerSkipNotify Clone()
	{
		return new FlowServerSkipNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlowServerSkipNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlowServerSkipNotify other)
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
		if (FadeOutScreen != other.FadeOutScreen)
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
		if (FadeOutScreen)
		{
			num ^= FadeOutScreen.GetHashCode();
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
		if (StateId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(StateId);
		}
		if (FlowListName.Length != 0)
		{
			output.WriteRawTag((byte)82);
			output.WriteString(FlowListName);
		}
		if (FlowId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(FlowId);
		}
		if (FadeOutScreen)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(FadeOutScreen);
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
		if (FadeOutScreen)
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
	public void MergeFrom(FlowServerSkipNotify other)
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
			if (other.FadeOutScreen)
			{
				FadeOutScreen = other.FadeOutScreen;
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
			case 56u:
				StateId = input.ReadInt32();
				break;
			case 82u:
				FlowListName = input.ReadString();
				break;
			case 104u:
				FlowId = input.ReadInt32();
				break;
			case 120u:
				FadeOutScreen = input.ReadBool();
				break;
			}
		}
	}
}

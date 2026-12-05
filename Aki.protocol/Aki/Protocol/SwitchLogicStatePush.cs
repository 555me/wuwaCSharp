using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SwitchLogicStatePush)]
public sealed class SwitchLogicStatePush : IMessage<SwitchLogicStatePush>, IMessage, IEquatable<SwitchLogicStatePush>, IDeepCloneable<SwitchLogicStatePush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StatesFieldNumber = 6;

	private LogicStateComponentPb states_;

	public const int ClientEntityIdFieldNumber = 14;

	private long clientEntityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LogicStateComponentPb States
	{
		get
		{
			return states_;
		}
		set
		{
			states_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ClientEntityId
	{
		get
		{
			return clientEntityId_;
		}
		set
		{
			clientEntityId_ = value;
		}
	}

	public static SwitchLogicStatePush Create()
	{
		return new SwitchLogicStatePush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchLogicStatePush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchLogicStatePush(SwitchLogicStatePush other)
		: this()
	{
		states_ = ((other.states_ != null) ? other.states_.Clone() : null);
		clientEntityId_ = other.clientEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchLogicStatePush Clone()
	{
		return new SwitchLogicStatePush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SwitchLogicStatePush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SwitchLogicStatePush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(States, other.States))
		{
			return false;
		}
		if (ClientEntityId != other.ClientEntityId)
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
		if (states_ != null)
		{
			num ^= States.GetHashCode();
		}
		if (ClientEntityId != 0L)
		{
			num ^= ClientEntityId.GetHashCode();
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
		if (states_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)States);
		}
		if (ClientEntityId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(ClientEntityId);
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
		if (states_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)States);
		}
		if (ClientEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ClientEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SwitchLogicStatePush other)
	{
		if (other == null)
		{
			return;
		}
		if (other.states_ != null)
		{
			if (states_ == null)
			{
				States = new LogicStateComponentPb();
			}
			States.MergeFrom(other.States);
		}
		if (other.ClientEntityId != 0L)
		{
			ClientEntityId = other.ClientEntityId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				if (states_ == null)
				{
					States = new LogicStateComponentPb();
				}
				input.ReadMessage((IMessage)(object)States);
				break;
			case 112u:
				ClientEntityId = input.ReadInt64();
				break;
			}
		}
	}
}

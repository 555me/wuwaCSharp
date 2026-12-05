using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.CombatMessage;

public sealed class CombatSendData : IMessage<CombatSendData>, IMessage, IEquatable<CombatSendData>, IDeepCloneable<CombatSendData>, IBufferMessage
{
	public enum MessageOneofCase
	{
		None = 0,
		Push = 2,
		Request = 3
	}

	private static readonly MessageParser<CombatSendData> _parser = new MessageParser<CombatSendData>((Func<CombatSendData>)(() => new CombatSendData()));

	private UnknownFieldSet _unknownFields;

	public const int PushFieldNumber = 2;

	public const int RequestFieldNumber = 3;

	private object message_;

	private MessageOneofCase messageCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CombatSendData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatPushData Push
	{
		get
		{
			if (messageCase_ != MessageOneofCase.Push)
			{
				return null;
			}
			return (CombatPushData)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.Push : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatRequestData Request
	{
		get
		{
			if (messageCase_ != MessageOneofCase.Request)
			{
				return null;
			}
			return (CombatRequestData)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.Request : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOneofCase MessageCase => messageCase_;

	public static CombatSendData Create()
	{
		return new CombatSendData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatSendData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatSendData(CombatSendData other)
		: this()
	{
		switch (other.MessageCase)
		{
		case MessageOneofCase.Push:
			Push = other.Push.Clone();
			break;
		case MessageOneofCase.Request:
			Request = other.Request.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatSendData Clone()
	{
		return new CombatSendData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMessage()
	{
		messageCase_ = MessageOneofCase.None;
		message_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CombatSendData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CombatSendData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Push, other.Push))
		{
			return false;
		}
		if (!object.Equals(Request, other.Request))
		{
			return false;
		}
		if (MessageCase != other.MessageCase)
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
		if (messageCase_ == MessageOneofCase.Push)
		{
			num ^= Push.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.Request)
		{
			num ^= Request.GetHashCode();
		}
		num ^= (int)messageCase_;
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
		if (messageCase_ == MessageOneofCase.Push)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Push);
		}
		if (messageCase_ == MessageOneofCase.Request)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Request);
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
		if (messageCase_ == MessageOneofCase.Push)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Push);
		}
		if (messageCase_ == MessageOneofCase.Request)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Request);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CombatSendData other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.MessageCase)
		{
		case MessageOneofCase.Push:
			if (Push == null)
			{
				Push = new CombatPushData();
			}
			Push.MergeFrom(other.Push);
			break;
		case MessageOneofCase.Request:
			if (Request == null)
			{
				Request = new CombatRequestData();
			}
			Request.MergeFrom(other.Request);
			break;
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
			case 18u:
			{
				CombatPushData combatPushData = new CombatPushData();
				if (messageCase_ == MessageOneofCase.Push)
				{
					combatPushData.MergeFrom(Push);
				}
				input.ReadMessage((IMessage)(object)combatPushData);
				Push = combatPushData;
				break;
			}
			case 26u:
			{
				CombatRequestData combatRequestData = new CombatRequestData();
				if (messageCase_ == MessageOneofCase.Request)
				{
					combatRequestData.MergeFrom(Request);
				}
				input.ReadMessage((IMessage)(object)combatRequestData);
				Request = combatRequestData;
				break;
			}
			}
		}
	}
}

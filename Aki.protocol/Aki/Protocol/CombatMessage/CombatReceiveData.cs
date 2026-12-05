using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.CombatMessage;

public sealed class CombatReceiveData : IMessage<CombatReceiveData>, IMessage, IEquatable<CombatReceiveData>, IDeepCloneable<CombatReceiveData>, IBufferMessage
{
	public enum MessageOneofCase
	{
		None = 0,
		CombatNotifyData = 2,
		CombatResponseData = 3
	}

	private static readonly MessageParser<CombatReceiveData> _parser = new MessageParser<CombatReceiveData>((Func<CombatReceiveData>)(() => new CombatReceiveData()));

	private UnknownFieldSet _unknownFields;

	public const int CombatNotifyDataFieldNumber = 2;

	public const int CombatResponseDataFieldNumber = 3;

	private object message_;

	private MessageOneofCase messageCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CombatReceiveData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatNotifyData CombatNotifyData
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CombatNotifyData)
			{
				return null;
			}
			return (CombatNotifyData)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CombatNotifyData : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatResponseData CombatResponseData
	{
		get
		{
			if (messageCase_ != MessageOneofCase.CombatResponseData)
			{
				return null;
			}
			return (CombatResponseData)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.CombatResponseData : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOneofCase MessageCase => messageCase_;

	public static CombatReceiveData Create()
	{
		return new CombatReceiveData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatReceiveData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatReceiveData(CombatReceiveData other)
		: this()
	{
		switch (other.MessageCase)
		{
		case MessageOneofCase.CombatNotifyData:
			CombatNotifyData = other.CombatNotifyData.Clone();
			break;
		case MessageOneofCase.CombatResponseData:
			CombatResponseData = other.CombatResponseData.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatReceiveData Clone()
	{
		return new CombatReceiveData(this);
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
		return Equals(other as CombatReceiveData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CombatReceiveData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(CombatNotifyData, other.CombatNotifyData))
		{
			return false;
		}
		if (!object.Equals(CombatResponseData, other.CombatResponseData))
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
		if (messageCase_ == MessageOneofCase.CombatNotifyData)
		{
			num ^= CombatNotifyData.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.CombatResponseData)
		{
			num ^= CombatResponseData.GetHashCode();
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
		if (messageCase_ == MessageOneofCase.CombatNotifyData)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)CombatNotifyData);
		}
		if (messageCase_ == MessageOneofCase.CombatResponseData)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)CombatResponseData);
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
		if (messageCase_ == MessageOneofCase.CombatNotifyData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatNotifyData);
		}
		if (messageCase_ == MessageOneofCase.CombatResponseData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatResponseData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CombatReceiveData other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.MessageCase)
		{
		case MessageOneofCase.CombatNotifyData:
			if (CombatNotifyData == null)
			{
				CombatNotifyData = new CombatNotifyData();
			}
			CombatNotifyData.MergeFrom(other.CombatNotifyData);
			break;
		case MessageOneofCase.CombatResponseData:
			if (CombatResponseData == null)
			{
				CombatResponseData = new CombatResponseData();
			}
			CombatResponseData.MergeFrom(other.CombatResponseData);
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
				CombatNotifyData combatNotifyData = new CombatNotifyData();
				if (messageCase_ == MessageOneofCase.CombatNotifyData)
				{
					combatNotifyData.MergeFrom(CombatNotifyData);
				}
				input.ReadMessage((IMessage)(object)combatNotifyData);
				CombatNotifyData = combatNotifyData;
				break;
			}
			case 26u:
			{
				CombatResponseData combatResponseData = new CombatResponseData();
				if (messageCase_ == MessageOneofCase.CombatResponseData)
				{
					combatResponseData.MergeFrom(CombatResponseData);
				}
				input.ReadMessage((IMessage)(object)combatResponseData);
				CombatResponseData = combatResponseData;
				break;
			}
			}
		}
	}
}

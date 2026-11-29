using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ExtraDeadInfo : IMessage<ExtraDeadInfo>, IMessage, IEquatable<ExtraDeadInfo>, IDeepCloneable<ExtraDeadInfo>, IBufferMessage
{
	public enum MessageOneofCase
	{
		None,
		BtObjYuXueModeInfo
	}

	private static readonly MessageParser<ExtraDeadInfo> _parser = new MessageParser<ExtraDeadInfo>((Func<ExtraDeadInfo>)(() => new ExtraDeadInfo()));

	private UnknownFieldSet _unknownFields;

	public const int BtObjYuXueModeInfoFieldNumber = 1;

	private object message_;

	private MessageOneofCase messageCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ExtraDeadInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtObjYuXueModeInfo BtObjYuXueModeInfo
	{
		get
		{
			if (messageCase_ != MessageOneofCase.BtObjYuXueModeInfo)
			{
				return null;
			}
			return (BtObjYuXueModeInfo)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.BtObjYuXueModeInfo : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOneofCase MessageCase => messageCase_;

	public static ExtraDeadInfo Create()
	{
		return new ExtraDeadInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExtraDeadInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExtraDeadInfo(ExtraDeadInfo other)
		: this()
	{
		if (other.MessageCase == MessageOneofCase.BtObjYuXueModeInfo)
		{
			BtObjYuXueModeInfo = other.BtObjYuXueModeInfo.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExtraDeadInfo Clone()
	{
		return new ExtraDeadInfo(this);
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
		return Equals(other as ExtraDeadInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ExtraDeadInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(BtObjYuXueModeInfo, other.BtObjYuXueModeInfo))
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
		if (messageCase_ == MessageOneofCase.BtObjYuXueModeInfo)
		{
			num ^= BtObjYuXueModeInfo.GetHashCode();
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
		if (messageCase_ == MessageOneofCase.BtObjYuXueModeInfo)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)BtObjYuXueModeInfo);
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
		if (messageCase_ == MessageOneofCase.BtObjYuXueModeInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BtObjYuXueModeInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ExtraDeadInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.MessageCase == MessageOneofCase.BtObjYuXueModeInfo)
		{
			if (BtObjYuXueModeInfo == null)
			{
				BtObjYuXueModeInfo = new BtObjYuXueModeInfo();
			}
			BtObjYuXueModeInfo.MergeFrom(other.BtObjYuXueModeInfo);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			BtObjYuXueModeInfo btObjYuXueModeInfo = new BtObjYuXueModeInfo();
			if (messageCase_ == MessageOneofCase.BtObjYuXueModeInfo)
			{
				btObjYuXueModeInfo.MergeFrom(BtObjYuXueModeInfo);
			}
			input.ReadMessage((IMessage)(object)btObjYuXueModeInfo);
			BtObjYuXueModeInfo = btObjYuXueModeInfo;
		}
	}
}

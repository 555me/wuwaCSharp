using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PrivateChatHistoryContentProto : IMessage<PrivateChatHistoryContentProto>, IMessage, IEquatable<PrivateChatHistoryContentProto>, IDeepCloneable<PrivateChatHistoryContentProto>, IBufferMessage
{
	private static readonly MessageParser<PrivateChatHistoryContentProto> _parser = new MessageParser<PrivateChatHistoryContentProto>((Func<PrivateChatHistoryContentProto>)(() => new PrivateChatHistoryContentProto()));

	private UnknownFieldSet _unknownFields;

	public const int TargetUIDFieldNumber = 1;

	private int targetUID_;

	public const int ChatsFieldNumber = 2;

	private static readonly FieldCodec<ChatContentProto> _repeated_chats_codec = FieldCodec.ForMessage<ChatContentProto>(18u, ChatContentProto.Parser);

	private readonly RepeatedField<ChatContentProto> chats_ = new RepeatedField<ChatContentProto>();

	public const int HistoryIsEndFieldNumber = 3;

	private bool historyIsEnd_;

	public const int TotalNumsFieldNumber = 4;

	private int totalNums_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PrivateChatHistoryContentProto> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetUID
	{
		get
		{
			return targetUID_;
		}
		set
		{
			targetUID_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ChatContentProto> Chats => chats_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HistoryIsEnd
	{
		get
		{
			return historyIsEnd_;
		}
		set
		{
			historyIsEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalNums
	{
		get
		{
			return totalNums_;
		}
		set
		{
			totalNums_ = value;
		}
	}

	public static PrivateChatHistoryContentProto Create()
	{
		return new PrivateChatHistoryContentProto();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatHistoryContentProto()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatHistoryContentProto(PrivateChatHistoryContentProto other)
		: this()
	{
		targetUID_ = other.targetUID_;
		chats_ = other.chats_.Clone();
		historyIsEnd_ = other.historyIsEnd_;
		totalNums_ = other.totalNums_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatHistoryContentProto Clone()
	{
		return new PrivateChatHistoryContentProto(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PrivateChatHistoryContentProto);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PrivateChatHistoryContentProto other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetUID != other.TargetUID)
		{
			return false;
		}
		if (!chats_.Equals(other.chats_))
		{
			return false;
		}
		if (HistoryIsEnd != other.HistoryIsEnd)
		{
			return false;
		}
		if (TotalNums != other.TotalNums)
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
		if (TargetUID != 0)
		{
			num ^= TargetUID.GetHashCode();
		}
		num ^= ((object)chats_).GetHashCode();
		if (HistoryIsEnd)
		{
			num ^= HistoryIsEnd.GetHashCode();
		}
		if (TotalNums != 0)
		{
			num ^= TotalNums.GetHashCode();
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
		if (TargetUID != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TargetUID);
		}
		chats_.WriteTo(ref output, _repeated_chats_codec);
		if (HistoryIsEnd)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(HistoryIsEnd);
		}
		if (TotalNums != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TotalNums);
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
		if (TargetUID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetUID);
		}
		num += chats_.CalculateSize(_repeated_chats_codec);
		if (HistoryIsEnd)
		{
			num += 2;
		}
		if (TotalNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalNums);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PrivateChatHistoryContentProto other)
	{
		if (other != null)
		{
			if (other.TargetUID != 0)
			{
				TargetUID = other.TargetUID;
			}
			chats_.Add((IEnumerable<ChatContentProto>)other.chats_);
			if (other.HistoryIsEnd)
			{
				HistoryIsEnd = other.HistoryIsEnd;
			}
			if (other.TotalNums != 0)
			{
				TotalNums = other.TotalNums;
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
			case 8u:
				TargetUID = input.ReadInt32();
				break;
			case 18u:
				chats_.AddEntriesFrom(ref input, _repeated_chats_codec);
				break;
			case 24u:
				HistoryIsEnd = input.ReadBool();
				break;
			case 32u:
				TotalNums = input.ReadInt32();
				break;
			}
		}
	}
}

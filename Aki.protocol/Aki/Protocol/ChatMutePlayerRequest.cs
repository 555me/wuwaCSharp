using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ChatMutePlayerRequest)]
public sealed class ChatMutePlayerRequest : IMessage<ChatMutePlayerRequest>, IMessage, IEquatable<ChatMutePlayerRequest>, IDeepCloneable<ChatMutePlayerRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetUIDFieldNumber = 6;

	private int targetUID_;

	public const int MuteFieldNumber = 10;

	private bool mute_;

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
	public bool Mute
	{
		get
		{
			return mute_;
		}
		set
		{
			mute_ = value;
		}
	}

	public static ChatMutePlayerRequest Create()
	{
		return new ChatMutePlayerRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChatMutePlayerRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChatMutePlayerRequest(ChatMutePlayerRequest other)
		: this()
	{
		targetUID_ = other.targetUID_;
		mute_ = other.mute_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChatMutePlayerRequest Clone()
	{
		return new ChatMutePlayerRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChatMutePlayerRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChatMutePlayerRequest other)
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
		if (Mute != other.Mute)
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
		if (Mute)
		{
			num ^= Mute.GetHashCode();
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
			output.WriteRawTag((byte)48);
			output.WriteInt32(TargetUID);
		}
		if (Mute)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(Mute);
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
		if (Mute)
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
	public void MergeFrom(ChatMutePlayerRequest other)
	{
		if (other != null)
		{
			if (other.TargetUID != 0)
			{
				TargetUID = other.TargetUID;
			}
			if (other.Mute)
			{
				Mute = other.Mute;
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
			case 48u:
				TargetUID = input.ReadInt32();
				break;
			case 80u:
				Mute = input.ReadBool();
				break;
			}
		}
	}
}

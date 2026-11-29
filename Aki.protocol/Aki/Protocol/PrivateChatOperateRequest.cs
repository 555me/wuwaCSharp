using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PrivateChatOperateRequest)]
public sealed class PrivateChatOperateRequest : IMessage<PrivateChatOperateRequest>, IMessage, IEquatable<PrivateChatOperateRequest>, IDeepCloneable<PrivateChatOperateRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OperateTypeFieldNumber = 14;

	private PrivateChatOperateType operateType_;

	public const int TarPlayerIdFieldNumber = 3;

	private int tarPlayerId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatOperateType OperateType
	{
		get
		{
			return operateType_;
		}
		set
		{
			operateType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TarPlayerId
	{
		get
		{
			return tarPlayerId_;
		}
		set
		{
			tarPlayerId_ = value;
		}
	}

	public static PrivateChatOperateRequest Create()
	{
		return new PrivateChatOperateRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatOperateRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatOperateRequest(PrivateChatOperateRequest other)
		: this()
	{
		operateType_ = other.operateType_;
		tarPlayerId_ = other.tarPlayerId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatOperateRequest Clone()
	{
		return new PrivateChatOperateRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PrivateChatOperateRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PrivateChatOperateRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OperateType != other.OperateType)
		{
			return false;
		}
		if (TarPlayerId != other.TarPlayerId)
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
		if (OperateType != PrivateChatOperateType.CloseChat)
		{
			num ^= OperateType.GetHashCode();
		}
		if (TarPlayerId != 0)
		{
			num ^= TarPlayerId.GetHashCode();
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
		if (TarPlayerId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TarPlayerId);
		}
		if (OperateType != PrivateChatOperateType.CloseChat)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)OperateType);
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
		if (OperateType != PrivateChatOperateType.CloseChat)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OperateType);
		}
		if (TarPlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TarPlayerId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PrivateChatOperateRequest other)
	{
		if (other != null)
		{
			if (other.OperateType != PrivateChatOperateType.CloseChat)
			{
				OperateType = other.OperateType;
			}
			if (other.TarPlayerId != 0)
			{
				TarPlayerId = other.TarPlayerId;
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
			case 24u:
				TarPlayerId = input.ReadInt32();
				break;
			case 112u:
				OperateType = (PrivateChatOperateType)input.ReadEnum();
				break;
			}
		}
	}
}

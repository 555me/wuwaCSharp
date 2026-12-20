using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityBuffProducerOperateResponse)]
public sealed class EntityBuffProducerOperateResponse : IMessage<EntityBuffProducerOperateResponse>, IMessage, IEquatable<EntityBuffProducerOperateResponse>, IDeepCloneable<EntityBuffProducerOperateResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 13;

	private ErrorCode errorCode_;

	public const int OpTypeFieldNumber = 12;

	private BuffOperateType opType_;

	public const int OpEntityIdFieldNumber = 6;

	private long opEntityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffOperateType OpType
	{
		get
		{
			return opType_;
		}
		set
		{
			opType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OpEntityId
	{
		get
		{
			return opEntityId_;
		}
		set
		{
			opEntityId_ = value;
		}
	}

	public static EntityBuffProducerOperateResponse Create()
	{
		return new EntityBuffProducerOperateResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityBuffProducerOperateResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityBuffProducerOperateResponse(EntityBuffProducerOperateResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		opType_ = other.opType_;
		opEntityId_ = other.opEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityBuffProducerOperateResponse Clone()
	{
		return new EntityBuffProducerOperateResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityBuffProducerOperateResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityBuffProducerOperateResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (OpType != other.OpType)
		{
			return false;
		}
		if (OpEntityId != other.OpEntityId)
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (OpType != BuffOperateType.AddBuff)
		{
			num ^= OpType.GetHashCode();
		}
		if (OpEntityId != 0L)
		{
			num ^= OpEntityId.GetHashCode();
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
		if (OpEntityId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(OpEntityId);
		}
		if (OpType != BuffOperateType.AddBuff)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)OpType);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)ErrorCode);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (OpType != BuffOperateType.AddBuff)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OpType);
		}
		if (OpEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OpEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityBuffProducerOperateResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.OpType != BuffOperateType.AddBuff)
			{
				OpType = other.OpType;
			}
			if (other.OpEntityId != 0L)
			{
				OpEntityId = other.OpEntityId;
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
				OpEntityId = input.ReadInt64();
				break;
			case 96u:
				OpType = (BuffOperateType)input.ReadEnum();
				break;
			case 104u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}

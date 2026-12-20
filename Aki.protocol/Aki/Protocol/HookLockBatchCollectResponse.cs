using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HookLockBatchCollectResponse)]
public sealed class HookLockBatchCollectResponse : IMessage<HookLockBatchCollectResponse>, IMessage, IEquatable<HookLockBatchCollectResponse>, IDeepCloneable<HookLockBatchCollectResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 2;

	private ErrorCode errorCode_;

	public const int EntityConfigIdFieldNumber = 11;

	private int entityConfigId_;

	public const int SuccessConfigIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_successConfigIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> successConfigIds_ = new RepeatedField<int>();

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
	public int EntityConfigId
	{
		get
		{
			return entityConfigId_;
		}
		set
		{
			entityConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SuccessConfigIds => successConfigIds_;

	public static HookLockBatchCollectResponse Create()
	{
		return new HookLockBatchCollectResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HookLockBatchCollectResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HookLockBatchCollectResponse(HookLockBatchCollectResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		entityConfigId_ = other.entityConfigId_;
		successConfigIds_ = other.successConfigIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HookLockBatchCollectResponse Clone()
	{
		return new HookLockBatchCollectResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HookLockBatchCollectResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HookLockBatchCollectResponse other)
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
		if (EntityConfigId != other.EntityConfigId)
		{
			return false;
		}
		if (!successConfigIds_.Equals(other.successConfigIds_))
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
		if (EntityConfigId != 0)
		{
			num ^= EntityConfigId.GetHashCode();
		}
		num ^= ((object)successConfigIds_).GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)ErrorCode);
		}
		successConfigIds_.WriteTo(ref output, _repeated_successConfigIds_codec);
		if (EntityConfigId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(EntityConfigId);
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
		if (EntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityConfigId);
		}
		num += successConfigIds_.CalculateSize(_repeated_successConfigIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HookLockBatchCollectResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.EntityConfigId != 0)
			{
				EntityConfigId = other.EntityConfigId;
			}
			successConfigIds_.Add((IEnumerable<int>)other.successConfigIds_);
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
			case 16u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 32u:
			case 34u:
				successConfigIds_.AddEntriesFrom(ref input, _repeated_successConfigIds_codec);
				break;
			case 88u:
				EntityConfigId = input.ReadInt32();
				break;
			}
		}
	}
}

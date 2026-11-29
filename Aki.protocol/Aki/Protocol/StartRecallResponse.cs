using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.StartRecallResponse)]
public sealed class StartRecallResponse : IMessage<StartRecallResponse>, IMessage, IEquatable<StartRecallResponse>, IDeepCloneable<StartRecallResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 13;

	private ErrorCode errorCode_;

	public const int CanContinueFieldNumber = 6;

	private bool canContinue_;

	public const int EnterInstIdFieldNumber = 4;

	private int enterInstId_;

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
	public bool CanContinue
	{
		get
		{
			return canContinue_;
		}
		set
		{
			canContinue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EnterInstId
	{
		get
		{
			return enterInstId_;
		}
		set
		{
			enterInstId_ = value;
		}
	}

	public static StartRecallResponse Create()
	{
		return new StartRecallResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StartRecallResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StartRecallResponse(StartRecallResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		canContinue_ = other.canContinue_;
		enterInstId_ = other.enterInstId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StartRecallResponse Clone()
	{
		return new StartRecallResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as StartRecallResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(StartRecallResponse other)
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
		if (CanContinue != other.CanContinue)
		{
			return false;
		}
		if (EnterInstId != other.EnterInstId)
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
		if (CanContinue)
		{
			num ^= CanContinue.GetHashCode();
		}
		if (EnterInstId != 0)
		{
			num ^= EnterInstId.GetHashCode();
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
		if (EnterInstId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(EnterInstId);
		}
		if (CanContinue)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(CanContinue);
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
		if (CanContinue)
		{
			num += 2;
		}
		if (EnterInstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnterInstId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(StartRecallResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.CanContinue)
			{
				CanContinue = other.CanContinue;
			}
			if (other.EnterInstId != 0)
			{
				EnterInstId = other.EnterInstId;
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
			case 32u:
				EnterInstId = input.ReadInt32();
				break;
			case 48u:
				CanContinue = input.ReadBool();
				break;
			case 104u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}

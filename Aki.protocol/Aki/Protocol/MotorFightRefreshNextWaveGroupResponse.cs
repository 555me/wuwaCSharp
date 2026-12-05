using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorFightRefreshNextWaveGroupResponse)]
public sealed class MotorFightRefreshNextWaveGroupResponse : IMessage<MotorFightRefreshNextWaveGroupResponse>, IMessage, IEquatable<MotorFightRefreshNextWaveGroupResponse>, IDeepCloneable<MotorFightRefreshNextWaveGroupResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 11;

	private ErrorCode errCode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
		}
	}

	public static MotorFightRefreshNextWaveGroupResponse Create()
	{
		return new MotorFightRefreshNextWaveGroupResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRefreshNextWaveGroupResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRefreshNextWaveGroupResponse(MotorFightRefreshNextWaveGroupResponse other)
		: this()
	{
		errCode_ = other.errCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRefreshNextWaveGroupResponse Clone()
	{
		return new MotorFightRefreshNextWaveGroupResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightRefreshNextWaveGroupResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightRefreshNextWaveGroupResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrCode != other.ErrCode)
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
		if (ErrCode != ErrorCode.Success)
		{
			num ^= ErrCode.GetHashCode();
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
		if (ErrCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)ErrCode);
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
		if (ErrCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightRefreshNextWaveGroupResponse other)
	{
		if (other != null)
		{
			if (other.ErrCode != ErrorCode.Success)
			{
				ErrCode = other.ErrCode;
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
			if (num != 88)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				ErrCode = (ErrorCode)input.ReadEnum();
			}
		}
	}
}

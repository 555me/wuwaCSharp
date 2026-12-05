using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SysInfoNotify)]
public sealed class SysInfoNotify : IMessage<SysInfoNotify>, IMessage, IEquatable<SysInfoNotify>, IDeepCloneable<SysInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 4;

	private ErrorCode errorCode_;

	public const int ErrorParamsFieldNumber = 11;

	private static readonly FieldCodec<string> _repeated_errorParams_codec = FieldCodec.ForString(90u);

	private readonly RepeatedField<string> errorParams_ = new RepeatedField<string>();

	public const int IsShowErrorCodeTipsFieldNumber = 14;

	private bool isShowErrorCodeTips_;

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
	public RepeatedField<string> ErrorParams => errorParams_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsShowErrorCodeTips
	{
		get
		{
			return isShowErrorCodeTips_;
		}
		set
		{
			isShowErrorCodeTips_ = value;
		}
	}

	public static SysInfoNotify Create()
	{
		return new SysInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SysInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SysInfoNotify(SysInfoNotify other)
		: this()
	{
		errorCode_ = other.errorCode_;
		errorParams_ = other.errorParams_.Clone();
		isShowErrorCodeTips_ = other.isShowErrorCodeTips_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SysInfoNotify Clone()
	{
		return new SysInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SysInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SysInfoNotify other)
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
		if (!errorParams_.Equals(other.errorParams_))
		{
			return false;
		}
		if (IsShowErrorCodeTips != other.IsShowErrorCodeTips)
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
		num ^= ((object)errorParams_).GetHashCode();
		if (IsShowErrorCodeTips)
		{
			num ^= IsShowErrorCodeTips.GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)ErrorCode);
		}
		errorParams_.WriteTo(ref output, _repeated_errorParams_codec);
		if (IsShowErrorCodeTips)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(IsShowErrorCodeTips);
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
		num += errorParams_.CalculateSize(_repeated_errorParams_codec);
		if (IsShowErrorCodeTips)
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
	public void MergeFrom(SysInfoNotify other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			errorParams_.Add((IEnumerable<string>)other.errorParams_);
			if (other.IsShowErrorCodeTips)
			{
				IsShowErrorCodeTips = other.IsShowErrorCodeTips;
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
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 90u:
				errorParams_.AddEntriesFrom(ref input, _repeated_errorParams_codec);
				break;
			case 112u:
				IsShowErrorCodeTips = input.ReadBool();
				break;
			}
		}
	}
}

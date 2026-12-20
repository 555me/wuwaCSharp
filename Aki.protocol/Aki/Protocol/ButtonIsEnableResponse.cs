using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ButtonIsEnableResponse)]
public sealed class ButtonIsEnableResponse : IMessage<ButtonIsEnableResponse>, IMessage, IEquatable<ButtonIsEnableResponse>, IDeepCloneable<ButtonIsEnableResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 13;

	private ErrorCode errorCode_;

	public const int TypeFieldNumber = 6;

	private ButtonType type_;

	public const int EnableFieldNumber = 15;

	private bool enable_;

	public const int ResultFieldNumber = 12;

	private static readonly FieldCodec<ButtonEnableResult> _repeated_result_codec = FieldCodec.ForMessage<ButtonEnableResult>(98u, ButtonEnableResult.Parser);

	private readonly RepeatedField<ButtonEnableResult> result_ = new RepeatedField<ButtonEnableResult>();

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
	public ButtonType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Enable
	{
		get
		{
			return enable_;
		}
		set
		{
			enable_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ButtonEnableResult> Result => result_;

	public static ButtonIsEnableResponse Create()
	{
		return new ButtonIsEnableResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ButtonIsEnableResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ButtonIsEnableResponse(ButtonIsEnableResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		type_ = other.type_;
		enable_ = other.enable_;
		result_ = other.result_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ButtonIsEnableResponse Clone()
	{
		return new ButtonIsEnableResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ButtonIsEnableResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ButtonIsEnableResponse other)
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
		if (Type != other.Type)
		{
			return false;
		}
		if (Enable != other.Enable)
		{
			return false;
		}
		if (!result_.Equals(other.result_))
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
		if (Type != ButtonType.Home)
		{
			num ^= Type.GetHashCode();
		}
		if (Enable)
		{
			num ^= Enable.GetHashCode();
		}
		num ^= ((object)result_).GetHashCode();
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
		if (Type != ButtonType.Home)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)Type);
		}
		result_.WriteTo(ref output, _repeated_result_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)ErrorCode);
		}
		if (Enable)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(Enable);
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
		if (Type != ButtonType.Home)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Enable)
		{
			num += 2;
		}
		num += result_.CalculateSize(_repeated_result_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ButtonIsEnableResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.Type != ButtonType.Home)
			{
				Type = other.Type;
			}
			if (other.Enable)
			{
				Enable = other.Enable;
			}
			result_.Add((IEnumerable<ButtonEnableResult>)other.result_);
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
				Type = (ButtonType)input.ReadEnum();
				break;
			case 98u:
				result_.AddEntriesFrom(ref input, _repeated_result_codec);
				break;
			case 104u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 120u:
				Enable = input.ReadBool();
				break;
			}
		}
	}
}

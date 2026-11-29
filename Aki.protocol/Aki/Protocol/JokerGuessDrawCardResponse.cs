using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.JokerGuessDrawCardResponse)]
public sealed class JokerGuessDrawCardResponse : IMessage<JokerGuessDrawCardResponse>, IMessage, IEquatable<JokerGuessDrawCardResponse>, IDeepCloneable<JokerGuessDrawCardResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 10;

	private ErrorCode errorCode_;

	public const int CmdFieldNumber = 6;

	private static readonly FieldCodec<JokerGuessOp> _repeated_cmd_codec = FieldCodec.ForMessage<JokerGuessOp>(50u, JokerGuessOp.Parser);

	private readonly RepeatedField<JokerGuessOp> cmd_ = new RepeatedField<JokerGuessOp>();

	public const int DrawCardResultFieldNumber = 9;

	private int drawCardResult_;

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
	public RepeatedField<JokerGuessOp> Cmd => cmd_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DrawCardResult
	{
		get
		{
			return drawCardResult_;
		}
		set
		{
			drawCardResult_ = value;
		}
	}

	public static JokerGuessDrawCardResponse Create()
	{
		return new JokerGuessDrawCardResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessDrawCardResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessDrawCardResponse(JokerGuessDrawCardResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		cmd_ = other.cmd_.Clone();
		drawCardResult_ = other.drawCardResult_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessDrawCardResponse Clone()
	{
		return new JokerGuessDrawCardResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as JokerGuessDrawCardResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JokerGuessDrawCardResponse other)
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
		if (!cmd_.Equals(other.cmd_))
		{
			return false;
		}
		if (DrawCardResult != other.DrawCardResult)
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
		num ^= ((object)cmd_).GetHashCode();
		if (DrawCardResult != 0)
		{
			num ^= DrawCardResult.GetHashCode();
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
		cmd_.WriteTo(ref output, _repeated_cmd_codec);
		if (DrawCardResult != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(DrawCardResult);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)80);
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
		num += cmd_.CalculateSize(_repeated_cmd_codec);
		if (DrawCardResult != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DrawCardResult);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JokerGuessDrawCardResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			cmd_.Add((IEnumerable<JokerGuessOp>)other.cmd_);
			if (other.DrawCardResult != 0)
			{
				DrawCardResult = other.DrawCardResult;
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
			case 50u:
				cmd_.AddEntriesFrom(ref input, _repeated_cmd_codec);
				break;
			case 72u:
				DrawCardResult = input.ReadInt32();
				break;
			case 80u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}

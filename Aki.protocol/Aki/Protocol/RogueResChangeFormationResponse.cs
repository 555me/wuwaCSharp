using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResChangeFormationResponse)]
public sealed class RogueResChangeFormationResponse : IMessage<RogueResChangeFormationResponse>, IMessage, IEquatable<RogueResChangeFormationResponse>, IDeepCloneable<RogueResChangeFormationResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 15;

	private ErrorCode errorCode_;

	public const int RogueResFormationFieldNumber = 9;

	private RogueResFormation rogueResFormation_;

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
	public RogueResFormation RogueResFormation
	{
		get
		{
			return rogueResFormation_;
		}
		set
		{
			rogueResFormation_ = value;
		}
	}

	public static RogueResChangeFormationResponse Create()
	{
		return new RogueResChangeFormationResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResChangeFormationResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResChangeFormationResponse(RogueResChangeFormationResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		rogueResFormation_ = ((other.rogueResFormation_ != null) ? other.rogueResFormation_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResChangeFormationResponse Clone()
	{
		return new RogueResChangeFormationResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResChangeFormationResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResChangeFormationResponse other)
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
		if (!object.Equals(RogueResFormation, other.RogueResFormation))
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
		if (rogueResFormation_ != null)
		{
			num ^= RogueResFormation.GetHashCode();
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
		if (rogueResFormation_ != null)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)RogueResFormation);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)120);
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
		if (rogueResFormation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResFormation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResChangeFormationResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.rogueResFormation_ != null)
		{
			if (rogueResFormation_ == null)
			{
				RogueResFormation = new RogueResFormation();
			}
			RogueResFormation.MergeFrom(other.RogueResFormation);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 74u:
				if (rogueResFormation_ == null)
				{
					RogueResFormation = new RogueResFormation();
				}
				input.ReadMessage((IMessage)(object)RogueResFormation);
				break;
			case 120u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}

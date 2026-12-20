using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FloroRanchPlayGachaResponse)]
public sealed class FloroRanchPlayGachaResponse : IMessage<FloroRanchPlayGachaResponse>, IMessage, IEquatable<FloroRanchPlayGachaResponse>, IDeepCloneable<FloroRanchPlayGachaResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 8;

	private ErrorCode errorCode_;

	public const int UnitFieldNumber = 11;

	private FloroRanchPlayUnit unit_;

	public const int GachaResultFieldNumber = 14;

	private static readonly FieldCodec<FloroRanchPlayUnit> _repeated_gachaResult_codec = FieldCodec.ForMessage<FloroRanchPlayUnit>(114u, FloroRanchPlayUnit.Parser);

	private readonly RepeatedField<FloroRanchPlayUnit> gachaResult_ = new RepeatedField<FloroRanchPlayUnit>();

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
	public FloroRanchPlayUnit Unit
	{
		get
		{
			return unit_;
		}
		set
		{
			unit_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroRanchPlayUnit> GachaResult => gachaResult_;

	public static FloroRanchPlayGachaResponse Create()
	{
		return new FloroRanchPlayGachaResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayGachaResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayGachaResponse(FloroRanchPlayGachaResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		unit_ = ((other.unit_ != null) ? other.unit_.Clone() : null);
		gachaResult_ = other.gachaResult_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayGachaResponse Clone()
	{
		return new FloroRanchPlayGachaResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchPlayGachaResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchPlayGachaResponse other)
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
		if (!object.Equals(Unit, other.Unit))
		{
			return false;
		}
		if (!gachaResult_.Equals(other.gachaResult_))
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
		if (unit_ != null)
		{
			num ^= Unit.GetHashCode();
		}
		num ^= ((object)gachaResult_).GetHashCode();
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
			output.WriteRawTag((byte)64);
			output.WriteEnum((int)ErrorCode);
		}
		if (unit_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)Unit);
		}
		gachaResult_.WriteTo(ref output, _repeated_gachaResult_codec);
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
		if (unit_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Unit);
		}
		num += gachaResult_.CalculateSize(_repeated_gachaResult_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchPlayGachaResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.unit_ != null)
		{
			if (unit_ == null)
			{
				Unit = new FloroRanchPlayUnit();
			}
			Unit.MergeFrom(other.Unit);
		}
		gachaResult_.Add((IEnumerable<FloroRanchPlayUnit>)other.gachaResult_);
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
			case 64u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 90u:
				if (unit_ == null)
				{
					Unit = new FloroRanchPlayUnit();
				}
				input.ReadMessage((IMessage)(object)Unit);
				break;
			case 114u:
				gachaResult_.AddEntriesFrom(ref input, _repeated_gachaResult_codec);
				break;
			}
		}
	}
}

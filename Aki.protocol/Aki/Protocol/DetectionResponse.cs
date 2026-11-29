using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DetectionResponse)]
public sealed class DetectionResponse : IMessage<DetectionResponse>, IMessage, IEquatable<DetectionResponse>, IDeepCloneable<DetectionResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 11;

	private ErrorCode code_;

	public const int DetectionTargetFieldNumber = 14;

	private static readonly FieldCodec<DetectionTarget> _repeated_detectionTarget_codec = FieldCodec.ForMessage<DetectionTarget>(114u, Aki.Protocol.DetectionTarget.Parser);

	private readonly RepeatedField<DetectionTarget> detectionTarget_ = new RepeatedField<DetectionTarget>();

	public const int DetectionConfIdFieldNumber = 4;

	private int detectionConfId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DetectionTarget> DetectionTarget => detectionTarget_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DetectionConfId
	{
		get
		{
			return detectionConfId_;
		}
		set
		{
			detectionConfId_ = value;
		}
	}

	public static DetectionResponse Create()
	{
		return new DetectionResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionResponse(DetectionResponse other)
		: this()
	{
		code_ = other.code_;
		detectionTarget_ = other.detectionTarget_.Clone();
		detectionConfId_ = other.detectionConfId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionResponse Clone()
	{
		return new DetectionResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DetectionResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DetectionResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (!detectionTarget_.Equals(other.detectionTarget_))
		{
			return false;
		}
		if (DetectionConfId != other.DetectionConfId)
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		num ^= ((object)detectionTarget_).GetHashCode();
		if (DetectionConfId != 0)
		{
			num ^= DetectionConfId.GetHashCode();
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
		if (DetectionConfId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(DetectionConfId);
		}
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)Code);
		}
		detectionTarget_.WriteTo(ref output, _repeated_detectionTarget_codec);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		num += detectionTarget_.CalculateSize(_repeated_detectionTarget_codec);
		if (DetectionConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DetectionConfId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DetectionResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			detectionTarget_.Add((IEnumerable<DetectionTarget>)other.detectionTarget_);
			if (other.DetectionConfId != 0)
			{
				DetectionConfId = other.DetectionConfId;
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
				DetectionConfId = input.ReadInt32();
				break;
			case 88u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 114u:
				detectionTarget_.AddEntriesFrom(ref input, _repeated_detectionTarget_codec);
				break;
			}
		}
	}
}

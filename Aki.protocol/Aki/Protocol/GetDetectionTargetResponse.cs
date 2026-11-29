using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GetDetectionTargetResponse)]
public sealed class GetDetectionTargetResponse : IMessage<GetDetectionTargetResponse>, IMessage, IEquatable<GetDetectionTargetResponse>, IDeepCloneable<GetDetectionTargetResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 3;

	private ErrorCode code_;

	public const int DetectionIdFieldNumber = 15;

	private int detectionId_;

	public const int TypeFieldNumber = 14;

	private DetectionType type_;

	public const int DetectionTargetDatasFieldNumber = 6;

	private static readonly FieldCodec<DetectionTargetData> _repeated_detectionTargetDatas_codec = FieldCodec.ForMessage<DetectionTargetData>(50u, DetectionTargetData.Parser);

	private readonly RepeatedField<DetectionTargetData> detectionTargetDatas_ = new RepeatedField<DetectionTargetData>();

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
	public int DetectionId
	{
		get
		{
			return detectionId_;
		}
		set
		{
			detectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionType Type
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
	public RepeatedField<DetectionTargetData> DetectionTargetDatas => detectionTargetDatas_;

	public static GetDetectionTargetResponse Create()
	{
		return new GetDetectionTargetResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetDetectionTargetResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetDetectionTargetResponse(GetDetectionTargetResponse other)
		: this()
	{
		code_ = other.code_;
		detectionId_ = other.detectionId_;
		type_ = other.type_;
		detectionTargetDatas_ = other.detectionTargetDatas_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetDetectionTargetResponse Clone()
	{
		return new GetDetectionTargetResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GetDetectionTargetResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GetDetectionTargetResponse other)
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
		if (DetectionId != other.DetectionId)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (!detectionTargetDatas_.Equals(other.detectionTargetDatas_))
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
		if (DetectionId != 0)
		{
			num ^= DetectionId.GetHashCode();
		}
		if (Type != DetectionType.NormalMonster)
		{
			num ^= Type.GetHashCode();
		}
		num ^= ((object)detectionTargetDatas_).GetHashCode();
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
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)Code);
		}
		detectionTargetDatas_.WriteTo(ref output, _repeated_detectionTargetDatas_codec);
		if (Type != DetectionType.NormalMonster)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)Type);
		}
		if (DetectionId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(DetectionId);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		if (DetectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DetectionId);
		}
		if (Type != DetectionType.NormalMonster)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		num += detectionTargetDatas_.CalculateSize(_repeated_detectionTargetDatas_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GetDetectionTargetResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			if (other.DetectionId != 0)
			{
				DetectionId = other.DetectionId;
			}
			if (other.Type != DetectionType.NormalMonster)
			{
				Type = other.Type;
			}
			detectionTargetDatas_.Add((IEnumerable<DetectionTargetData>)other.detectionTargetDatas_);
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
			case 24u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 50u:
				detectionTargetDatas_.AddEntriesFrom(ref input, _repeated_detectionTargetDatas_codec);
				break;
			case 112u:
				Type = (DetectionType)input.ReadEnum();
				break;
			case 120u:
				DetectionId = input.ReadInt32();
				break;
			}
		}
	}
}

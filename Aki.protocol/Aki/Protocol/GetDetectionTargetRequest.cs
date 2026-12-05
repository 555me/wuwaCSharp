using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GetDetectionTargetRequest)]
public sealed class GetDetectionTargetRequest : IMessage<GetDetectionTargetRequest>, IMessage, IEquatable<GetDetectionTargetRequest>, IDeepCloneable<GetDetectionTargetRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DetectionIdFieldNumber = 6;

	private int detectionId_;

	public const int TypeFieldNumber = 10;

	private DetectionType type_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	public static GetDetectionTargetRequest Create()
	{
		return new GetDetectionTargetRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetDetectionTargetRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetDetectionTargetRequest(GetDetectionTargetRequest other)
		: this()
	{
		detectionId_ = other.detectionId_;
		type_ = other.type_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetDetectionTargetRequest Clone()
	{
		return new GetDetectionTargetRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GetDetectionTargetRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GetDetectionTargetRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DetectionId != other.DetectionId)
		{
			return false;
		}
		if (Type != other.Type)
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
		if (DetectionId != 0)
		{
			num ^= DetectionId.GetHashCode();
		}
		if (Type != DetectionType.NormalMonster)
		{
			num ^= Type.GetHashCode();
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
		if (DetectionId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(DetectionId);
		}
		if (Type != DetectionType.NormalMonster)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)Type);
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
		if (DetectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DetectionId);
		}
		if (Type != DetectionType.NormalMonster)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GetDetectionTargetRequest other)
	{
		if (other != null)
		{
			if (other.DetectionId != 0)
			{
				DetectionId = other.DetectionId;
			}
			if (other.Type != DetectionType.NormalMonster)
			{
				Type = other.Type;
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
			case 48u:
				DetectionId = input.ReadInt32();
				break;
			case 80u:
				Type = (DetectionType)input.ReadEnum();
				break;
			}
		}
	}
}

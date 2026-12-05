using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DetectionRequest)]
public sealed class DetectionRequest : IMessage<DetectionRequest>, IMessage, IEquatable<DetectionRequest>, IDeepCloneable<DetectionRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DetectionTypeFieldNumber = 14;

	private DetectionType detectionType_;

	public const int DetectionIdFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_detectionId_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> detectionId_ = new RepeatedField<int>();

	public const int DetectionConfIdFieldNumber = 10;

	private int detectionConfId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionType DetectionType
	{
		get
		{
			return detectionType_;
		}
		set
		{
			detectionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DetectionId => detectionId_;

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

	public static DetectionRequest Create()
	{
		return new DetectionRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionRequest(DetectionRequest other)
		: this()
	{
		detectionType_ = other.detectionType_;
		detectionId_ = other.detectionId_.Clone();
		detectionConfId_ = other.detectionConfId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionRequest Clone()
	{
		return new DetectionRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DetectionRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DetectionRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DetectionType != other.DetectionType)
		{
			return false;
		}
		if (!detectionId_.Equals(other.detectionId_))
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
		if (DetectionType != DetectionType.NormalMonster)
		{
			num ^= DetectionType.GetHashCode();
		}
		num ^= ((object)detectionId_).GetHashCode();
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
			output.WriteRawTag((byte)80);
			output.WriteInt32(DetectionConfId);
		}
		detectionId_.WriteTo(ref output, _repeated_detectionId_codec);
		if (DetectionType != DetectionType.NormalMonster)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)DetectionType);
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
		if (DetectionType != DetectionType.NormalMonster)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DetectionType);
		}
		num += detectionId_.CalculateSize(_repeated_detectionId_codec);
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
	public void MergeFrom(DetectionRequest other)
	{
		if (other != null)
		{
			if (other.DetectionType != DetectionType.NormalMonster)
			{
				DetectionType = other.DetectionType;
			}
			detectionId_.Add((IEnumerable<int>)other.detectionId_);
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
			case 80u:
				DetectionConfId = input.ReadInt32();
				break;
			case 104u:
			case 106u:
				detectionId_.AddEntriesFrom(ref input, _repeated_detectionId_codec);
				break;
			case 112u:
				DetectionType = (DetectionType)input.ReadEnum();
				break;
			}
		}
	}
}

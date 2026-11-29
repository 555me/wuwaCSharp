using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UseDetectionSkillResponse)]
public sealed class UseDetectionSkillResponse : IMessage<UseDetectionSkillResponse>, IMessage, IEquatable<UseDetectionSkillResponse>, IDeepCloneable<UseDetectionSkillResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 1;

	private ErrorCode code_;

	public const int DetectionEntityPosInfoFieldNumber = 12;

	private static readonly FieldCodec<DetectionEntityPosInfo> _repeated_detectionEntityPosInfo_codec = FieldCodec.ForMessage<DetectionEntityPosInfo>(98u, Aki.Protocol.DetectionEntityPosInfo.Parser);

	private readonly RepeatedField<DetectionEntityPosInfo> detectionEntityPosInfo_ = new RepeatedField<DetectionEntityPosInfo>();

	public const int DetectionSlotIdFieldNumber = 14;

	private long detectionSlotId_;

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
	public RepeatedField<DetectionEntityPosInfo> DetectionEntityPosInfo => detectionEntityPosInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DetectionSlotId
	{
		get
		{
			return detectionSlotId_;
		}
		set
		{
			detectionSlotId_ = value;
		}
	}

	public static UseDetectionSkillResponse Create()
	{
		return new UseDetectionSkillResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseDetectionSkillResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseDetectionSkillResponse(UseDetectionSkillResponse other)
		: this()
	{
		code_ = other.code_;
		detectionEntityPosInfo_ = other.detectionEntityPosInfo_.Clone();
		detectionSlotId_ = other.detectionSlotId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseDetectionSkillResponse Clone()
	{
		return new UseDetectionSkillResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UseDetectionSkillResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UseDetectionSkillResponse other)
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
		if (!detectionEntityPosInfo_.Equals(other.detectionEntityPosInfo_))
		{
			return false;
		}
		if (DetectionSlotId != other.DetectionSlotId)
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
		num ^= ((object)detectionEntityPosInfo_).GetHashCode();
		if (DetectionSlotId != 0L)
		{
			num ^= DetectionSlotId.GetHashCode();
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
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Code);
		}
		detectionEntityPosInfo_.WriteTo(ref output, _repeated_detectionEntityPosInfo_codec);
		if (DetectionSlotId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(DetectionSlotId);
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
		num += detectionEntityPosInfo_.CalculateSize(_repeated_detectionEntityPosInfo_codec);
		if (DetectionSlotId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DetectionSlotId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UseDetectionSkillResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			detectionEntityPosInfo_.Add((IEnumerable<DetectionEntityPosInfo>)other.detectionEntityPosInfo_);
			if (other.DetectionSlotId != 0L)
			{
				DetectionSlotId = other.DetectionSlotId;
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
			case 8u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 98u:
				detectionEntityPosInfo_.AddEntriesFrom(ref input, _repeated_detectionEntityPosInfo_codec);
				break;
			case 112u:
				DetectionSlotId = input.ReadInt64();
				break;
			}
		}
	}
}

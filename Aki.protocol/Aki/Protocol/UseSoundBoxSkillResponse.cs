using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UseSoundBoxSkillResponse)]
public sealed class UseSoundBoxSkillResponse : IMessage<UseSoundBoxSkillResponse>, IMessage, IEquatable<UseSoundBoxSkillResponse>, IDeepCloneable<UseSoundBoxSkillResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 2;

	private ErrorCode code_;

	public const int DetectionEntityPosInfoFieldNumber = 14;

	private DetectionEntityPosInfo detectionEntityPosInfo_;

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
	public DetectionEntityPosInfo DetectionEntityPosInfo
	{
		get
		{
			return detectionEntityPosInfo_;
		}
		set
		{
			detectionEntityPosInfo_ = value;
		}
	}

	public static UseSoundBoxSkillResponse Create()
	{
		return new UseSoundBoxSkillResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSoundBoxSkillResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSoundBoxSkillResponse(UseSoundBoxSkillResponse other)
		: this()
	{
		code_ = other.code_;
		detectionEntityPosInfo_ = ((other.detectionEntityPosInfo_ != null) ? other.detectionEntityPosInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSoundBoxSkillResponse Clone()
	{
		return new UseSoundBoxSkillResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UseSoundBoxSkillResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UseSoundBoxSkillResponse other)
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
		if (!object.Equals(DetectionEntityPosInfo, other.DetectionEntityPosInfo))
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
		if (detectionEntityPosInfo_ != null)
		{
			num ^= DetectionEntityPosInfo.GetHashCode();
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
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Code);
		}
		if (detectionEntityPosInfo_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)DetectionEntityPosInfo);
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
		if (detectionEntityPosInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DetectionEntityPosInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UseSoundBoxSkillResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Code != ErrorCode.Success)
		{
			Code = other.Code;
		}
		if (other.detectionEntityPosInfo_ != null)
		{
			if (detectionEntityPosInfo_ == null)
			{
				DetectionEntityPosInfo = new DetectionEntityPosInfo();
			}
			DetectionEntityPosInfo.MergeFrom(other.DetectionEntityPosInfo);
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
			case 16u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 114u:
				if (detectionEntityPosInfo_ == null)
				{
					DetectionEntityPosInfo = new DetectionEntityPosInfo();
				}
				input.ReadMessage((IMessage)(object)DetectionEntityPosInfo);
				break;
			}
		}
	}
}

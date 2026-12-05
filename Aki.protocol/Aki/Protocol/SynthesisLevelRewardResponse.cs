using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SynthesisLevelRewardResponse)]
public sealed class SynthesisLevelRewardResponse : IMessage<SynthesisLevelRewardResponse>, IMessage, IEquatable<SynthesisLevelRewardResponse>, IDeepCloneable<SynthesisLevelRewardResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 4;

	private ErrorCode code_;

	public const int LevelInfoFieldNumber = 10;

	private SynthesisLevelInfo levelInfo_;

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
	public SynthesisLevelInfo LevelInfo
	{
		get
		{
			return levelInfo_;
		}
		set
		{
			levelInfo_ = value;
		}
	}

	public static SynthesisLevelRewardResponse Create()
	{
		return new SynthesisLevelRewardResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SynthesisLevelRewardResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SynthesisLevelRewardResponse(SynthesisLevelRewardResponse other)
		: this()
	{
		code_ = other.code_;
		levelInfo_ = ((other.levelInfo_ != null) ? other.levelInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SynthesisLevelRewardResponse Clone()
	{
		return new SynthesisLevelRewardResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SynthesisLevelRewardResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SynthesisLevelRewardResponse other)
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
		if (!object.Equals(LevelInfo, other.LevelInfo))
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
		if (levelInfo_ != null)
		{
			num ^= LevelInfo.GetHashCode();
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
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)Code);
		}
		if (levelInfo_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)LevelInfo);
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
		if (levelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LevelInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SynthesisLevelRewardResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Code != ErrorCode.Success)
		{
			Code = other.Code;
		}
		if (other.levelInfo_ != null)
		{
			if (levelInfo_ == null)
			{
				LevelInfo = new SynthesisLevelInfo();
			}
			LevelInfo.MergeFrom(other.LevelInfo);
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
			case 32u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 82u:
				if (levelInfo_ == null)
				{
					LevelInfo = new SynthesisLevelInfo();
				}
				input.ReadMessage((IMessage)(object)LevelInfo);
				break;
			}
		}
	}
}

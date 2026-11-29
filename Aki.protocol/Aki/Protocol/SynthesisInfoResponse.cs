using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SynthesisInfoResponse)]
public sealed class SynthesisInfoResponse : IMessage<SynthesisInfoResponse>, IMessage, IEquatable<SynthesisInfoResponse>, IDeepCloneable<SynthesisInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 11;

	private ErrorCode code_;

	public const int SynthesisInfoListFieldNumber = 3;

	private static readonly FieldCodec<OneSynthesisInfo> _repeated_synthesisInfoList_codec = FieldCodec.ForMessage<OneSynthesisInfo>(26u, OneSynthesisInfo.Parser);

	private readonly RepeatedField<OneSynthesisInfo> synthesisInfoList_ = new RepeatedField<OneSynthesisInfo>();

	public const int SynthesisConfigsFieldNumber = 10;

	private static readonly FieldCodec<OneSynthesisConfig> _repeated_synthesisConfigs_codec = FieldCodec.ForMessage<OneSynthesisConfig>(82u, OneSynthesisConfig.Parser);

	private readonly RepeatedField<OneSynthesisConfig> synthesisConfigs_ = new RepeatedField<OneSynthesisConfig>();

	public const int LevelInfoFieldNumber = 5;

	private SynthesisLevelInfo levelInfo_;

	public const int LimitRefreshTimeFieldNumber = 7;

	private long limitRefreshTime_;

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
	public RepeatedField<OneSynthesisInfo> SynthesisInfoList => synthesisInfoList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OneSynthesisConfig> SynthesisConfigs => synthesisConfigs_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitRefreshTime
	{
		get
		{
			return limitRefreshTime_;
		}
		set
		{
			limitRefreshTime_ = value;
		}
	}

	public static SynthesisInfoResponse Create()
	{
		return new SynthesisInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SynthesisInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SynthesisInfoResponse(SynthesisInfoResponse other)
		: this()
	{
		code_ = other.code_;
		synthesisInfoList_ = other.synthesisInfoList_.Clone();
		synthesisConfigs_ = other.synthesisConfigs_.Clone();
		levelInfo_ = ((other.levelInfo_ != null) ? other.levelInfo_.Clone() : null);
		limitRefreshTime_ = other.limitRefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SynthesisInfoResponse Clone()
	{
		return new SynthesisInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SynthesisInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SynthesisInfoResponse other)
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
		if (!synthesisInfoList_.Equals(other.synthesisInfoList_))
		{
			return false;
		}
		if (!synthesisConfigs_.Equals(other.synthesisConfigs_))
		{
			return false;
		}
		if (!object.Equals(LevelInfo, other.LevelInfo))
		{
			return false;
		}
		if (LimitRefreshTime != other.LimitRefreshTime)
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
		num ^= ((object)synthesisInfoList_).GetHashCode();
		num ^= ((object)synthesisConfigs_).GetHashCode();
		if (levelInfo_ != null)
		{
			num ^= LevelInfo.GetHashCode();
		}
		if (LimitRefreshTime != 0L)
		{
			num ^= LimitRefreshTime.GetHashCode();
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
		synthesisInfoList_.WriteTo(ref output, _repeated_synthesisInfoList_codec);
		if (levelInfo_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)LevelInfo);
		}
		if (LimitRefreshTime != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(LimitRefreshTime);
		}
		synthesisConfigs_.WriteTo(ref output, _repeated_synthesisConfigs_codec);
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)Code);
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
		num += synthesisInfoList_.CalculateSize(_repeated_synthesisInfoList_codec);
		num += synthesisConfigs_.CalculateSize(_repeated_synthesisConfigs_codec);
		if (levelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LevelInfo);
		}
		if (LimitRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitRefreshTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SynthesisInfoResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Code != ErrorCode.Success)
		{
			Code = other.Code;
		}
		synthesisInfoList_.Add((IEnumerable<OneSynthesisInfo>)other.synthesisInfoList_);
		synthesisConfigs_.Add((IEnumerable<OneSynthesisConfig>)other.synthesisConfigs_);
		if (other.levelInfo_ != null)
		{
			if (levelInfo_ == null)
			{
				LevelInfo = new SynthesisLevelInfo();
			}
			LevelInfo.MergeFrom(other.LevelInfo);
		}
		if (other.LimitRefreshTime != 0L)
		{
			LimitRefreshTime = other.LimitRefreshTime;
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
			case 26u:
				synthesisInfoList_.AddEntriesFrom(ref input, _repeated_synthesisInfoList_codec);
				break;
			case 42u:
				if (levelInfo_ == null)
				{
					LevelInfo = new SynthesisLevelInfo();
				}
				input.ReadMessage((IMessage)(object)LevelInfo);
				break;
			case 56u:
				LimitRefreshTime = input.ReadInt64();
				break;
			case 82u:
				synthesisConfigs_.AddEntriesFrom(ref input, _repeated_synthesisConfigs_codec);
				break;
			case 88u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}

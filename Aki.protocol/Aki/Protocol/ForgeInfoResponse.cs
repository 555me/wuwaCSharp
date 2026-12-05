using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ForgeInfoResponse)]
public sealed class ForgeInfoResponse : IMessage<ForgeInfoResponse>, IMessage, IEquatable<ForgeInfoResponse>, IDeepCloneable<ForgeInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 7;

	private ErrorCode code_;

	public const int ForgeInfoListFieldNumber = 13;

	private static readonly FieldCodec<OneForgeInfo> _repeated_forgeInfoList_codec = FieldCodec.ForMessage<OneForgeInfo>(106u, OneForgeInfo.Parser);

	private readonly RepeatedField<OneForgeInfo> forgeInfoList_ = new RepeatedField<OneForgeInfo>();

	public const int ForgeConfigsFieldNumber = 5;

	private static readonly FieldCodec<OneForgeConfig> _repeated_forgeConfigs_codec = FieldCodec.ForMessage<OneForgeConfig>(42u, OneForgeConfig.Parser);

	private readonly RepeatedField<OneForgeConfig> forgeConfigs_ = new RepeatedField<OneForgeConfig>();

	public const int LimitRefreshTimeFieldNumber = 2;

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
	public RepeatedField<OneForgeInfo> ForgeInfoList => forgeInfoList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OneForgeConfig> ForgeConfigs => forgeConfigs_;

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

	public static ForgeInfoResponse Create()
	{
		return new ForgeInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ForgeInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ForgeInfoResponse(ForgeInfoResponse other)
		: this()
	{
		code_ = other.code_;
		forgeInfoList_ = other.forgeInfoList_.Clone();
		forgeConfigs_ = other.forgeConfigs_.Clone();
		limitRefreshTime_ = other.limitRefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ForgeInfoResponse Clone()
	{
		return new ForgeInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ForgeInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ForgeInfoResponse other)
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
		if (!forgeInfoList_.Equals(other.forgeInfoList_))
		{
			return false;
		}
		if (!forgeConfigs_.Equals(other.forgeConfigs_))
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
		num ^= ((object)forgeInfoList_).GetHashCode();
		num ^= ((object)forgeConfigs_).GetHashCode();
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
		if (LimitRefreshTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(LimitRefreshTime);
		}
		forgeConfigs_.WriteTo(ref output, _repeated_forgeConfigs_codec);
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)Code);
		}
		forgeInfoList_.WriteTo(ref output, _repeated_forgeInfoList_codec);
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
		num += forgeInfoList_.CalculateSize(_repeated_forgeInfoList_codec);
		num += forgeConfigs_.CalculateSize(_repeated_forgeConfigs_codec);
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
	public void MergeFrom(ForgeInfoResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			forgeInfoList_.Add((IEnumerable<OneForgeInfo>)other.forgeInfoList_);
			forgeConfigs_.Add((IEnumerable<OneForgeConfig>)other.forgeConfigs_);
			if (other.LimitRefreshTime != 0L)
			{
				LimitRefreshTime = other.LimitRefreshTime;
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
			case 16u:
				LimitRefreshTime = input.ReadInt64();
				break;
			case 42u:
				forgeConfigs_.AddEntriesFrom(ref input, _repeated_forgeConfigs_codec);
				break;
			case 56u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 106u:
				forgeInfoList_.AddEntriesFrom(ref input, _repeated_forgeInfoList_codec);
				break;
			}
		}
	}
}

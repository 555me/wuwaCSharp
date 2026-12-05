using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorOnlineRankRuleIdsNotify)]
public sealed class MotorOnlineRankRuleIdsNotify : IMessage<MotorOnlineRankRuleIdsNotify>, IMessage, IEquatable<MotorOnlineRankRuleIdsNotify>, IDeepCloneable<MotorOnlineRankRuleIdsNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 5;

	private int instId_;

	public const int MotorOnlinePlayerInfoListFieldNumber = 13;

	private static readonly FieldCodec<MotorOnlineParkPlayerRuleInfo> _repeated_motorOnlinePlayerInfoList_codec = FieldCodec.ForMessage<MotorOnlineParkPlayerRuleInfo>(106u, MotorOnlineParkPlayerRuleInfo.Parser);

	private readonly RepeatedField<MotorOnlineParkPlayerRuleInfo> motorOnlinePlayerInfoList_ = new RepeatedField<MotorOnlineParkPlayerRuleInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorOnlineParkPlayerRuleInfo> MotorOnlinePlayerInfoList => motorOnlinePlayerInfoList_;

	public static MotorOnlineRankRuleIdsNotify Create()
	{
		return new MotorOnlineRankRuleIdsNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOnlineRankRuleIdsNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOnlineRankRuleIdsNotify(MotorOnlineRankRuleIdsNotify other)
		: this()
	{
		instId_ = other.instId_;
		motorOnlinePlayerInfoList_ = other.motorOnlinePlayerInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOnlineRankRuleIdsNotify Clone()
	{
		return new MotorOnlineRankRuleIdsNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorOnlineRankRuleIdsNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorOnlineRankRuleIdsNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (!motorOnlinePlayerInfoList_.Equals(other.motorOnlinePlayerInfoList_))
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		num ^= ((object)motorOnlinePlayerInfoList_).GetHashCode();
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
		if (InstId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(InstId);
		}
		motorOnlinePlayerInfoList_.WriteTo(ref output, _repeated_motorOnlinePlayerInfoList_codec);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		num += motorOnlinePlayerInfoList_.CalculateSize(_repeated_motorOnlinePlayerInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorOnlineRankRuleIdsNotify other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			motorOnlinePlayerInfoList_.Add((IEnumerable<MotorOnlineParkPlayerRuleInfo>)other.motorOnlinePlayerInfoList_);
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
			case 40u:
				InstId = input.ReadInt32();
				break;
			case 106u:
				motorOnlinePlayerInfoList_.AddEntriesFrom(ref input, _repeated_motorOnlinePlayerInfoList_codec);
				break;
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AchievementInfoResponse)]
public sealed class AchievementInfoResponse : IMessage<AchievementInfoResponse>, IMessage, IEquatable<AchievementInfoResponse>, IDeepCloneable<AchievementInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AchievementGroupInfoListFieldNumber = 12;

	private static readonly FieldCodec<AchievementGroupInfo> _repeated_achievementGroupInfoList_codec = FieldCodec.ForMessage<AchievementGroupInfo>(98u, AchievementGroupInfo.Parser);

	private readonly RepeatedField<AchievementGroupInfo> achievementGroupInfoList_ = new RepeatedField<AchievementGroupInfo>();

	public const int StarCountFieldNumber = 10;

	private int starCount_;

	public const int FinishCountFieldNumber = 2;

	private int finishCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AchievementGroupInfo> AchievementGroupInfoList => achievementGroupInfoList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StarCount
	{
		get
		{
			return starCount_;
		}
		set
		{
			starCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FinishCount
	{
		get
		{
			return finishCount_;
		}
		set
		{
			finishCount_ = value;
		}
	}

	public static AchievementInfoResponse Create()
	{
		return new AchievementInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementInfoResponse(AchievementInfoResponse other)
		: this()
	{
		achievementGroupInfoList_ = other.achievementGroupInfoList_.Clone();
		starCount_ = other.starCount_;
		finishCount_ = other.finishCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementInfoResponse Clone()
	{
		return new AchievementInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AchievementInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AchievementInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!achievementGroupInfoList_.Equals(other.achievementGroupInfoList_))
		{
			return false;
		}
		if (StarCount != other.StarCount)
		{
			return false;
		}
		if (FinishCount != other.FinishCount)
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
		num ^= ((object)achievementGroupInfoList_).GetHashCode();
		if (StarCount != 0)
		{
			num ^= StarCount.GetHashCode();
		}
		if (FinishCount != 0)
		{
			num ^= FinishCount.GetHashCode();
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
		if (FinishCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(FinishCount);
		}
		if (StarCount != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(StarCount);
		}
		achievementGroupInfoList_.WriteTo(ref output, _repeated_achievementGroupInfoList_codec);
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
		num += achievementGroupInfoList_.CalculateSize(_repeated_achievementGroupInfoList_codec);
		if (StarCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarCount);
		}
		if (FinishCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FinishCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AchievementInfoResponse other)
	{
		if (other != null)
		{
			achievementGroupInfoList_.Add((IEnumerable<AchievementGroupInfo>)other.achievementGroupInfoList_);
			if (other.StarCount != 0)
			{
				StarCount = other.StarCount;
			}
			if (other.FinishCount != 0)
			{
				FinishCount = other.FinishCount;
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
				FinishCount = input.ReadInt32();
				break;
			case 80u:
				StarCount = input.ReadInt32();
				break;
			case 98u:
				achievementGroupInfoList_.AddEntriesFrom(ref input, _repeated_achievementGroupInfoList_codec);
				break;
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PublicBabelTowerChallengeInfo : IMessage<PublicBabelTowerChallengeInfo>, IMessage, IEquatable<PublicBabelTowerChallengeInfo>, IDeepCloneable<PublicBabelTowerChallengeInfo>, IBufferMessage
{
	private static readonly MessageParser<PublicBabelTowerChallengeInfo> _parser = new MessageParser<PublicBabelTowerChallengeInfo>((Func<PublicBabelTowerChallengeInfo>)(() => new PublicBabelTowerChallengeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 1;

	private int challengeId_;

	public const int StarFieldNumber = 2;

	private int star_;

	public const int UseTimeFieldNumber = 3;

	private int useTime_;

	public const int BabelPassRoleInfosFieldNumber = 4;

	private static readonly FieldCodec<BabelPassRoleInfo> _repeated_babelPassRoleInfos_codec = FieldCodec.ForMessage<BabelPassRoleInfo>(34u, BabelPassRoleInfo.Parser);

	private readonly RepeatedField<BabelPassRoleInfo> babelPassRoleInfos_ = new RepeatedField<BabelPassRoleInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PublicBabelTowerChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChallengeId
	{
		get
		{
			return challengeId_;
		}
		set
		{
			challengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Star
	{
		get
		{
			return star_;
		}
		set
		{
			star_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UseTime
	{
		get
		{
			return useTime_;
		}
		set
		{
			useTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BabelPassRoleInfo> BabelPassRoleInfos => babelPassRoleInfos_;

	public static PublicBabelTowerChallengeInfo Create()
	{
		return new PublicBabelTowerChallengeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicBabelTowerChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicBabelTowerChallengeInfo(PublicBabelTowerChallengeInfo other)
		: this()
	{
		challengeId_ = other.challengeId_;
		star_ = other.star_;
		useTime_ = other.useTime_;
		babelPassRoleInfos_ = other.babelPassRoleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicBabelTowerChallengeInfo Clone()
	{
		return new PublicBabelTowerChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PublicBabelTowerChallengeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PublicBabelTowerChallengeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (Star != other.Star)
		{
			return false;
		}
		if (UseTime != other.UseTime)
		{
			return false;
		}
		if (!babelPassRoleInfos_.Equals(other.babelPassRoleInfos_))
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
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (UseTime != 0)
		{
			num ^= UseTime.GetHashCode();
		}
		num ^= ((object)babelPassRoleInfos_).GetHashCode();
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
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ChallengeId);
		}
		if (Star != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Star);
		}
		if (UseTime != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(UseTime);
		}
		babelPassRoleInfos_.WriteTo(ref output, _repeated_babelPassRoleInfos_codec);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (UseTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseTime);
		}
		num += babelPassRoleInfos_.CalculateSize(_repeated_babelPassRoleInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PublicBabelTowerChallengeInfo other)
	{
		if (other != null)
		{
			if (other.ChallengeId != 0)
			{
				ChallengeId = other.ChallengeId;
			}
			if (other.Star != 0)
			{
				Star = other.Star;
			}
			if (other.UseTime != 0)
			{
				UseTime = other.UseTime;
			}
			babelPassRoleInfos_.Add((IEnumerable<BabelPassRoleInfo>)other.babelPassRoleInfos_);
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
				ChallengeId = input.ReadInt32();
				break;
			case 16u:
				Star = input.ReadInt32();
				break;
			case 24u:
				UseTime = input.ReadInt32();
				break;
			case 34u:
				babelPassRoleInfos_.AddEntriesFrom(ref input, _repeated_babelPassRoleInfos_codec);
				break;
			}
		}
	}
}

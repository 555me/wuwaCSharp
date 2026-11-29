using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AbyssChallengeResultPlayerInfo : IMessage<AbyssChallengeResultPlayerInfo>, IMessage, IEquatable<AbyssChallengeResultPlayerInfo>, IDeepCloneable<AbyssChallengeResultPlayerInfo>, IBufferMessage
{
	private static readonly MessageParser<AbyssChallengeResultPlayerInfo> _parser = new MessageParser<AbyssChallengeResultPlayerInfo>((Func<AbyssChallengeResultPlayerInfo>)(() => new AbyssChallengeResultPlayerInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 1;

	private int playerId_;

	public const int LikeCountFieldNumber = 2;

	private int likeCount_;

	public const int RoleInfosFieldNumber = 4;

	private static readonly FieldCodec<AbyssChallengeResultRoleInfo> _repeated_roleInfos_codec = FieldCodec.ForMessage<AbyssChallengeResultRoleInfo>(34u, AbyssChallengeResultRoleInfo.Parser);

	private readonly RepeatedField<AbyssChallengeResultRoleInfo> roleInfos_ = new RepeatedField<AbyssChallengeResultRoleInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AbyssChallengeResultPlayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LikeCount
	{
		get
		{
			return likeCount_;
		}
		set
		{
			likeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AbyssChallengeResultRoleInfo> RoleInfos => roleInfos_;

	public static AbyssChallengeResultPlayerInfo Create()
	{
		return new AbyssChallengeResultPlayerInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeResultPlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeResultPlayerInfo(AbyssChallengeResultPlayerInfo other)
		: this()
	{
		playerId_ = other.playerId_;
		likeCount_ = other.likeCount_;
		roleInfos_ = other.roleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeResultPlayerInfo Clone()
	{
		return new AbyssChallengeResultPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssChallengeResultPlayerInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssChallengeResultPlayerInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (LikeCount != other.LikeCount)
		{
			return false;
		}
		if (!roleInfos_.Equals(other.roleInfos_))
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (LikeCount != 0)
		{
			num ^= LikeCount.GetHashCode();
		}
		num ^= ((object)roleInfos_).GetHashCode();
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
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PlayerId);
		}
		if (LikeCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LikeCount);
		}
		roleInfos_.WriteTo(ref output, _repeated_roleInfos_codec);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (LikeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LikeCount);
		}
		num += roleInfos_.CalculateSize(_repeated_roleInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssChallengeResultPlayerInfo other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.LikeCount != 0)
			{
				LikeCount = other.LikeCount;
			}
			roleInfos_.Add((IEnumerable<AbyssChallengeResultRoleInfo>)other.roleInfos_);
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
				PlayerId = input.ReadInt32();
				break;
			case 16u:
				LikeCount = input.ReadInt32();
				break;
			case 34u:
				roleInfos_.AddEntriesFrom(ref input, _repeated_roleInfos_codec);
				break;
			}
		}
	}
}

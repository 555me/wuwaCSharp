using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TeamChallengeInfo : IMessage<TeamChallengeInfo>, IMessage, IEquatable<TeamChallengeInfo>, IDeepCloneable<TeamChallengeInfo>, IBufferMessage
{
	private static readonly MessageParser<TeamChallengeInfo> _parser = new MessageParser<TeamChallengeInfo>((Func<TeamChallengeInfo>)(() => new TeamChallengeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoleSaveInfosFieldNumber = 1;

	private static readonly FieldCodec<RoleSaveInfo> _repeated_roleSaveInfos_codec = FieldCodec.ForMessage<RoleSaveInfo>(10u, RoleSaveInfo.Parser);

	private readonly RepeatedField<RoleSaveInfo> roleSaveInfos_ = new RepeatedField<RoleSaveInfo>();

	public const int BuffIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_buffIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> buffIds_ = new RepeatedField<int>();

	public const int LastMonsterInfoPreviewFieldNumber = 3;

	private MonsterInfoPreview lastMonsterInfoPreview_;

	public const int TeamScoreFieldNumber = 4;

	private int teamScore_;

	public const int BurnRoleIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_burnRoleIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> burnRoleIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TeamChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleSaveInfo> RoleSaveInfos => roleSaveInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BuffIds => buffIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterInfoPreview LastMonsterInfoPreview
	{
		get
		{
			return lastMonsterInfoPreview_;
		}
		set
		{
			lastMonsterInfoPreview_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TeamScore
	{
		get
		{
			return teamScore_;
		}
		set
		{
			teamScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BurnRoleIds => burnRoleIds_;

	public static TeamChallengeInfo Create()
	{
		return new TeamChallengeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamChallengeInfo(TeamChallengeInfo other)
		: this()
	{
		roleSaveInfos_ = other.roleSaveInfos_.Clone();
		buffIds_ = other.buffIds_.Clone();
		lastMonsterInfoPreview_ = ((other.lastMonsterInfoPreview_ != null) ? other.lastMonsterInfoPreview_.Clone() : null);
		teamScore_ = other.teamScore_;
		burnRoleIds_ = other.burnRoleIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamChallengeInfo Clone()
	{
		return new TeamChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TeamChallengeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TeamChallengeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roleSaveInfos_.Equals(other.roleSaveInfos_))
		{
			return false;
		}
		if (!buffIds_.Equals(other.buffIds_))
		{
			return false;
		}
		if (!object.Equals(LastMonsterInfoPreview, other.LastMonsterInfoPreview))
		{
			return false;
		}
		if (TeamScore != other.TeamScore)
		{
			return false;
		}
		if (!burnRoleIds_.Equals(other.burnRoleIds_))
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
		num ^= ((object)roleSaveInfos_).GetHashCode();
		num ^= ((object)buffIds_).GetHashCode();
		if (lastMonsterInfoPreview_ != null)
		{
			num ^= LastMonsterInfoPreview.GetHashCode();
		}
		if (TeamScore != 0)
		{
			num ^= TeamScore.GetHashCode();
		}
		num ^= ((object)burnRoleIds_).GetHashCode();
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
		roleSaveInfos_.WriteTo(ref output, _repeated_roleSaveInfos_codec);
		buffIds_.WriteTo(ref output, _repeated_buffIds_codec);
		if (lastMonsterInfoPreview_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)LastMonsterInfoPreview);
		}
		if (TeamScore != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TeamScore);
		}
		burnRoleIds_.WriteTo(ref output, _repeated_burnRoleIds_codec);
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
		num += roleSaveInfos_.CalculateSize(_repeated_roleSaveInfos_codec);
		num += buffIds_.CalculateSize(_repeated_buffIds_codec);
		if (lastMonsterInfoPreview_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LastMonsterInfoPreview);
		}
		if (TeamScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamScore);
		}
		num += burnRoleIds_.CalculateSize(_repeated_burnRoleIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TeamChallengeInfo other)
	{
		if (other == null)
		{
			return;
		}
		roleSaveInfos_.Add((IEnumerable<RoleSaveInfo>)other.roleSaveInfos_);
		buffIds_.Add((IEnumerable<int>)other.buffIds_);
		if (other.lastMonsterInfoPreview_ != null)
		{
			if (lastMonsterInfoPreview_ == null)
			{
				LastMonsterInfoPreview = new MonsterInfoPreview();
			}
			LastMonsterInfoPreview.MergeFrom(other.LastMonsterInfoPreview);
		}
		if (other.TeamScore != 0)
		{
			TeamScore = other.TeamScore;
		}
		burnRoleIds_.Add((IEnumerable<int>)other.burnRoleIds_);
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
			case 10u:
				roleSaveInfos_.AddEntriesFrom(ref input, _repeated_roleSaveInfos_codec);
				break;
			case 16u:
			case 18u:
				buffIds_.AddEntriesFrom(ref input, _repeated_buffIds_codec);
				break;
			case 26u:
				if (lastMonsterInfoPreview_ == null)
				{
					LastMonsterInfoPreview = new MonsterInfoPreview();
				}
				input.ReadMessage((IMessage)(object)LastMonsterInfoPreview);
				break;
			case 32u:
				TeamScore = input.ReadInt32();
				break;
			case 40u:
			case 42u:
				burnRoleIds_.AddEntriesFrom(ref input, _repeated_burnRoleIds_codec);
				break;
			}
		}
	}
}

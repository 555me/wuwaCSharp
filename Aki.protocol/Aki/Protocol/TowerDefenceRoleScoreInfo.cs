using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TowerDefenceRoleScoreInfo : IMessage<TowerDefenceRoleScoreInfo>, IMessage, IEquatable<TowerDefenceRoleScoreInfo>, IDeepCloneable<TowerDefenceRoleScoreInfo>, IBufferMessage
{
	private static readonly MessageParser<TowerDefenceRoleScoreInfo> _parser = new MessageParser<TowerDefenceRoleScoreInfo>((Func<TowerDefenceRoleScoreInfo>)(() => new TowerDefenceRoleScoreInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ScoreListFieldNumber = 1;

	private static readonly FieldCodec<TowerDefenceBattleScoreInfo> _repeated_scoreList_codec = FieldCodec.ForMessage<TowerDefenceBattleScoreInfo>(10u, TowerDefenceBattleScoreInfo.Parser);

	private readonly RepeatedField<TowerDefenceBattleScoreInfo> scoreList_ = new RepeatedField<TowerDefenceBattleScoreInfo>();

	public const int RoleIdFieldNumber = 2;

	private int roleId_;

	public const int PlayerIdFieldNumber = 3;

	private int playerId_;

	public const int TitleFieldNumber = 5;

	private int title_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TowerDefenceRoleScoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TowerDefenceBattleScoreInfo> ScoreList => scoreList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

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
	public int Title
	{
		get
		{
			return title_;
		}
		set
		{
			title_ = value;
		}
	}

	public static TowerDefenceRoleScoreInfo Create()
	{
		return new TowerDefenceRoleScoreInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceRoleScoreInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceRoleScoreInfo(TowerDefenceRoleScoreInfo other)
		: this()
	{
		scoreList_ = other.scoreList_.Clone();
		roleId_ = other.roleId_;
		playerId_ = other.playerId_;
		title_ = other.title_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceRoleScoreInfo Clone()
	{
		return new TowerDefenceRoleScoreInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerDefenceRoleScoreInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerDefenceRoleScoreInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!scoreList_.Equals(other.scoreList_))
		{
			return false;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (Title != other.Title)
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
		num ^= ((object)scoreList_).GetHashCode();
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (Title != 0)
		{
			num ^= Title.GetHashCode();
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
		scoreList_.WriteTo(ref output, _repeated_scoreList_codec);
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RoleId);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(PlayerId);
		}
		if (Title != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Title);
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
		num += scoreList_.CalculateSize(_repeated_scoreList_codec);
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (Title != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Title);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerDefenceRoleScoreInfo other)
	{
		if (other != null)
		{
			scoreList_.Add((IEnumerable<TowerDefenceBattleScoreInfo>)other.scoreList_);
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.Title != 0)
			{
				Title = other.Title;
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
			case 10u:
				scoreList_.AddEntriesFrom(ref input, _repeated_scoreList_codec);
				break;
			case 16u:
				RoleId = input.ReadInt32();
				break;
			case 24u:
				PlayerId = input.ReadInt32();
				break;
			case 40u:
				Title = input.ReadInt32();
				break;
			}
		}
	}
}

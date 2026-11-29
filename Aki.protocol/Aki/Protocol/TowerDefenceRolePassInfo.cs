using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TowerDefenceRolePassInfo : IMessage<TowerDefenceRolePassInfo>, IMessage, IEquatable<TowerDefenceRolePassInfo>, IDeepCloneable<TowerDefenceRolePassInfo>, IBufferMessage
{
	private static readonly MessageParser<TowerDefenceRolePassInfo> _parser = new MessageParser<TowerDefenceRolePassInfo>((Func<TowerDefenceRolePassInfo>)(() => new TowerDefenceRolePassInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoleSkinIdFieldNumber = 1;

	private int roleSkinId_;

	public const int RoleLevelFieldNumber = 2;

	private int roleLevel_;

	public const int PhantomIdFieldNumber = 3;

	private int phantomId_;

	public const int TitleFieldNumber = 4;

	private int title_;

	public const int ScoreListFieldNumber = 5;

	private static readonly FieldCodec<TowerDefenceBattleScoreInfo> _repeated_scoreList_codec = FieldCodec.ForMessage<TowerDefenceBattleScoreInfo>(42u, TowerDefenceBattleScoreInfo.Parser);

	private readonly RepeatedField<TowerDefenceBattleScoreInfo> scoreList_ = new RepeatedField<TowerDefenceBattleScoreInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TowerDefenceRolePassInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleSkinId
	{
		get
		{
			return roleSkinId_;
		}
		set
		{
			roleSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleLevel
	{
		get
		{
			return roleLevel_;
		}
		set
		{
			roleLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomId
	{
		get
		{
			return phantomId_;
		}
		set
		{
			phantomId_ = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TowerDefenceBattleScoreInfo> ScoreList => scoreList_;

	public static TowerDefenceRolePassInfo Create()
	{
		return new TowerDefenceRolePassInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceRolePassInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceRolePassInfo(TowerDefenceRolePassInfo other)
		: this()
	{
		roleSkinId_ = other.roleSkinId_;
		roleLevel_ = other.roleLevel_;
		phantomId_ = other.phantomId_;
		title_ = other.title_;
		scoreList_ = other.scoreList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceRolePassInfo Clone()
	{
		return new TowerDefenceRolePassInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerDefenceRolePassInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerDefenceRolePassInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleSkinId != other.RoleSkinId)
		{
			return false;
		}
		if (RoleLevel != other.RoleLevel)
		{
			return false;
		}
		if (PhantomId != other.PhantomId)
		{
			return false;
		}
		if (Title != other.Title)
		{
			return false;
		}
		if (!scoreList_.Equals(other.scoreList_))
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
		if (RoleSkinId != 0)
		{
			num ^= RoleSkinId.GetHashCode();
		}
		if (RoleLevel != 0)
		{
			num ^= RoleLevel.GetHashCode();
		}
		if (PhantomId != 0)
		{
			num ^= PhantomId.GetHashCode();
		}
		if (Title != 0)
		{
			num ^= Title.GetHashCode();
		}
		num ^= ((object)scoreList_).GetHashCode();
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
		if (RoleSkinId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleSkinId);
		}
		if (RoleLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RoleLevel);
		}
		if (PhantomId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(PhantomId);
		}
		if (Title != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Title);
		}
		scoreList_.WriteTo(ref output, _repeated_scoreList_codec);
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
		if (RoleSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleSkinId);
		}
		if (RoleLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleLevel);
		}
		if (PhantomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomId);
		}
		if (Title != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Title);
		}
		num += scoreList_.CalculateSize(_repeated_scoreList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerDefenceRolePassInfo other)
	{
		if (other != null)
		{
			if (other.RoleSkinId != 0)
			{
				RoleSkinId = other.RoleSkinId;
			}
			if (other.RoleLevel != 0)
			{
				RoleLevel = other.RoleLevel;
			}
			if (other.PhantomId != 0)
			{
				PhantomId = other.PhantomId;
			}
			if (other.Title != 0)
			{
				Title = other.Title;
			}
			scoreList_.Add((IEnumerable<TowerDefenceBattleScoreInfo>)other.scoreList_);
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
				RoleSkinId = input.ReadInt32();
				break;
			case 16u:
				RoleLevel = input.ReadInt32();
				break;
			case 24u:
				PhantomId = input.ReadInt32();
				break;
			case 32u:
				Title = input.ReadInt32();
				break;
			case 42u:
				scoreList_.AddEntriesFrom(ref input, _repeated_scoreList_codec);
				break;
			}
		}
	}
}

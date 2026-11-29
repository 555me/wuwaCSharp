using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BossPilingLevelInfo : IMessage<BossPilingLevelInfo>, IMessage, IEquatable<BossPilingLevelInfo>, IDeepCloneable<BossPilingLevelInfo>, IBufferMessage
{
	private static readonly MessageParser<BossPilingLevelInfo> _parser = new MessageParser<BossPilingLevelInfo>((Func<BossPilingLevelInfo>)(() => new BossPilingLevelInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int UnlockTimeFieldNumber = 2;

	private long unlockTime_;

	public const int BossHpNumFieldNumber = 3;

	private int bossHpNum_;

	public const int SelectRoleIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_selectRoleIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> selectRoleIds_ = new RepeatedField<int>();

	public const int SkillBranchIdFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_skillBranchId_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> skillBranchId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BossPilingLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UnlockTime
	{
		get
		{
			return unlockTime_;
		}
		set
		{
			unlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BossHpNum
	{
		get
		{
			return bossHpNum_;
		}
		set
		{
			bossHpNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SelectRoleIds => selectRoleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkillBranchId => skillBranchId_;

	public static BossPilingLevelInfo Create()
	{
		return new BossPilingLevelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingLevelInfo(BossPilingLevelInfo other)
		: this()
	{
		id_ = other.id_;
		unlockTime_ = other.unlockTime_;
		bossHpNum_ = other.bossHpNum_;
		selectRoleIds_ = other.selectRoleIds_.Clone();
		skillBranchId_ = other.skillBranchId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingLevelInfo Clone()
	{
		return new BossPilingLevelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BossPilingLevelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BossPilingLevelInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (BossHpNum != other.BossHpNum)
		{
			return false;
		}
		if (!selectRoleIds_.Equals(other.selectRoleIds_))
		{
			return false;
		}
		if (!skillBranchId_.Equals(other.skillBranchId_))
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (BossHpNum != 0)
		{
			num ^= BossHpNum.GetHashCode();
		}
		num ^= ((object)selectRoleIds_).GetHashCode();
		num ^= ((object)skillBranchId_).GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(UnlockTime);
		}
		if (BossHpNum != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(BossHpNum);
		}
		selectRoleIds_.WriteTo(ref output, _repeated_selectRoleIds_codec);
		skillBranchId_.WriteTo(ref output, _repeated_skillBranchId_codec);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (BossHpNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossHpNum);
		}
		num += selectRoleIds_.CalculateSize(_repeated_selectRoleIds_codec);
		num += skillBranchId_.CalculateSize(_repeated_skillBranchId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BossPilingLevelInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
			}
			if (other.BossHpNum != 0)
			{
				BossHpNum = other.BossHpNum;
			}
			selectRoleIds_.Add((IEnumerable<int>)other.selectRoleIds_);
			skillBranchId_.Add((IEnumerable<int>)other.skillBranchId_);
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
				Id = input.ReadInt32();
				break;
			case 16u:
				UnlockTime = input.ReadInt64();
				break;
			case 24u:
				BossHpNum = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				selectRoleIds_.AddEntriesFrom(ref input, _repeated_selectRoleIds_codec);
				break;
			case 40u:
			case 42u:
				skillBranchId_.AddEntriesFrom(ref input, _repeated_skillBranchId_codec);
				break;
			}
		}
	}
}

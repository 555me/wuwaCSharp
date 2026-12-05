using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleCardGroupInfo : IMessage<PhantomBattleCardGroupInfo>, IMessage, IEquatable<PhantomBattleCardGroupInfo>, IDeepCloneable<PhantomBattleCardGroupInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleCardGroupInfo> _parser = new MessageParser<PhantomBattleCardGroupInfo>((Func<PhantomBattleCardGroupInfo>)(() => new PhantomBattleCardGroupInfo()));

	private UnknownFieldSet _unknownFields;

	public const int NameFieldNumber = 1;

	private string name_ = "";

	public const int EquipCardIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_equipCardIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> equipCardIds_ = new RepeatedField<int>();

	public const int CanUseFieldNumber = 3;

	private bool canUse_;

	public const int LastUseChallengeIdFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_lastUseChallengeId_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> lastUseChallengeId_ = new RepeatedField<int>();

	public const int IndexFieldNumber = 5;

	private int index_;

	public const int SkillUnlockInfosFieldNumber = 6;

	private static readonly FieldCodec<PhantomBattleCardSkillUnlockInfo> _repeated_skillUnlockInfos_codec = FieldCodec.ForMessage<PhantomBattleCardSkillUnlockInfo>(50u, PhantomBattleCardSkillUnlockInfo.Parser);

	private readonly RepeatedField<PhantomBattleCardSkillUnlockInfo> skillUnlockInfos_ = new RepeatedField<PhantomBattleCardSkillUnlockInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleCardGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> EquipCardIds => equipCardIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanUse
	{
		get
		{
			return canUse_;
		}
		set
		{
			canUse_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LastUseChallengeId => lastUseChallengeId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleCardSkillUnlockInfo> SkillUnlockInfos => skillUnlockInfos_;

	public static PhantomBattleCardGroupInfo Create()
	{
		return new PhantomBattleCardGroupInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardGroupInfo(PhantomBattleCardGroupInfo other)
		: this()
	{
		name_ = other.name_;
		equipCardIds_ = other.equipCardIds_.Clone();
		canUse_ = other.canUse_;
		lastUseChallengeId_ = other.lastUseChallengeId_.Clone();
		index_ = other.index_;
		skillUnlockInfos_ = other.skillUnlockInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardGroupInfo Clone()
	{
		return new PhantomBattleCardGroupInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCardGroupInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCardGroupInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (!equipCardIds_.Equals(other.equipCardIds_))
		{
			return false;
		}
		if (CanUse != other.CanUse)
		{
			return false;
		}
		if (!lastUseChallengeId_.Equals(other.lastUseChallengeId_))
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (!skillUnlockInfos_.Equals(other.skillUnlockInfos_))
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		num ^= ((object)equipCardIds_).GetHashCode();
		if (CanUse)
		{
			num ^= CanUse.GetHashCode();
		}
		num ^= ((object)lastUseChallengeId_).GetHashCode();
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		num ^= ((object)skillUnlockInfos_).GetHashCode();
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
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(Name);
		}
		equipCardIds_.WriteTo(ref output, _repeated_equipCardIds_codec);
		if (CanUse)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(CanUse);
		}
		lastUseChallengeId_.WriteTo(ref output, _repeated_lastUseChallengeId_codec);
		if (Index != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Index);
		}
		skillUnlockInfos_.WriteTo(ref output, _repeated_skillUnlockInfos_codec);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		num += equipCardIds_.CalculateSize(_repeated_equipCardIds_codec);
		if (CanUse)
		{
			num += 2;
		}
		num += lastUseChallengeId_.CalculateSize(_repeated_lastUseChallengeId_codec);
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		num += skillUnlockInfos_.CalculateSize(_repeated_skillUnlockInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleCardGroupInfo other)
	{
		if (other != null)
		{
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			equipCardIds_.Add((IEnumerable<int>)other.equipCardIds_);
			if (other.CanUse)
			{
				CanUse = other.CanUse;
			}
			lastUseChallengeId_.Add((IEnumerable<int>)other.lastUseChallengeId_);
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			skillUnlockInfos_.Add((IEnumerable<PhantomBattleCardSkillUnlockInfo>)other.skillUnlockInfos_);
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
				Name = input.ReadString();
				break;
			case 16u:
			case 18u:
				equipCardIds_.AddEntriesFrom(ref input, _repeated_equipCardIds_codec);
				break;
			case 24u:
				CanUse = input.ReadBool();
				break;
			case 32u:
			case 34u:
				lastUseChallengeId_.AddEntriesFrom(ref input, _repeated_lastUseChallengeId_codec);
				break;
			case 40u:
				Index = input.ReadInt32();
				break;
			case 50u:
				skillUnlockInfos_.AddEntriesFrom(ref input, _repeated_skillUnlockInfos_codec);
				break;
			}
		}
	}
}

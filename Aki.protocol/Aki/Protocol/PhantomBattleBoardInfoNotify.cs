using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleBoardInfoNotify)]
public sealed class PhantomBattleBoardInfoNotify : IMessage<PhantomBattleBoardInfoNotify>, IMessage, IEquatable<PhantomBattleBoardInfoNotify>, IDeepCloneable<PhantomBattleBoardInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 14;

	private int challengeId_;

	public const int PhantomBattleFighterInfoFieldNumber = 3;

	private static readonly FieldCodec<PhantomBattleFighterInfo> _repeated_phantomBattleFighterInfo_codec = FieldCodec.ForMessage<PhantomBattleFighterInfo>(26u, Aki.Protocol.PhantomBattleFighterInfo.Parser);

	private readonly RepeatedField<PhantomBattleFighterInfo> phantomBattleFighterInfo_ = new RepeatedField<PhantomBattleFighterInfo>();

	public const int PhantomBattleGamerFourCTaskInfoFieldNumber = 9;

	private static readonly FieldCodec<PhantomBattleGamerFourCTaskInfo> _repeated_phantomBattleGamerFourCTaskInfo_codec = FieldCodec.ForMessage<PhantomBattleGamerFourCTaskInfo>(74u, Aki.Protocol.PhantomBattleGamerFourCTaskInfo.Parser);

	private readonly RepeatedField<PhantomBattleGamerFourCTaskInfo> phantomBattleGamerFourCTaskInfo_ = new RepeatedField<PhantomBattleGamerFourCTaskInfo>();

	public const int NpcAreaCardSkillUnlockFieldNumber = 15;

	private bool npcAreaCardSkillUnlock_;

	public const int PlayerAreaCardSkillUnlockFieldNumber = 2;

	private bool playerAreaCardSkillUnlock_;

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
	public RepeatedField<PhantomBattleFighterInfo> PhantomBattleFighterInfo => phantomBattleFighterInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleGamerFourCTaskInfo> PhantomBattleGamerFourCTaskInfo => phantomBattleGamerFourCTaskInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NpcAreaCardSkillUnlock
	{
		get
		{
			return npcAreaCardSkillUnlock_;
		}
		set
		{
			npcAreaCardSkillUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PlayerAreaCardSkillUnlock
	{
		get
		{
			return playerAreaCardSkillUnlock_;
		}
		set
		{
			playerAreaCardSkillUnlock_ = value;
		}
	}

	public static PhantomBattleBoardInfoNotify Create()
	{
		return new PhantomBattleBoardInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBoardInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBoardInfoNotify(PhantomBattleBoardInfoNotify other)
		: this()
	{
		challengeId_ = other.challengeId_;
		phantomBattleFighterInfo_ = other.phantomBattleFighterInfo_.Clone();
		phantomBattleGamerFourCTaskInfo_ = other.phantomBattleGamerFourCTaskInfo_.Clone();
		npcAreaCardSkillUnlock_ = other.npcAreaCardSkillUnlock_;
		playerAreaCardSkillUnlock_ = other.playerAreaCardSkillUnlock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBoardInfoNotify Clone()
	{
		return new PhantomBattleBoardInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleBoardInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleBoardInfoNotify other)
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
		if (!phantomBattleFighterInfo_.Equals(other.phantomBattleFighterInfo_))
		{
			return false;
		}
		if (!phantomBattleGamerFourCTaskInfo_.Equals(other.phantomBattleGamerFourCTaskInfo_))
		{
			return false;
		}
		if (NpcAreaCardSkillUnlock != other.NpcAreaCardSkillUnlock)
		{
			return false;
		}
		if (PlayerAreaCardSkillUnlock != other.PlayerAreaCardSkillUnlock)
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
		num ^= ((object)phantomBattleFighterInfo_).GetHashCode();
		num ^= ((object)phantomBattleGamerFourCTaskInfo_).GetHashCode();
		if (NpcAreaCardSkillUnlock)
		{
			num ^= NpcAreaCardSkillUnlock.GetHashCode();
		}
		if (PlayerAreaCardSkillUnlock)
		{
			num ^= PlayerAreaCardSkillUnlock.GetHashCode();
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
		if (PlayerAreaCardSkillUnlock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(PlayerAreaCardSkillUnlock);
		}
		phantomBattleFighterInfo_.WriteTo(ref output, _repeated_phantomBattleFighterInfo_codec);
		phantomBattleGamerFourCTaskInfo_.WriteTo(ref output, _repeated_phantomBattleGamerFourCTaskInfo_codec);
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(ChallengeId);
		}
		if (NpcAreaCardSkillUnlock)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(NpcAreaCardSkillUnlock);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		num += phantomBattleFighterInfo_.CalculateSize(_repeated_phantomBattleFighterInfo_codec);
		num += phantomBattleGamerFourCTaskInfo_.CalculateSize(_repeated_phantomBattleGamerFourCTaskInfo_codec);
		if (NpcAreaCardSkillUnlock)
		{
			num += 2;
		}
		if (PlayerAreaCardSkillUnlock)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleBoardInfoNotify other)
	{
		if (other != null)
		{
			if (other.ChallengeId != 0)
			{
				ChallengeId = other.ChallengeId;
			}
			phantomBattleFighterInfo_.Add((IEnumerable<PhantomBattleFighterInfo>)other.phantomBattleFighterInfo_);
			phantomBattleGamerFourCTaskInfo_.Add((IEnumerable<PhantomBattleGamerFourCTaskInfo>)other.phantomBattleGamerFourCTaskInfo_);
			if (other.NpcAreaCardSkillUnlock)
			{
				NpcAreaCardSkillUnlock = other.NpcAreaCardSkillUnlock;
			}
			if (other.PlayerAreaCardSkillUnlock)
			{
				PlayerAreaCardSkillUnlock = other.PlayerAreaCardSkillUnlock;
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
				PlayerAreaCardSkillUnlock = input.ReadBool();
				break;
			case 26u:
				phantomBattleFighterInfo_.AddEntriesFrom(ref input, _repeated_phantomBattleFighterInfo_codec);
				break;
			case 74u:
				phantomBattleGamerFourCTaskInfo_.AddEntriesFrom(ref input, _repeated_phantomBattleGamerFourCTaskInfo_codec);
				break;
			case 112u:
				ChallengeId = input.ReadInt32();
				break;
			case 120u:
				NpcAreaCardSkillUnlock = input.ReadBool();
				break;
			}
		}
	}
}

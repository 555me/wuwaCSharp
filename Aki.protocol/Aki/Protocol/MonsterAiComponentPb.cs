using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MonsterAiComponentPb : IMessage<MonsterAiComponentPb>, IMessage, IEquatable<MonsterAiComponentPb>, IDeepCloneable<MonsterAiComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WeaponIdFieldNumber = 1;

	private int weaponId_;

	public const int HatredGroupIdFieldNumber = 2;

	private long hatredGroupId_;

	public const int AiTeamInitIdFieldNumber = 3;

	private int aiTeamInitId_;

	public const int CombatMessageIdFieldNumber = 4;

	private long combatMessageId_;

	public const int BasicPerceptionIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_basicPerceptionIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> basicPerceptionIds_ = new RepeatedField<int>();

	public const int HatredIdFieldNumber = 6;

	private long hatredId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponId
	{
		get
		{
			return weaponId_;
		}
		set
		{
			weaponId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long HatredGroupId
	{
		get
		{
			return hatredGroupId_;
		}
		set
		{
			hatredGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AiTeamInitId
	{
		get
		{
			return aiTeamInitId_;
		}
		set
		{
			aiTeamInitId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CombatMessageId
	{
		get
		{
			return combatMessageId_;
		}
		set
		{
			combatMessageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BasicPerceptionIds => basicPerceptionIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long HatredId
	{
		get
		{
			return hatredId_;
		}
		set
		{
			hatredId_ = value;
		}
	}

	public static MonsterAiComponentPb Create()
	{
		return new MonsterAiComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterAiComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterAiComponentPb(MonsterAiComponentPb other)
		: this()
	{
		weaponId_ = other.weaponId_;
		hatredGroupId_ = other.hatredGroupId_;
		aiTeamInitId_ = other.aiTeamInitId_;
		combatMessageId_ = other.combatMessageId_;
		basicPerceptionIds_ = other.basicPerceptionIds_.Clone();
		hatredId_ = other.hatredId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterAiComponentPb Clone()
	{
		return new MonsterAiComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MonsterAiComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MonsterAiComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WeaponId != other.WeaponId)
		{
			return false;
		}
		if (HatredGroupId != other.HatredGroupId)
		{
			return false;
		}
		if (AiTeamInitId != other.AiTeamInitId)
		{
			return false;
		}
		if (CombatMessageId != other.CombatMessageId)
		{
			return false;
		}
		if (!basicPerceptionIds_.Equals(other.basicPerceptionIds_))
		{
			return false;
		}
		if (HatredId != other.HatredId)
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
		if (WeaponId != 0)
		{
			num ^= WeaponId.GetHashCode();
		}
		if (HatredGroupId != 0L)
		{
			num ^= HatredGroupId.GetHashCode();
		}
		if (AiTeamInitId != 0)
		{
			num ^= AiTeamInitId.GetHashCode();
		}
		if (CombatMessageId != 0L)
		{
			num ^= CombatMessageId.GetHashCode();
		}
		num ^= ((object)basicPerceptionIds_).GetHashCode();
		if (HatredId != 0L)
		{
			num ^= HatredId.GetHashCode();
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
		if (WeaponId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(WeaponId);
		}
		if (HatredGroupId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(HatredGroupId);
		}
		if (AiTeamInitId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(AiTeamInitId);
		}
		if (CombatMessageId != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(CombatMessageId);
		}
		basicPerceptionIds_.WriteTo(ref output, _repeated_basicPerceptionIds_codec);
		if (HatredId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(HatredId);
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
		if (WeaponId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponId);
		}
		if (HatredGroupId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HatredGroupId);
		}
		if (AiTeamInitId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AiTeamInitId);
		}
		if (CombatMessageId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CombatMessageId);
		}
		num += basicPerceptionIds_.CalculateSize(_repeated_basicPerceptionIds_codec);
		if (HatredId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HatredId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MonsterAiComponentPb other)
	{
		if (other != null)
		{
			if (other.WeaponId != 0)
			{
				WeaponId = other.WeaponId;
			}
			if (other.HatredGroupId != 0L)
			{
				HatredGroupId = other.HatredGroupId;
			}
			if (other.AiTeamInitId != 0)
			{
				AiTeamInitId = other.AiTeamInitId;
			}
			if (other.CombatMessageId != 0L)
			{
				CombatMessageId = other.CombatMessageId;
			}
			basicPerceptionIds_.Add((IEnumerable<int>)other.basicPerceptionIds_);
			if (other.HatredId != 0L)
			{
				HatredId = other.HatredId;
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
			case 8u:
				WeaponId = input.ReadInt32();
				break;
			case 16u:
				HatredGroupId = input.ReadInt64();
				break;
			case 24u:
				AiTeamInitId = input.ReadInt32();
				break;
			case 32u:
				CombatMessageId = input.ReadInt64();
				break;
			case 40u:
			case 42u:
				basicPerceptionIds_.AddEntriesFrom(ref input, _repeated_basicPerceptionIds_codec);
				break;
			case 48u:
				HatredId = input.ReadInt64();
				break;
			}
		}
	}
}

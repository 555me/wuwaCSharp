using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleSlotCardSkillRequest)]
public sealed class PhantomBattleSlotCardSkillRequest : IMessage<PhantomBattleSlotCardSkillRequest>, IMessage, IEquatable<PhantomBattleSlotCardSkillRequest>, IDeepCloneable<PhantomBattleSlotCardSkillRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CardUIdFieldNumber = 9;

	private int cardUId_;

	public const int SelectFighterUIdFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_selectFighterUId_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> selectFighterUId_ = new RepeatedField<int>();

	public const int SkillIdFieldNumber = 12;

	private int skillId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardUId
	{
		get
		{
			return cardUId_;
		}
		set
		{
			cardUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SelectFighterUId => selectFighterUId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillId
	{
		get
		{
			return skillId_;
		}
		set
		{
			skillId_ = value;
		}
	}

	public static PhantomBattleSlotCardSkillRequest Create()
	{
		return new PhantomBattleSlotCardSkillRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSlotCardSkillRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSlotCardSkillRequest(PhantomBattleSlotCardSkillRequest other)
		: this()
	{
		cardUId_ = other.cardUId_;
		selectFighterUId_ = other.selectFighterUId_.Clone();
		skillId_ = other.skillId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSlotCardSkillRequest Clone()
	{
		return new PhantomBattleSlotCardSkillRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleSlotCardSkillRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleSlotCardSkillRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CardUId != other.CardUId)
		{
			return false;
		}
		if (!selectFighterUId_.Equals(other.selectFighterUId_))
		{
			return false;
		}
		if (SkillId != other.SkillId)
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
		if (CardUId != 0)
		{
			num ^= CardUId.GetHashCode();
		}
		num ^= ((object)selectFighterUId_).GetHashCode();
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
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
		if (CardUId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(CardUId);
		}
		selectFighterUId_.WriteTo(ref output, _repeated_selectFighterUId_codec);
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(SkillId);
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
		if (CardUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardUId);
		}
		num += selectFighterUId_.CalculateSize(_repeated_selectFighterUId_codec);
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleSlotCardSkillRequest other)
	{
		if (other != null)
		{
			if (other.CardUId != 0)
			{
				CardUId = other.CardUId;
			}
			selectFighterUId_.Add((IEnumerable<int>)other.selectFighterUId_);
			if (other.SkillId != 0)
			{
				SkillId = other.SkillId;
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
			case 72u:
				CardUId = input.ReadInt32();
				break;
			case 80u:
			case 82u:
				selectFighterUId_.AddEntriesFrom(ref input, _repeated_selectFighterUId_codec);
				break;
			case 96u:
				SkillId = input.ReadInt32();
				break;
			}
		}
	}
}

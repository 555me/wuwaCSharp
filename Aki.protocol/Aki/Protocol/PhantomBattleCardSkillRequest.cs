using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleCardSkillRequest)]
public sealed class PhantomBattleCardSkillRequest : IMessage<PhantomBattleCardSkillRequest>, IMessage, IEquatable<PhantomBattleCardSkillRequest>, IDeepCloneable<PhantomBattleCardSkillRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CardUIdFieldNumber = 15;

	private int cardUId_;

	public const int SelectFighterUIdFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_selectFighterUId_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> selectFighterUId_ = new RepeatedField<int>();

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

	public static PhantomBattleCardSkillRequest Create()
	{
		return new PhantomBattleCardSkillRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardSkillRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardSkillRequest(PhantomBattleCardSkillRequest other)
		: this()
	{
		cardUId_ = other.cardUId_;
		selectFighterUId_ = other.selectFighterUId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardSkillRequest Clone()
	{
		return new PhantomBattleCardSkillRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCardSkillRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCardSkillRequest other)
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
		selectFighterUId_.WriteTo(ref output, _repeated_selectFighterUId_codec);
		if (CardUId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(CardUId);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleCardSkillRequest other)
	{
		if (other != null)
		{
			if (other.CardUId != 0)
			{
				CardUId = other.CardUId;
			}
			selectFighterUId_.Add((IEnumerable<int>)other.selectFighterUId_);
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
			case 56u:
			case 58u:
				selectFighterUId_.AddEntriesFrom(ref input, _repeated_selectFighterUId_codec);
				break;
			case 120u:
				CardUId = input.ReadInt32();
				break;
			}
		}
	}
}

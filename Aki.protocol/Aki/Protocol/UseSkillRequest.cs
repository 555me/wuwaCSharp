using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UseSkillRequest)]
public sealed class UseSkillRequest : IMessage<UseSkillRequest>, IMessage, IEquatable<UseSkillRequest>, IDeepCloneable<UseSkillRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CombatCommonFieldNumber = 3;

	private CombatCommon combatCommon_;

	public const int UseSkillInfoFieldNumber = 7;

	private UseSkillInformation useSkillInfo_;

	public const int SkillSingleIdFieldNumber = 8;

	private int skillSingleId_;

	public const int BattleFlagsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_battleFlags_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> battleFlags_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatCommon CombatCommon
	{
		get
		{
			return combatCommon_;
		}
		set
		{
			combatCommon_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSkillInformation UseSkillInfo
	{
		get
		{
			return useSkillInfo_;
		}
		set
		{
			useSkillInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillSingleId
	{
		get
		{
			return skillSingleId_;
		}
		set
		{
			skillSingleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BattleFlags => battleFlags_;

	public static UseSkillRequest Create()
	{
		return new UseSkillRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSkillRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSkillRequest(UseSkillRequest other)
		: this()
	{
		combatCommon_ = ((other.combatCommon_ != null) ? other.combatCommon_.Clone() : null);
		useSkillInfo_ = ((other.useSkillInfo_ != null) ? other.useSkillInfo_.Clone() : null);
		skillSingleId_ = other.skillSingleId_;
		battleFlags_ = other.battleFlags_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSkillRequest Clone()
	{
		return new UseSkillRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UseSkillRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UseSkillRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(CombatCommon, other.CombatCommon))
		{
			return false;
		}
		if (!object.Equals(UseSkillInfo, other.UseSkillInfo))
		{
			return false;
		}
		if (SkillSingleId != other.SkillSingleId)
		{
			return false;
		}
		if (!battleFlags_.Equals(other.battleFlags_))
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
		if (combatCommon_ != null)
		{
			num ^= CombatCommon.GetHashCode();
		}
		if (useSkillInfo_ != null)
		{
			num ^= UseSkillInfo.GetHashCode();
		}
		if (SkillSingleId != 0)
		{
			num ^= SkillSingleId.GetHashCode();
		}
		num ^= ((object)battleFlags_).GetHashCode();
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
		battleFlags_.WriteTo(ref output, _repeated_battleFlags_codec);
		if (combatCommon_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)CombatCommon);
		}
		if (useSkillInfo_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)UseSkillInfo);
		}
		if (SkillSingleId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(SkillSingleId);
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
		if (combatCommon_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatCommon);
		}
		if (useSkillInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UseSkillInfo);
		}
		if (SkillSingleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillSingleId);
		}
		num += battleFlags_.CalculateSize(_repeated_battleFlags_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UseSkillRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.combatCommon_ != null)
		{
			if (combatCommon_ == null)
			{
				CombatCommon = new CombatCommon();
			}
			CombatCommon.MergeFrom(other.CombatCommon);
		}
		if (other.useSkillInfo_ != null)
		{
			if (useSkillInfo_ == null)
			{
				UseSkillInfo = new UseSkillInformation();
			}
			UseSkillInfo.MergeFrom(other.UseSkillInfo);
		}
		if (other.SkillSingleId != 0)
		{
			SkillSingleId = other.SkillSingleId;
		}
		battleFlags_.Add((IEnumerable<int>)other.battleFlags_);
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
			case 16u:
			case 18u:
				battleFlags_.AddEntriesFrom(ref input, _repeated_battleFlags_codec);
				break;
			case 26u:
				if (combatCommon_ == null)
				{
					CombatCommon = new CombatCommon();
				}
				input.ReadMessage((IMessage)(object)CombatCommon);
				break;
			case 58u:
				if (useSkillInfo_ == null)
				{
					UseSkillInfo = new UseSkillInformation();
				}
				input.ReadMessage((IMessage)(object)UseSkillInfo);
				break;
			case 64u:
				SkillSingleId = input.ReadInt32();
				break;
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleSkillTriggerInfo : IMessage<PhantomBattleSkillTriggerInfo>, IMessage, IEquatable<PhantomBattleSkillTriggerInfo>, IDeepCloneable<PhantomBattleSkillTriggerInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleSkillTriggerInfo> _parser = new MessageParser<PhantomBattleSkillTriggerInfo>((Func<PhantomBattleSkillTriggerInfo>)(() => new PhantomBattleSkillTriggerInfo()));

	private UnknownFieldSet _unknownFields;

	public const int SourceFighterUIdFieldNumber = 1;

	private int sourceFighterUId_;

	public const int SkillIdFieldNumber = 2;

	private int skillId_;

	public const int SelectFighterUIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_selectFighterUId_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> selectFighterUId_ = new RepeatedField<int>();

	public const int PhantomBattleEffectResultInfoFieldNumber = 4;

	private PhantomBattleEffectResultInfo phantomBattleEffectResultInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleSkillTriggerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SourceFighterUId
	{
		get
		{
			return sourceFighterUId_;
		}
		set
		{
			sourceFighterUId_ = value;
		}
	}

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SelectFighterUId => selectFighterUId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleEffectResultInfo PhantomBattleEffectResultInfo
	{
		get
		{
			return phantomBattleEffectResultInfo_;
		}
		set
		{
			phantomBattleEffectResultInfo_ = value;
		}
	}

	public static PhantomBattleSkillTriggerInfo Create()
	{
		return new PhantomBattleSkillTriggerInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSkillTriggerInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSkillTriggerInfo(PhantomBattleSkillTriggerInfo other)
		: this()
	{
		sourceFighterUId_ = other.sourceFighterUId_;
		skillId_ = other.skillId_;
		selectFighterUId_ = other.selectFighterUId_.Clone();
		phantomBattleEffectResultInfo_ = ((other.phantomBattleEffectResultInfo_ != null) ? other.phantomBattleEffectResultInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSkillTriggerInfo Clone()
	{
		return new PhantomBattleSkillTriggerInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleSkillTriggerInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleSkillTriggerInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SourceFighterUId != other.SourceFighterUId)
		{
			return false;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (!selectFighterUId_.Equals(other.selectFighterUId_))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleEffectResultInfo, other.PhantomBattleEffectResultInfo))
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
		if (SourceFighterUId != 0)
		{
			num ^= SourceFighterUId.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		num ^= ((object)selectFighterUId_).GetHashCode();
		if (phantomBattleEffectResultInfo_ != null)
		{
			num ^= PhantomBattleEffectResultInfo.GetHashCode();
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
		if (SourceFighterUId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SourceFighterUId);
		}
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SkillId);
		}
		selectFighterUId_.WriteTo(ref output, _repeated_selectFighterUId_codec);
		if (phantomBattleEffectResultInfo_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)PhantomBattleEffectResultInfo);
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
		if (SourceFighterUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourceFighterUId);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		num += selectFighterUId_.CalculateSize(_repeated_selectFighterUId_codec);
		if (phantomBattleEffectResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleEffectResultInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleSkillTriggerInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SourceFighterUId != 0)
		{
			SourceFighterUId = other.SourceFighterUId;
		}
		if (other.SkillId != 0)
		{
			SkillId = other.SkillId;
		}
		selectFighterUId_.Add((IEnumerable<int>)other.selectFighterUId_);
		if (other.phantomBattleEffectResultInfo_ != null)
		{
			if (phantomBattleEffectResultInfo_ == null)
			{
				PhantomBattleEffectResultInfo = new PhantomBattleEffectResultInfo();
			}
			PhantomBattleEffectResultInfo.MergeFrom(other.PhantomBattleEffectResultInfo);
		}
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
			case 8u:
				SourceFighterUId = input.ReadInt32();
				break;
			case 16u:
				SkillId = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				selectFighterUId_.AddEntriesFrom(ref input, _repeated_selectFighterUId_codec);
				break;
			case 34u:
				if (phantomBattleEffectResultInfo_ == null)
				{
					PhantomBattleEffectResultInfo = new PhantomBattleEffectResultInfo();
				}
				input.ReadMessage((IMessage)(object)PhantomBattleEffectResultInfo);
				break;
			}
		}
	}
}

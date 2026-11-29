using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NpcPhantomBattleCardRoleSkillInfo : IMessage<NpcPhantomBattleCardRoleSkillInfo>, IMessage, IEquatable<NpcPhantomBattleCardRoleSkillInfo>, IDeepCloneable<NpcPhantomBattleCardRoleSkillInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkillIdFieldNumber = 1;

	private int skillId_;

	public const int SelectFighterUIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_selectFighterUId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> selectFighterUId_ = new RepeatedField<int>();

	public const int PhantomBattleEffectResultInfoFieldNumber = 3;

	private PhantomBattleEffectResultInfo phantomBattleEffectResultInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	public static NpcPhantomBattleCardRoleSkillInfo Create()
	{
		return new NpcPhantomBattleCardRoleSkillInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleCardRoleSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleCardRoleSkillInfo(NpcPhantomBattleCardRoleSkillInfo other)
		: this()
	{
		skillId_ = other.skillId_;
		selectFighterUId_ = other.selectFighterUId_.Clone();
		phantomBattleEffectResultInfo_ = ((other.phantomBattleEffectResultInfo_ != null) ? other.phantomBattleEffectResultInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleCardRoleSkillInfo Clone()
	{
		return new NpcPhantomBattleCardRoleSkillInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NpcPhantomBattleCardRoleSkillInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NpcPhantomBattleCardRoleSkillInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SkillId);
		}
		selectFighterUId_.WriteTo(ref output, _repeated_selectFighterUId_codec);
		if (phantomBattleEffectResultInfo_ != null)
		{
			output.WriteRawTag((byte)26);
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
	public void MergeFrom(NpcPhantomBattleCardRoleSkillInfo other)
	{
		if (other == null)
		{
			return;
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
				SkillId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				selectFighterUId_.AddEntriesFrom(ref input, _repeated_selectFighterUId_codec);
				break;
			case 26u:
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

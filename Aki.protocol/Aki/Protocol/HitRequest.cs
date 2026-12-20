using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HitRequest)]
public sealed class HitRequest : IMessage<HitRequest>, IMessage, IEquatable<HitRequest>, IDeepCloneable<HitRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CombatCommonFieldNumber = 1;

	private CombatCommon combatCommon_;

	public const int HitInfoFieldNumber = 8;

	private HitInformation hitInfo_;

	public const int SkillMessageIdFieldNumber = 12;

	private long skillMessageId_;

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
	public HitInformation HitInfo
	{
		get
		{
			return hitInfo_;
		}
		set
		{
			hitInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SkillMessageId
	{
		get
		{
			return skillMessageId_;
		}
		set
		{
			skillMessageId_ = value;
		}
	}

	public static HitRequest Create()
	{
		return new HitRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HitRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HitRequest(HitRequest other)
		: this()
	{
		combatCommon_ = ((other.combatCommon_ != null) ? other.combatCommon_.Clone() : null);
		hitInfo_ = ((other.hitInfo_ != null) ? other.hitInfo_.Clone() : null);
		skillMessageId_ = other.skillMessageId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HitRequest Clone()
	{
		return new HitRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HitRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HitRequest other)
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
		if (!object.Equals(HitInfo, other.HitInfo))
		{
			return false;
		}
		if (SkillMessageId != other.SkillMessageId)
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
		if (hitInfo_ != null)
		{
			num ^= HitInfo.GetHashCode();
		}
		if (SkillMessageId != 0L)
		{
			num ^= SkillMessageId.GetHashCode();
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
		if (combatCommon_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)CombatCommon);
		}
		if (hitInfo_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)HitInfo);
		}
		if (SkillMessageId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(SkillMessageId);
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
		if (hitInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HitInfo);
		}
		if (SkillMessageId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SkillMessageId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HitRequest other)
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
		if (other.hitInfo_ != null)
		{
			if (hitInfo_ == null)
			{
				HitInfo = new HitInformation();
			}
			HitInfo.MergeFrom(other.HitInfo);
		}
		if (other.SkillMessageId != 0L)
		{
			SkillMessageId = other.SkillMessageId;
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
			case 10u:
				if (combatCommon_ == null)
				{
					CombatCommon = new CombatCommon();
				}
				input.ReadMessage((IMessage)(object)CombatCommon);
				break;
			case 66u:
				if (hitInfo_ == null)
				{
					HitInfo = new HitInformation();
				}
				input.ReadMessage((IMessage)(object)HitInfo);
				break;
			case 96u:
				SkillMessageId = input.ReadInt64();
				break;
			}
		}
	}
}

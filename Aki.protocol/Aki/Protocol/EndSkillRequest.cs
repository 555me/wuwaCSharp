using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EndSkillRequest)]
public sealed class EndSkillRequest : IMessage<EndSkillRequest>, IMessage, IEquatable<EndSkillRequest>, IDeepCloneable<EndSkillRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CombatCommonFieldNumber = 6;

	private CombatCommon combatCommon_;

	public const int UseSkillInfoFieldNumber = 14;

	private UseSkillInformation useSkillInfo_;

	public const int SkillSingleIdFieldNumber = 13;

	private int skillSingleId_;

	public const int ReasonFieldNumber = 8;

	private EEndSkillReason reason_;

	public const int InterruptSkillInfoFieldNumber = 1;

	private InterruptSkillInfo interruptSkillInfo_;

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
	public EEndSkillReason Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InterruptSkillInfo InterruptSkillInfo
	{
		get
		{
			return interruptSkillInfo_;
		}
		set
		{
			interruptSkillInfo_ = value;
		}
	}

	public static EndSkillRequest Create()
	{
		return new EndSkillRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EndSkillRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EndSkillRequest(EndSkillRequest other)
		: this()
	{
		combatCommon_ = ((other.combatCommon_ != null) ? other.combatCommon_.Clone() : null);
		useSkillInfo_ = ((other.useSkillInfo_ != null) ? other.useSkillInfo_.Clone() : null);
		skillSingleId_ = other.skillSingleId_;
		reason_ = other.reason_;
		interruptSkillInfo_ = ((other.interruptSkillInfo_ != null) ? other.interruptSkillInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EndSkillRequest Clone()
	{
		return new EndSkillRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EndSkillRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EndSkillRequest other)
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
		if (Reason != other.Reason)
		{
			return false;
		}
		if (!object.Equals(InterruptSkillInfo, other.InterruptSkillInfo))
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
		if (Reason != EEndSkillReason.Default)
		{
			num ^= Reason.GetHashCode();
		}
		if (interruptSkillInfo_ != null)
		{
			num ^= InterruptSkillInfo.GetHashCode();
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
		if (interruptSkillInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)InterruptSkillInfo);
		}
		if (combatCommon_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)CombatCommon);
		}
		if (Reason != EEndSkillReason.Default)
		{
			output.WriteRawTag((byte)64);
			output.WriteEnum((int)Reason);
		}
		if (SkillSingleId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(SkillSingleId);
		}
		if (useSkillInfo_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)UseSkillInfo);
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
		if (Reason != EEndSkillReason.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		if (interruptSkillInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InterruptSkillInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EndSkillRequest other)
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
		if (other.Reason != EEndSkillReason.Default)
		{
			Reason = other.Reason;
		}
		if (other.interruptSkillInfo_ != null)
		{
			if (interruptSkillInfo_ == null)
			{
				InterruptSkillInfo = new InterruptSkillInfo();
			}
			InterruptSkillInfo.MergeFrom(other.InterruptSkillInfo);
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
				if (interruptSkillInfo_ == null)
				{
					InterruptSkillInfo = new InterruptSkillInfo();
				}
				input.ReadMessage((IMessage)(object)InterruptSkillInfo);
				break;
			case 50u:
				if (combatCommon_ == null)
				{
					CombatCommon = new CombatCommon();
				}
				input.ReadMessage((IMessage)(object)CombatCommon);
				break;
			case 64u:
				Reason = (EEndSkillReason)input.ReadEnum();
				break;
			case 104u:
				SkillSingleId = input.ReadInt32();
				break;
			case 114u:
				if (useSkillInfo_ == null)
				{
					UseSkillInfo = new UseSkillInformation();
				}
				input.ReadMessage((IMessage)(object)UseSkillInfo);
				break;
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleSlotCardSkillResponse)]
public sealed class PhantomBattleSlotCardSkillResponse : IMessage<PhantomBattleSlotCardSkillResponse>, IMessage, IEquatable<PhantomBattleSlotCardSkillResponse>, IDeepCloneable<PhantomBattleSlotCardSkillResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 11;

	private ErrorCode errorCode_;

	public const int CardUIdFieldNumber = 6;

	private int cardUId_;

	public const int PhantomBattleSkillTriggerInfoFieldNumber = 10;

	private PhantomBattleSkillTriggerInfo phantomBattleSkillTriggerInfo_;

	public const int LibraryCountFieldNumber = 9;

	private int libraryCount_;

	public const int SkillIdFieldNumber = 3;

	private int skillId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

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
	public PhantomBattleSkillTriggerInfo PhantomBattleSkillTriggerInfo
	{
		get
		{
			return phantomBattleSkillTriggerInfo_;
		}
		set
		{
			phantomBattleSkillTriggerInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LibraryCount
	{
		get
		{
			return libraryCount_;
		}
		set
		{
			libraryCount_ = value;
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

	public static PhantomBattleSlotCardSkillResponse Create()
	{
		return new PhantomBattleSlotCardSkillResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSlotCardSkillResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSlotCardSkillResponse(PhantomBattleSlotCardSkillResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		cardUId_ = other.cardUId_;
		phantomBattleSkillTriggerInfo_ = ((other.phantomBattleSkillTriggerInfo_ != null) ? other.phantomBattleSkillTriggerInfo_.Clone() : null);
		libraryCount_ = other.libraryCount_;
		skillId_ = other.skillId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSlotCardSkillResponse Clone()
	{
		return new PhantomBattleSlotCardSkillResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleSlotCardSkillResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleSlotCardSkillResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (CardUId != other.CardUId)
		{
			return false;
		}
		if (!object.Equals(PhantomBattleSkillTriggerInfo, other.PhantomBattleSkillTriggerInfo))
		{
			return false;
		}
		if (LibraryCount != other.LibraryCount)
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (CardUId != 0)
		{
			num ^= CardUId.GetHashCode();
		}
		if (phantomBattleSkillTriggerInfo_ != null)
		{
			num ^= PhantomBattleSkillTriggerInfo.GetHashCode();
		}
		if (LibraryCount != 0)
		{
			num ^= LibraryCount.GetHashCode();
		}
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
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SkillId);
		}
		if (CardUId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(CardUId);
		}
		if (LibraryCount != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(LibraryCount);
		}
		if (phantomBattleSkillTriggerInfo_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)PhantomBattleSkillTriggerInfo);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)ErrorCode);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (CardUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardUId);
		}
		if (phantomBattleSkillTriggerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleSkillTriggerInfo);
		}
		if (LibraryCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LibraryCount);
		}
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
	public void MergeFrom(PhantomBattleSlotCardSkillResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.CardUId != 0)
		{
			CardUId = other.CardUId;
		}
		if (other.phantomBattleSkillTriggerInfo_ != null)
		{
			if (phantomBattleSkillTriggerInfo_ == null)
			{
				PhantomBattleSkillTriggerInfo = new PhantomBattleSkillTriggerInfo();
			}
			PhantomBattleSkillTriggerInfo.MergeFrom(other.PhantomBattleSkillTriggerInfo);
		}
		if (other.LibraryCount != 0)
		{
			LibraryCount = other.LibraryCount;
		}
		if (other.SkillId != 0)
		{
			SkillId = other.SkillId;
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
			case 24u:
				SkillId = input.ReadInt32();
				break;
			case 48u:
				CardUId = input.ReadInt32();
				break;
			case 72u:
				LibraryCount = input.ReadInt32();
				break;
			case 82u:
				if (phantomBattleSkillTriggerInfo_ == null)
				{
					PhantomBattleSkillTriggerInfo = new PhantomBattleSkillTriggerInfo();
				}
				input.ReadMessage((IMessage)(object)PhantomBattleSkillTriggerInfo);
				break;
			case 88u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}

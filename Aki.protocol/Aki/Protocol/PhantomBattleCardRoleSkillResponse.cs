using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleCardRoleSkillResponse)]
public sealed class PhantomBattleCardRoleSkillResponse : IMessage<PhantomBattleCardRoleSkillResponse>, IMessage, IEquatable<PhantomBattleCardRoleSkillResponse>, IDeepCloneable<PhantomBattleCardRoleSkillResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 14;

	private ErrorCode errorCode_;

	public const int PhantomBattleSkillTriggerInfoFieldNumber = 10;

	private PhantomBattleSkillTriggerInfo phantomBattleSkillTriggerInfo_;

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

	public static PhantomBattleCardRoleSkillResponse Create()
	{
		return new PhantomBattleCardRoleSkillResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardRoleSkillResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardRoleSkillResponse(PhantomBattleCardRoleSkillResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		phantomBattleSkillTriggerInfo_ = ((other.phantomBattleSkillTriggerInfo_ != null) ? other.phantomBattleSkillTriggerInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardRoleSkillResponse Clone()
	{
		return new PhantomBattleCardRoleSkillResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCardRoleSkillResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCardRoleSkillResponse other)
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
		if (!object.Equals(PhantomBattleSkillTriggerInfo, other.PhantomBattleSkillTriggerInfo))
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
		if (phantomBattleSkillTriggerInfo_ != null)
		{
			num ^= PhantomBattleSkillTriggerInfo.GetHashCode();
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
		if (phantomBattleSkillTriggerInfo_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)PhantomBattleSkillTriggerInfo);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)112);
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
		if (phantomBattleSkillTriggerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleSkillTriggerInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleCardRoleSkillResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.phantomBattleSkillTriggerInfo_ != null)
		{
			if (phantomBattleSkillTriggerInfo_ == null)
			{
				PhantomBattleSkillTriggerInfo = new PhantomBattleSkillTriggerInfo();
			}
			PhantomBattleSkillTriggerInfo.MergeFrom(other.PhantomBattleSkillTriggerInfo);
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
			case 82u:
				if (phantomBattleSkillTriggerInfo_ == null)
				{
					PhantomBattleSkillTriggerInfo = new PhantomBattleSkillTriggerInfo();
				}
				input.ReadMessage((IMessage)(object)PhantomBattleSkillTriggerInfo);
				break;
			case 112u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}

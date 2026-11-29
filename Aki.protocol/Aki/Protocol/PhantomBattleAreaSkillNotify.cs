using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleAreaSkillNotify)]
public sealed class PhantomBattleAreaSkillNotify : IMessage<PhantomBattleAreaSkillNotify>, IMessage, IEquatable<PhantomBattleAreaSkillNotify>, IDeepCloneable<PhantomBattleAreaSkillNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleSkillTriggerInfosFieldNumber = 10;

	private PhantomBattleSkillTriggerInfo phantomBattleSkillTriggerInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSkillTriggerInfo PhantomBattleSkillTriggerInfos
	{
		get
		{
			return phantomBattleSkillTriggerInfos_;
		}
		set
		{
			phantomBattleSkillTriggerInfos_ = value;
		}
	}

	public static PhantomBattleAreaSkillNotify Create()
	{
		return new PhantomBattleAreaSkillNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleAreaSkillNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleAreaSkillNotify(PhantomBattleAreaSkillNotify other)
		: this()
	{
		phantomBattleSkillTriggerInfos_ = ((other.phantomBattleSkillTriggerInfos_ != null) ? other.phantomBattleSkillTriggerInfos_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleAreaSkillNotify Clone()
	{
		return new PhantomBattleAreaSkillNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleAreaSkillNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleAreaSkillNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PhantomBattleSkillTriggerInfos, other.PhantomBattleSkillTriggerInfos))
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
		if (phantomBattleSkillTriggerInfos_ != null)
		{
			num ^= PhantomBattleSkillTriggerInfos.GetHashCode();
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
		if (phantomBattleSkillTriggerInfos_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)PhantomBattleSkillTriggerInfos);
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
		if (phantomBattleSkillTriggerInfos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleSkillTriggerInfos);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleAreaSkillNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.phantomBattleSkillTriggerInfos_ != null)
		{
			if (phantomBattleSkillTriggerInfos_ == null)
			{
				PhantomBattleSkillTriggerInfos = new PhantomBattleSkillTriggerInfo();
			}
			PhantomBattleSkillTriggerInfos.MergeFrom(other.PhantomBattleSkillTriggerInfos);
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
			if (num != 82)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (phantomBattleSkillTriggerInfos_ == null)
			{
				PhantomBattleSkillTriggerInfos = new PhantomBattleSkillTriggerInfo();
			}
			input.ReadMessage((IMessage)(object)PhantomBattleSkillTriggerInfos);
		}
	}
}

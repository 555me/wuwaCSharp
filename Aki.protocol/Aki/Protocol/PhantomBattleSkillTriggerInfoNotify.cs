using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleSkillTriggerInfoNotify)]
public sealed class PhantomBattleSkillTriggerInfoNotify : IMessage<PhantomBattleSkillTriggerInfoNotify>, IMessage, IEquatable<PhantomBattleSkillTriggerInfoNotify>, IDeepCloneable<PhantomBattleSkillTriggerInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleSkillTriggerInfosFieldNumber = 11;

	private static readonly FieldCodec<PhantomBattleSkillTriggerInfo> _repeated_phantomBattleSkillTriggerInfos_codec = FieldCodec.ForMessage<PhantomBattleSkillTriggerInfo>(90u, PhantomBattleSkillTriggerInfo.Parser);

	private readonly RepeatedField<PhantomBattleSkillTriggerInfo> phantomBattleSkillTriggerInfos_ = new RepeatedField<PhantomBattleSkillTriggerInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleSkillTriggerInfo> PhantomBattleSkillTriggerInfos => phantomBattleSkillTriggerInfos_;

	public static PhantomBattleSkillTriggerInfoNotify Create()
	{
		return new PhantomBattleSkillTriggerInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSkillTriggerInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSkillTriggerInfoNotify(PhantomBattleSkillTriggerInfoNotify other)
		: this()
	{
		phantomBattleSkillTriggerInfos_ = other.phantomBattleSkillTriggerInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSkillTriggerInfoNotify Clone()
	{
		return new PhantomBattleSkillTriggerInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleSkillTriggerInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleSkillTriggerInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!phantomBattleSkillTriggerInfos_.Equals(other.phantomBattleSkillTriggerInfos_))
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
		num ^= ((object)phantomBattleSkillTriggerInfos_).GetHashCode();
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
		phantomBattleSkillTriggerInfos_.WriteTo(ref output, _repeated_phantomBattleSkillTriggerInfos_codec);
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
		num += phantomBattleSkillTriggerInfos_.CalculateSize(_repeated_phantomBattleSkillTriggerInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleSkillTriggerInfoNotify other)
	{
		if (other != null)
		{
			phantomBattleSkillTriggerInfos_.Add((IEnumerable<PhantomBattleSkillTriggerInfo>)other.phantomBattleSkillTriggerInfos_);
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
			if (num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				phantomBattleSkillTriggerInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleSkillTriggerInfos_codec);
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleBuffTriggerInfoNotify)]
public sealed class PhantomBattleBuffTriggerInfoNotify : IMessage<PhantomBattleBuffTriggerInfoNotify>, IMessage, IEquatable<PhantomBattleBuffTriggerInfoNotify>, IDeepCloneable<PhantomBattleBuffTriggerInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleBuffTriggerInfoFieldNumber = 12;

	private static readonly FieldCodec<PhantomBattleBuffTriggerInfo> _repeated_phantomBattleBuffTriggerInfo_codec = FieldCodec.ForMessage<PhantomBattleBuffTriggerInfo>(98u, Aki.Protocol.PhantomBattleBuffTriggerInfo.Parser);

	private readonly RepeatedField<PhantomBattleBuffTriggerInfo> phantomBattleBuffTriggerInfo_ = new RepeatedField<PhantomBattleBuffTriggerInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleBuffTriggerInfo> PhantomBattleBuffTriggerInfo => phantomBattleBuffTriggerInfo_;

	public static PhantomBattleBuffTriggerInfoNotify Create()
	{
		return new PhantomBattleBuffTriggerInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBuffTriggerInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBuffTriggerInfoNotify(PhantomBattleBuffTriggerInfoNotify other)
		: this()
	{
		phantomBattleBuffTriggerInfo_ = other.phantomBattleBuffTriggerInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBuffTriggerInfoNotify Clone()
	{
		return new PhantomBattleBuffTriggerInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleBuffTriggerInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleBuffTriggerInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!phantomBattleBuffTriggerInfo_.Equals(other.phantomBattleBuffTriggerInfo_))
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
		num ^= ((object)phantomBattleBuffTriggerInfo_).GetHashCode();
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
		phantomBattleBuffTriggerInfo_.WriteTo(ref output, _repeated_phantomBattleBuffTriggerInfo_codec);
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
		num += phantomBattleBuffTriggerInfo_.CalculateSize(_repeated_phantomBattleBuffTriggerInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleBuffTriggerInfoNotify other)
	{
		if (other != null)
		{
			phantomBattleBuffTriggerInfo_.Add((IEnumerable<PhantomBattleBuffTriggerInfo>)other.phantomBattleBuffTriggerInfo_);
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
			if (num != 98)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				phantomBattleBuffTriggerInfo_.AddEntriesFrom(ref input, _repeated_phantomBattleBuffTriggerInfo_codec);
			}
		}
	}
}

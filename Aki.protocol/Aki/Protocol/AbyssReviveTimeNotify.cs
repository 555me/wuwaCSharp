using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AbyssReviveTimeNotify)]
public sealed class AbyssReviveTimeNotify : IMessage<AbyssReviveTimeNotify>, IMessage, IEquatable<AbyssReviveTimeNotify>, IDeepCloneable<AbyssReviveTimeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ReviveTimeListFieldNumber = 10;

	private static readonly FieldCodec<AbyssEntityReviveTime> _repeated_reviveTimeList_codec = FieldCodec.ForMessage<AbyssEntityReviveTime>(82u, AbyssEntityReviveTime.Parser);

	private readonly RepeatedField<AbyssEntityReviveTime> reviveTimeList_ = new RepeatedField<AbyssEntityReviveTime>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AbyssEntityReviveTime> ReviveTimeList => reviveTimeList_;

	public static AbyssReviveTimeNotify Create()
	{
		return new AbyssReviveTimeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssReviveTimeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssReviveTimeNotify(AbyssReviveTimeNotify other)
		: this()
	{
		reviveTimeList_ = other.reviveTimeList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssReviveTimeNotify Clone()
	{
		return new AbyssReviveTimeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssReviveTimeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssReviveTimeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!reviveTimeList_.Equals(other.reviveTimeList_))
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
		num ^= ((object)reviveTimeList_).GetHashCode();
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
		reviveTimeList_.WriteTo(ref output, _repeated_reviveTimeList_codec);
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
		num += reviveTimeList_.CalculateSize(_repeated_reviveTimeList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssReviveTimeNotify other)
	{
		if (other != null)
		{
			reviveTimeList_.Add((IEnumerable<AbyssEntityReviveTime>)other.reviveTimeList_);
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
			if (num != 82)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				reviveTimeList_.AddEntriesFrom(ref input, _repeated_reviveTimeList_codec);
			}
		}
	}
}

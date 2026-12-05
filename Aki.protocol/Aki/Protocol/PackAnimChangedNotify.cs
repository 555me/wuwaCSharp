using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PackAnimChangedNotify)]
public sealed class PackAnimChangedNotify : IMessage<PackAnimChangedNotify>, IMessage, IEquatable<PackAnimChangedNotify>, IDeepCloneable<PackAnimChangedNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityAnimStateFieldNumber = 1;

	private static readonly FieldCodec<AnimStateChangeInfoList> _repeated_entityAnimState_codec = FieldCodec.ForMessage<AnimStateChangeInfoList>(10u, AnimStateChangeInfoList.Parser);

	private readonly RepeatedField<AnimStateChangeInfoList> entityAnimState_ = new RepeatedField<AnimStateChangeInfoList>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AnimStateChangeInfoList> EntityAnimState => entityAnimState_;

	public static PackAnimChangedNotify Create()
	{
		return new PackAnimChangedNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PackAnimChangedNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PackAnimChangedNotify(PackAnimChangedNotify other)
		: this()
	{
		entityAnimState_ = other.entityAnimState_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PackAnimChangedNotify Clone()
	{
		return new PackAnimChangedNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PackAnimChangedNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PackAnimChangedNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!entityAnimState_.Equals(other.entityAnimState_))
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
		num ^= ((object)entityAnimState_).GetHashCode();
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
		entityAnimState_.WriteTo(ref output, _repeated_entityAnimState_codec);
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
		num += entityAnimState_.CalculateSize(_repeated_entityAnimState_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PackAnimChangedNotify other)
	{
		if (other != null)
		{
			entityAnimState_.Add((IEnumerable<AnimStateChangeInfoList>)other.entityAnimState_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				entityAnimState_.AddEntriesFrom(ref input, _repeated_entityAnimState_codec);
			}
		}
	}
}

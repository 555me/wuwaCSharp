using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AttributeEventEffectData : IMessage<AttributeEventEffectData>, IMessage, IEquatable<AttributeEventEffectData>, IDeepCloneable<AttributeEventEffectData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TriggeredActiveHandlesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_triggeredActiveHandles_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> triggeredActiveHandles_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TriggeredActiveHandles => triggeredActiveHandles_;

	public static AttributeEventEffectData Create()
	{
		return new AttributeEventEffectData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttributeEventEffectData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttributeEventEffectData(AttributeEventEffectData other)
		: this()
	{
		triggeredActiveHandles_ = other.triggeredActiveHandles_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttributeEventEffectData Clone()
	{
		return new AttributeEventEffectData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AttributeEventEffectData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AttributeEventEffectData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!triggeredActiveHandles_.Equals(other.triggeredActiveHandles_))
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
		num ^= ((object)triggeredActiveHandles_).GetHashCode();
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
		triggeredActiveHandles_.WriteTo(ref output, _repeated_triggeredActiveHandles_codec);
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
		num += triggeredActiveHandles_.CalculateSize(_repeated_triggeredActiveHandles_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AttributeEventEffectData other)
	{
		if (other != null)
		{
			triggeredActiveHandles_.Add((IEnumerable<int>)other.triggeredActiveHandles_);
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
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				triggeredActiveHandles_.AddEntriesFrom(ref input, _repeated_triggeredActiveHandles_codec);
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KurotatoPropertyUpdateNotify)]
public sealed class KurotatoPropertyUpdateNotify : IMessage<KurotatoPropertyUpdateNotify>, IMessage, IEquatable<KurotatoPropertyUpdateNotify>, IDeepCloneable<KurotatoPropertyUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PropertyValuesFieldNumber = 1;

	private static readonly Codec<int, int> _map_propertyValues_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 10u);

	private readonly MapField<int, int> propertyValues_ = new MapField<int, int>();

	public const int LockedPropertyValuesFieldNumber = 8;

	private static readonly Codec<int, int> _map_lockedPropertyValues_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 66u);

	private readonly MapField<int, int> lockedPropertyValues_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> PropertyValues => propertyValues_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> LockedPropertyValues => lockedPropertyValues_;

	public static KurotatoPropertyUpdateNotify Create()
	{
		return new KurotatoPropertyUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoPropertyUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoPropertyUpdateNotify(KurotatoPropertyUpdateNotify other)
		: this()
	{
		propertyValues_ = other.propertyValues_.Clone();
		lockedPropertyValues_ = other.lockedPropertyValues_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoPropertyUpdateNotify Clone()
	{
		return new KurotatoPropertyUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoPropertyUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoPropertyUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!PropertyValues.Equals(other.PropertyValues))
		{
			return false;
		}
		if (!LockedPropertyValues.Equals(other.LockedPropertyValues))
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
		num ^= ((object)PropertyValues).GetHashCode();
		num ^= ((object)LockedPropertyValues).GetHashCode();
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
		propertyValues_.WriteTo(ref output, _map_propertyValues_codec);
		lockedPropertyValues_.WriteTo(ref output, _map_lockedPropertyValues_codec);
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
		num += propertyValues_.CalculateSize(_map_propertyValues_codec);
		num += lockedPropertyValues_.CalculateSize(_map_lockedPropertyValues_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoPropertyUpdateNotify other)
	{
		if (other != null)
		{
			propertyValues_.MergeFrom((IDictionary<int, int>)other.propertyValues_);
			lockedPropertyValues_.MergeFrom((IDictionary<int, int>)other.lockedPropertyValues_);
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
				propertyValues_.AddEntriesFrom(ref input, _map_propertyValues_codec);
				break;
			case 66u:
				lockedPropertyValues_.AddEntriesFrom(ref input, _map_lockedPropertyValues_codec);
				break;
			}
		}
	}
}

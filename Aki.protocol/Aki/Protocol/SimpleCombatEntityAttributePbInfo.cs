using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SimpleCombatEntityAttributePbInfo : IMessage<SimpleCombatEntityAttributePbInfo>, IMessage, IEquatable<SimpleCombatEntityAttributePbInfo>, IDeepCloneable<SimpleCombatEntityAttributePbInfo>, IBufferMessage
{
	private static readonly MessageParser<SimpleCombatEntityAttributePbInfo> _parser = new MessageParser<SimpleCombatEntityAttributePbInfo>((Func<SimpleCombatEntityAttributePbInfo>)(() => new SimpleCombatEntityAttributePbInfo()));

	private UnknownFieldSet _unknownFields;

	public const int AttributeMapFieldNumber = 1;

	private static readonly Codec<int, int> _map_attributeMap_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 10u);

	private readonly MapField<int, int> attributeMap_ = new MapField<int, int>();

	public const int LockedAttributeMapFieldNumber = 2;

	private static readonly Codec<int, int> _map_lockedAttributeMap_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 18u);

	private readonly MapField<int, int> lockedAttributeMap_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SimpleCombatEntityAttributePbInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> AttributeMap => attributeMap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> LockedAttributeMap => lockedAttributeMap_;

	public static SimpleCombatEntityAttributePbInfo Create()
	{
		return new SimpleCombatEntityAttributePbInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatEntityAttributePbInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatEntityAttributePbInfo(SimpleCombatEntityAttributePbInfo other)
		: this()
	{
		attributeMap_ = other.attributeMap_.Clone();
		lockedAttributeMap_ = other.lockedAttributeMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatEntityAttributePbInfo Clone()
	{
		return new SimpleCombatEntityAttributePbInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SimpleCombatEntityAttributePbInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SimpleCombatEntityAttributePbInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!AttributeMap.Equals(other.AttributeMap))
		{
			return false;
		}
		if (!LockedAttributeMap.Equals(other.LockedAttributeMap))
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
		num ^= ((object)AttributeMap).GetHashCode();
		num ^= ((object)LockedAttributeMap).GetHashCode();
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
		attributeMap_.WriteTo(ref output, _map_attributeMap_codec);
		lockedAttributeMap_.WriteTo(ref output, _map_lockedAttributeMap_codec);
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
		num += attributeMap_.CalculateSize(_map_attributeMap_codec);
		num += lockedAttributeMap_.CalculateSize(_map_lockedAttributeMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SimpleCombatEntityAttributePbInfo other)
	{
		if (other != null)
		{
			attributeMap_.MergeFrom((IDictionary<int, int>)other.attributeMap_);
			lockedAttributeMap_.MergeFrom((IDictionary<int, int>)other.lockedAttributeMap_);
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
				attributeMap_.AddEntriesFrom(ref input, _map_attributeMap_codec);
				break;
			case 18u:
				lockedAttributeMap_.AddEntriesFrom(ref input, _map_lockedAttributeMap_codec);
				break;
			}
		}
	}
}

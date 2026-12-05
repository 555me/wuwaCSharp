using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SimpleCombatEntitySyncAttributePush)]
public sealed class SimpleCombatEntitySyncAttributePush : IMessage<SimpleCombatEntitySyncAttributePush>, IMessage, IEquatable<SimpleCombatEntitySyncAttributePush>, IDeepCloneable<SimpleCombatEntitySyncAttributePush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityAttributeMapFieldNumber = 5;

	private static readonly Codec<long, SimpleCombatEntityAttributePbInfo> _map_entityAttributeMap_codec = new Codec<long, SimpleCombatEntityAttributePbInfo>(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage<SimpleCombatEntityAttributePbInfo>(18u, SimpleCombatEntityAttributePbInfo.Parser), 42u);

	private readonly MapField<long, SimpleCombatEntityAttributePbInfo> entityAttributeMap_ = new MapField<long, SimpleCombatEntityAttributePbInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<long, SimpleCombatEntityAttributePbInfo> EntityAttributeMap => entityAttributeMap_;

	public static SimpleCombatEntitySyncAttributePush Create()
	{
		return new SimpleCombatEntitySyncAttributePush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatEntitySyncAttributePush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatEntitySyncAttributePush(SimpleCombatEntitySyncAttributePush other)
		: this()
	{
		entityAttributeMap_ = other.entityAttributeMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatEntitySyncAttributePush Clone()
	{
		return new SimpleCombatEntitySyncAttributePush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SimpleCombatEntitySyncAttributePush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SimpleCombatEntitySyncAttributePush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!EntityAttributeMap.Equals(other.EntityAttributeMap))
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
		num ^= ((object)EntityAttributeMap).GetHashCode();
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
		entityAttributeMap_.WriteTo(ref output, _map_entityAttributeMap_codec);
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
		num += entityAttributeMap_.CalculateSize(_map_entityAttributeMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SimpleCombatEntitySyncAttributePush other)
	{
		if (other != null)
		{
			entityAttributeMap_.MergeFrom((IDictionary<long, SimpleCombatEntityAttributePbInfo>)other.entityAttributeMap_);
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
			if (num != 42)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				entityAttributeMap_.AddEntriesFrom(ref input, _map_entityAttributeMap_codec);
			}
		}
	}
}

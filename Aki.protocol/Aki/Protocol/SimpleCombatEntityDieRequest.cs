using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SimpleCombatEntityDieRequest)]
public sealed class SimpleCombatEntityDieRequest : IMessage<SimpleCombatEntityDieRequest>, IMessage, IEquatable<SimpleCombatEntityDieRequest>, IDeepCloneable<SimpleCombatEntityDieRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityDieCtxMapFieldNumber = 13;

	private static readonly Codec<long, SimpleCombatEntityDieContext> _map_entityDieCtxMap_codec = new Codec<long, SimpleCombatEntityDieContext>(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage<SimpleCombatEntityDieContext>(18u, SimpleCombatEntityDieContext.Parser), 106u);

	private readonly MapField<long, SimpleCombatEntityDieContext> entityDieCtxMap_ = new MapField<long, SimpleCombatEntityDieContext>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<long, SimpleCombatEntityDieContext> EntityDieCtxMap => entityDieCtxMap_;

	public static SimpleCombatEntityDieRequest Create()
	{
		return new SimpleCombatEntityDieRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatEntityDieRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatEntityDieRequest(SimpleCombatEntityDieRequest other)
		: this()
	{
		entityDieCtxMap_ = other.entityDieCtxMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatEntityDieRequest Clone()
	{
		return new SimpleCombatEntityDieRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SimpleCombatEntityDieRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SimpleCombatEntityDieRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!EntityDieCtxMap.Equals(other.EntityDieCtxMap))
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
		num ^= ((object)EntityDieCtxMap).GetHashCode();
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
		entityDieCtxMap_.WriteTo(ref output, _map_entityDieCtxMap_codec);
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
		num += entityDieCtxMap_.CalculateSize(_map_entityDieCtxMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SimpleCombatEntityDieRequest other)
	{
		if (other != null)
		{
			entityDieCtxMap_.MergeFrom((IDictionary<long, SimpleCombatEntityDieContext>)other.entityDieCtxMap_);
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				entityDieCtxMap_.AddEntriesFrom(ref input, _map_entityDieCtxMap_codec);
			}
		}
	}
}

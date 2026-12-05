using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KurotatoSyncEntityDealDamagePush)]
public sealed class KurotatoSyncEntityDealDamagePush : IMessage<KurotatoSyncEntityDealDamagePush>, IMessage, IEquatable<KurotatoSyncEntityDealDamagePush>, IDeepCloneable<KurotatoSyncEntityDealDamagePush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityDealDamagesFieldNumber = 7;

	private static readonly Codec<long, int> _map_entityDealDamages_codec = new Codec<long, int>(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForInt32(16u, 0), 58u);

	private readonly MapField<long, int> entityDealDamages_ = new MapField<long, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<long, int> EntityDealDamages => entityDealDamages_;

	public static KurotatoSyncEntityDealDamagePush Create()
	{
		return new KurotatoSyncEntityDealDamagePush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoSyncEntityDealDamagePush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoSyncEntityDealDamagePush(KurotatoSyncEntityDealDamagePush other)
		: this()
	{
		entityDealDamages_ = other.entityDealDamages_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoSyncEntityDealDamagePush Clone()
	{
		return new KurotatoSyncEntityDealDamagePush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoSyncEntityDealDamagePush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoSyncEntityDealDamagePush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!EntityDealDamages.Equals(other.EntityDealDamages))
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
		num ^= ((object)EntityDealDamages).GetHashCode();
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
		entityDealDamages_.WriteTo(ref output, _map_entityDealDamages_codec);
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
		num += entityDealDamages_.CalculateSize(_map_entityDealDamages_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoSyncEntityDealDamagePush other)
	{
		if (other != null)
		{
			entityDealDamages_.MergeFrom((IDictionary<long, int>)other.entityDealDamages_);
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
			if (num != 58)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				entityDealDamages_.AddEntriesFrom(ref input, _map_entityDealDamages_codec);
			}
		}
	}
}

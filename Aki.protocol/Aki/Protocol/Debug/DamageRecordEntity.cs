using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Debug;

public sealed class DamageRecordEntity : IMessage<DamageRecordEntity>, IMessage, IEquatable<DamageRecordEntity>, IDeepCloneable<DamageRecordEntity>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 1;

	private long entityId_;

	public const int BuffIdsFieldNumber = 2;

	private static readonly FieldCodec<long> _repeated_buffIds_codec = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> buffIds_ = new RepeatedField<long>();

	public const int AttrFieldNumber = 3;

	private static readonly FieldCodec<GameplayAttributeData> _repeated_attr_codec = FieldCodec.ForMessage<GameplayAttributeData>(26u, GameplayAttributeData.Parser);

	private readonly RepeatedField<GameplayAttributeData> attr_ = new RepeatedField<GameplayAttributeData>();

	public const int AttrSnapshotFieldNumber = 4;

	private static readonly FieldCodec<GameplayAttributeData> _repeated_attrSnapshot_codec = FieldCodec.ForMessage<GameplayAttributeData>(34u, GameplayAttributeData.Parser);

	private readonly RepeatedField<GameplayAttributeData> attrSnapshot_ = new RepeatedField<GameplayAttributeData>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> BuffIds => buffIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GameplayAttributeData> Attr => attr_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GameplayAttributeData> AttrSnapshot => attrSnapshot_;

	public static DamageRecordEntity Create()
	{
		return new DamageRecordEntity();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageRecordEntity()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageRecordEntity(DamageRecordEntity other)
		: this()
	{
		entityId_ = other.entityId_;
		buffIds_ = other.buffIds_.Clone();
		attr_ = other.attr_.Clone();
		attrSnapshot_ = other.attrSnapshot_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageRecordEntity Clone()
	{
		return new DamageRecordEntity(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DamageRecordEntity);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DamageRecordEntity other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (!buffIds_.Equals(other.buffIds_))
		{
			return false;
		}
		if (!attr_.Equals(other.attr_))
		{
			return false;
		}
		if (!attrSnapshot_.Equals(other.attrSnapshot_))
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		num ^= ((object)buffIds_).GetHashCode();
		num ^= ((object)attr_).GetHashCode();
		num ^= ((object)attrSnapshot_).GetHashCode();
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
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(EntityId);
		}
		buffIds_.WriteTo(ref output, _repeated_buffIds_codec);
		attr_.WriteTo(ref output, _repeated_attr_codec);
		attrSnapshot_.WriteTo(ref output, _repeated_attrSnapshot_codec);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		num += buffIds_.CalculateSize(_repeated_buffIds_codec);
		num += attr_.CalculateSize(_repeated_attr_codec);
		num += attrSnapshot_.CalculateSize(_repeated_attrSnapshot_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DamageRecordEntity other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			buffIds_.Add((IEnumerable<long>)other.buffIds_);
			attr_.Add((IEnumerable<GameplayAttributeData>)other.attr_);
			attrSnapshot_.Add((IEnumerable<GameplayAttributeData>)other.attrSnapshot_);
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
			case 8u:
				EntityId = input.ReadInt64();
				break;
			case 16u:
			case 18u:
				buffIds_.AddEntriesFrom(ref input, _repeated_buffIds_codec);
				break;
			case 26u:
				attr_.AddEntriesFrom(ref input, _repeated_attr_codec);
				break;
			case 34u:
				attrSnapshot_.AddEntriesFrom(ref input, _repeated_attrSnapshot_codec);
				break;
			}
		}
	}
}

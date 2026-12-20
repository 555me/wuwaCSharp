using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TargetGearHitRequest)]
public sealed class TargetGearHitRequest : IMessage<TargetGearHitRequest>, IMessage, IEquatable<TargetGearHitRequest>, IDeepCloneable<TargetGearHitRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 10;

	private long entityId_;

	public const int BulletTypesFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_bulletTypes_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> bulletTypes_ = new RepeatedField<int>();

	public const int BulletIdFieldNumber = 3;

	private int bulletId_;

	public const int HitPartsFieldNumber = 12;

	private static readonly FieldCodec<string> _repeated_hitParts_codec = FieldCodec.ForString(98u);

	private readonly RepeatedField<string> hitParts_ = new RepeatedField<string>();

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
	public RepeatedField<int> BulletTypes => bulletTypes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BulletId
	{
		get
		{
			return bulletId_;
		}
		set
		{
			bulletId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> HitParts => hitParts_;

	public static TargetGearHitRequest Create()
	{
		return new TargetGearHitRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TargetGearHitRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TargetGearHitRequest(TargetGearHitRequest other)
		: this()
	{
		entityId_ = other.entityId_;
		bulletTypes_ = other.bulletTypes_.Clone();
		bulletId_ = other.bulletId_;
		hitParts_ = other.hitParts_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TargetGearHitRequest Clone()
	{
		return new TargetGearHitRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TargetGearHitRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TargetGearHitRequest other)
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
		if (!bulletTypes_.Equals(other.bulletTypes_))
		{
			return false;
		}
		if (BulletId != other.BulletId)
		{
			return false;
		}
		if (!hitParts_.Equals(other.hitParts_))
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
		num ^= ((object)bulletTypes_).GetHashCode();
		if (BulletId != 0)
		{
			num ^= BulletId.GetHashCode();
		}
		num ^= ((object)hitParts_).GetHashCode();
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
		if (BulletId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(BulletId);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(EntityId);
		}
		bulletTypes_.WriteTo(ref output, _repeated_bulletTypes_codec);
		hitParts_.WriteTo(ref output, _repeated_hitParts_codec);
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
		num += bulletTypes_.CalculateSize(_repeated_bulletTypes_codec);
		if (BulletId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BulletId);
		}
		num += hitParts_.CalculateSize(_repeated_hitParts_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TargetGearHitRequest other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			bulletTypes_.Add((IEnumerable<int>)other.bulletTypes_);
			if (other.BulletId != 0)
			{
				BulletId = other.BulletId;
			}
			hitParts_.Add((IEnumerable<string>)other.hitParts_);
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
			case 24u:
				BulletId = input.ReadInt32();
				break;
			case 80u:
				EntityId = input.ReadInt64();
				break;
			case 88u:
			case 90u:
				bulletTypes_.AddEntriesFrom(ref input, _repeated_bulletTypes_codec);
				break;
			case 98u:
				hitParts_.AddEntriesFrom(ref input, _repeated_hitParts_codec);
				break;
			}
		}
	}
}

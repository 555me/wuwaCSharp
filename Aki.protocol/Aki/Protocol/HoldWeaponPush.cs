using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HoldWeaponPush)]
public sealed class HoldWeaponPush : IMessage<HoldWeaponPush>, IMessage, IEquatable<HoldWeaponPush>, IDeepCloneable<HoldWeaponPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 10;

	private long entityId_;

	public const int WeaponEntityIdFieldNumber = 8;

	private long weaponEntityId_;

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
	public long WeaponEntityId
	{
		get
		{
			return weaponEntityId_;
		}
		set
		{
			weaponEntityId_ = value;
		}
	}

	public static HoldWeaponPush Create()
	{
		return new HoldWeaponPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HoldWeaponPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HoldWeaponPush(HoldWeaponPush other)
		: this()
	{
		entityId_ = other.entityId_;
		weaponEntityId_ = other.weaponEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HoldWeaponPush Clone()
	{
		return new HoldWeaponPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HoldWeaponPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HoldWeaponPush other)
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
		if (WeaponEntityId != other.WeaponEntityId)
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
		if (WeaponEntityId != 0L)
		{
			num ^= WeaponEntityId.GetHashCode();
		}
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
		if (WeaponEntityId != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(WeaponEntityId);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(EntityId);
		}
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
		if (WeaponEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(WeaponEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HoldWeaponPush other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.WeaponEntityId != 0L)
			{
				WeaponEntityId = other.WeaponEntityId;
			}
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
			case 64u:
				WeaponEntityId = input.ReadInt64();
				break;
			case 80u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}

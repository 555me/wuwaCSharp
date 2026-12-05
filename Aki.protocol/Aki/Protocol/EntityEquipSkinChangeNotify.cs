using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityEquipSkinChangeNotify)]
public sealed class EntityEquipSkinChangeNotify : IMessage<EntityEquipSkinChangeNotify>, IMessage, IEquatable<EntityEquipSkinChangeNotify>, IDeepCloneable<EntityEquipSkinChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 5;

	private long entityId_;

	public const int RoleWeaponSkinComponentFieldNumber = 12;

	private RoleWeaponSkinComponentPb roleWeaponSkinComponent_;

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
	public RoleWeaponSkinComponentPb RoleWeaponSkinComponent
	{
		get
		{
			return roleWeaponSkinComponent_;
		}
		set
		{
			roleWeaponSkinComponent_ = value;
		}
	}

	public static EntityEquipSkinChangeNotify Create()
	{
		return new EntityEquipSkinChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityEquipSkinChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityEquipSkinChangeNotify(EntityEquipSkinChangeNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		roleWeaponSkinComponent_ = ((other.roleWeaponSkinComponent_ != null) ? other.roleWeaponSkinComponent_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityEquipSkinChangeNotify Clone()
	{
		return new EntityEquipSkinChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityEquipSkinChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityEquipSkinChangeNotify other)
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
		if (!object.Equals(RoleWeaponSkinComponent, other.RoleWeaponSkinComponent))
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
		if (roleWeaponSkinComponent_ != null)
		{
			num ^= RoleWeaponSkinComponent.GetHashCode();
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
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(EntityId);
		}
		if (roleWeaponSkinComponent_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)RoleWeaponSkinComponent);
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
		if (roleWeaponSkinComponent_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleWeaponSkinComponent);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityEquipSkinChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.roleWeaponSkinComponent_ != null)
		{
			if (roleWeaponSkinComponent_ == null)
			{
				RoleWeaponSkinComponent = new RoleWeaponSkinComponentPb();
			}
			RoleWeaponSkinComponent.MergeFrom(other.RoleWeaponSkinComponent);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 40u:
				EntityId = input.ReadInt64();
				break;
			case 98u:
				if (roleWeaponSkinComponent_ == null)
				{
					RoleWeaponSkinComponent = new RoleWeaponSkinComponentPb();
				}
				input.ReadMessage((IMessage)(object)RoleWeaponSkinComponent);
				break;
			}
		}
	}
}

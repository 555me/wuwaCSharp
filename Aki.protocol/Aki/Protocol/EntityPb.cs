using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EntityPb : IMessage<EntityPb>, IMessage, IEquatable<EntityPb>, IDeepCloneable<EntityPb>, IBufferMessage
{
	private static readonly MessageParser<EntityPb> _parser = new MessageParser<EntityPb>((Func<EntityPb>)(() => new EntityPb()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IdFieldNumber = 1;

	private long id_;

	public const int ConfigIdFieldNumber = 2;

	private int configId_;

	public const int ConfigTypeFieldNumber = 3;

	private EntityConfigType configType_;

	public const int EntityTypeFieldNumber = 4;

	private int entityType_;

	public const int PosFieldNumber = 5;

	private Vector pos_;

	public const int RotFieldNumber = 6;

	private Rotator rot_;

	public const int InitPosFieldNumber = 7;

	private Vector initPos_;

	public const int LivingStatusFieldNumber = 8;

	private LivingStatus livingStatus_;

	public const int IsVisibleFieldNumber = 9;

	private bool isVisible_;

	public const int PlayerIdFieldNumber = 10;

	private int playerId_;

	public const int ComponentPbsFieldNumber = 11;

	private static readonly FieldCodec<EntityComponentPb> _repeated_componentPbs_codec = FieldCodec.ForMessage<EntityComponentPb>(90u, EntityComponentPb.Parser);

	private readonly RepeatedField<EntityComponentPb> componentPbs_ = new RepeatedField<EntityComponentPb>();

	public const int DurabilityValueFieldNumber = 12;

	private int durabilityValue_;

	public const int EntityStateFieldNumber = 13;

	private EntityState entityState_;

	public const int InitLinearVelocityFieldNumber = 14;

	private Vector initLinearVelocity_;

	public const int IsPosAbnormalFieldNumber = 15;

	private bool isPosAbnormal_;

	public const int PrefabIdFieldNumber = 17;

	private int prefabId_;

	public const int PrefabIncIdFieldNumber = 18;

	private long prefabIncId_;

	public const int SubEntityTypeFieldNumber = 19;

	private int subEntityType_;

	public const int CampFieldNumber = 20;

	private static readonly int CampDefaultValue = 0;

	private int camp_;

	public const int OwnerIncIdFieldNumber = 21;

	private long ownerIncId_;

	public const int GravityDirectionFieldNumber = 22;

	private Vector gravityDirection_;

	public const int RoleSkinIdFieldNumber = 23;

	private int roleSkinId_;

	public const int IsActorVisibleFieldNumber = 24;

	private bool isActorVisible_;

	public const int GlideWingSkinIdFieldNumber = 25;

	private int glideWingSkinId_;

	public const int GlideBrollySkinIdFieldNumber = 26;

	private int glideBrollySkinId_;

	public const int IsSnapFieldNumber = 27;

	private bool isSnap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EntityPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityConfigType ConfigType
	{
		get
		{
			return configType_;
		}
		set
		{
			configType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityType
	{
		get
		{
			return entityType_;
		}
		set
		{
			entityType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Pos
	{
		get
		{
			return pos_;
		}
		set
		{
			pos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator Rot
	{
		get
		{
			return rot_;
		}
		set
		{
			rot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector InitPos
	{
		get
		{
			return initPos_;
		}
		set
		{
			initPos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LivingStatus LivingStatus
	{
		get
		{
			return livingStatus_;
		}
		set
		{
			livingStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsVisible
	{
		get
		{
			return isVisible_;
		}
		set
		{
			isVisible_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EntityComponentPb> ComponentPbs => componentPbs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DurabilityValue
	{
		get
		{
			return durabilityValue_;
		}
		set
		{
			durabilityValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityState EntityState
	{
		get
		{
			return entityState_;
		}
		set
		{
			entityState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector InitLinearVelocity
	{
		get
		{
			return initLinearVelocity_;
		}
		set
		{
			initLinearVelocity_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsPosAbnormal
	{
		get
		{
			return isPosAbnormal_;
		}
		set
		{
			isPosAbnormal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PrefabId
	{
		get
		{
			return prefabId_;
		}
		set
		{
			prefabId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PrefabIncId
	{
		get
		{
			return prefabIncId_;
		}
		set
		{
			prefabIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SubEntityType
	{
		get
		{
			return subEntityType_;
		}
		set
		{
			subEntityType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Camp
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return camp_;
			}
			return CampDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			camp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCamp => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OwnerIncId
	{
		get
		{
			return ownerIncId_;
		}
		set
		{
			ownerIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector GravityDirection
	{
		get
		{
			return gravityDirection_;
		}
		set
		{
			gravityDirection_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleSkinId
	{
		get
		{
			return roleSkinId_;
		}
		set
		{
			roleSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsActorVisible
	{
		get
		{
			return isActorVisible_;
		}
		set
		{
			isActorVisible_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GlideWingSkinId
	{
		get
		{
			return glideWingSkinId_;
		}
		set
		{
			glideWingSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GlideBrollySkinId
	{
		get
		{
			return glideBrollySkinId_;
		}
		set
		{
			glideBrollySkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSnap
	{
		get
		{
			return isSnap_;
		}
		set
		{
			isSnap_ = value;
		}
	}

	public static EntityPb Create()
	{
		return new EntityPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityPb(EntityPb other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		id_ = other.id_;
		configId_ = other.configId_;
		configType_ = other.configType_;
		entityType_ = other.entityType_;
		pos_ = ((other.pos_ != null) ? other.pos_.Clone() : null);
		rot_ = ((other.rot_ != null) ? other.rot_.Clone() : null);
		initPos_ = ((other.initPos_ != null) ? other.initPos_.Clone() : null);
		livingStatus_ = other.livingStatus_;
		isVisible_ = other.isVisible_;
		playerId_ = other.playerId_;
		componentPbs_ = other.componentPbs_.Clone();
		durabilityValue_ = other.durabilityValue_;
		entityState_ = other.entityState_;
		initLinearVelocity_ = ((other.initLinearVelocity_ != null) ? other.initLinearVelocity_.Clone() : null);
		isPosAbnormal_ = other.isPosAbnormal_;
		prefabId_ = other.prefabId_;
		prefabIncId_ = other.prefabIncId_;
		subEntityType_ = other.subEntityType_;
		camp_ = other.camp_;
		ownerIncId_ = other.ownerIncId_;
		gravityDirection_ = ((other.gravityDirection_ != null) ? other.gravityDirection_.Clone() : null);
		roleSkinId_ = other.roleSkinId_;
		isActorVisible_ = other.isActorVisible_;
		glideWingSkinId_ = other.glideWingSkinId_;
		glideBrollySkinId_ = other.glideBrollySkinId_;
		isSnap_ = other.isSnap_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityPb Clone()
	{
		return new EntityPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCamp()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (ConfigType != other.ConfigType)
		{
			return false;
		}
		if (EntityType != other.EntityType)
		{
			return false;
		}
		if (!object.Equals(Pos, other.Pos))
		{
			return false;
		}
		if (!object.Equals(Rot, other.Rot))
		{
			return false;
		}
		if (!object.Equals(InitPos, other.InitPos))
		{
			return false;
		}
		if (LivingStatus != other.LivingStatus)
		{
			return false;
		}
		if (IsVisible != other.IsVisible)
		{
			return false;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (!componentPbs_.Equals(other.componentPbs_))
		{
			return false;
		}
		if (DurabilityValue != other.DurabilityValue)
		{
			return false;
		}
		if (EntityState != other.EntityState)
		{
			return false;
		}
		if (!object.Equals(InitLinearVelocity, other.InitLinearVelocity))
		{
			return false;
		}
		if (IsPosAbnormal != other.IsPosAbnormal)
		{
			return false;
		}
		if (PrefabId != other.PrefabId)
		{
			return false;
		}
		if (PrefabIncId != other.PrefabIncId)
		{
			return false;
		}
		if (SubEntityType != other.SubEntityType)
		{
			return false;
		}
		if (Camp != other.Camp)
		{
			return false;
		}
		if (OwnerIncId != other.OwnerIncId)
		{
			return false;
		}
		if (!object.Equals(GravityDirection, other.GravityDirection))
		{
			return false;
		}
		if (RoleSkinId != other.RoleSkinId)
		{
			return false;
		}
		if (IsActorVisible != other.IsActorVisible)
		{
			return false;
		}
		if (GlideWingSkinId != other.GlideWingSkinId)
		{
			return false;
		}
		if (GlideBrollySkinId != other.GlideBrollySkinId)
		{
			return false;
		}
		if (IsSnap != other.IsSnap)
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
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (ConfigType != EntityConfigType.OldEntity)
		{
			num ^= ConfigType.GetHashCode();
		}
		if (EntityType != 0)
		{
			num ^= EntityType.GetHashCode();
		}
		if (pos_ != null)
		{
			num ^= Pos.GetHashCode();
		}
		if (rot_ != null)
		{
			num ^= Rot.GetHashCode();
		}
		if (initPos_ != null)
		{
			num ^= InitPos.GetHashCode();
		}
		if (LivingStatus != LivingStatus.Alive)
		{
			num ^= LivingStatus.GetHashCode();
		}
		if (IsVisible)
		{
			num ^= IsVisible.GetHashCode();
		}
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		num ^= ((object)componentPbs_).GetHashCode();
		if (DurabilityValue != 0)
		{
			num ^= DurabilityValue.GetHashCode();
		}
		if (EntityState != EntityState.Default)
		{
			num ^= EntityState.GetHashCode();
		}
		if (initLinearVelocity_ != null)
		{
			num ^= InitLinearVelocity.GetHashCode();
		}
		if (IsPosAbnormal)
		{
			num ^= IsPosAbnormal.GetHashCode();
		}
		if (PrefabId != 0)
		{
			num ^= PrefabId.GetHashCode();
		}
		if (PrefabIncId != 0L)
		{
			num ^= PrefabIncId.GetHashCode();
		}
		if (SubEntityType != 0)
		{
			num ^= SubEntityType.GetHashCode();
		}
		if (HasCamp)
		{
			num ^= Camp.GetHashCode();
		}
		if (OwnerIncId != 0L)
		{
			num ^= OwnerIncId.GetHashCode();
		}
		if (gravityDirection_ != null)
		{
			num ^= GravityDirection.GetHashCode();
		}
		if (RoleSkinId != 0)
		{
			num ^= RoleSkinId.GetHashCode();
		}
		if (IsActorVisible)
		{
			num ^= IsActorVisible.GetHashCode();
		}
		if (GlideWingSkinId != 0)
		{
			num ^= GlideWingSkinId.GetHashCode();
		}
		if (GlideBrollySkinId != 0)
		{
			num ^= GlideBrollySkinId.GetHashCode();
		}
		if (IsSnap)
		{
			num ^= IsSnap.GetHashCode();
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
		if (Id != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(Id);
		}
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ConfigId);
		}
		if (ConfigType != EntityConfigType.OldEntity)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ConfigType);
		}
		if (EntityType != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(EntityType);
		}
		if (pos_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Pos);
		}
		if (rot_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)Rot);
		}
		if (initPos_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)InitPos);
		}
		if (LivingStatus != LivingStatus.Alive)
		{
			output.WriteRawTag((byte)64);
			output.WriteEnum((int)LivingStatus);
		}
		if (IsVisible)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsVisible);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(PlayerId);
		}
		componentPbs_.WriteTo(ref output, _repeated_componentPbs_codec);
		if (DurabilityValue != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(DurabilityValue);
		}
		if (EntityState != EntityState.Default)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)EntityState);
		}
		if (initLinearVelocity_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)InitLinearVelocity);
		}
		if (IsPosAbnormal)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(IsPosAbnormal);
		}
		if (PrefabId != 0)
		{
			output.WriteRawTag((byte)136, (byte)1);
			output.WriteInt32(PrefabId);
		}
		if (PrefabIncId != 0L)
		{
			output.WriteRawTag((byte)144, (byte)1);
			output.WriteInt64(PrefabIncId);
		}
		if (SubEntityType != 0)
		{
			output.WriteRawTag((byte)152, (byte)1);
			output.WriteInt32(SubEntityType);
		}
		if (HasCamp)
		{
			output.WriteRawTag((byte)160, (byte)1);
			output.WriteInt32(Camp);
		}
		if (OwnerIncId != 0L)
		{
			output.WriteRawTag((byte)168, (byte)1);
			output.WriteInt64(OwnerIncId);
		}
		if (gravityDirection_ != null)
		{
			output.WriteRawTag((byte)178, (byte)1);
			output.WriteMessage((IMessage)(object)GravityDirection);
		}
		if (RoleSkinId != 0)
		{
			output.WriteRawTag((byte)184, (byte)1);
			output.WriteInt32(RoleSkinId);
		}
		if (IsActorVisible)
		{
			output.WriteRawTag((byte)192, (byte)1);
			output.WriteBool(IsActorVisible);
		}
		if (GlideWingSkinId != 0)
		{
			output.WriteRawTag((byte)200, (byte)1);
			output.WriteInt32(GlideWingSkinId);
		}
		if (GlideBrollySkinId != 0)
		{
			output.WriteRawTag((byte)208, (byte)1);
			output.WriteInt32(GlideBrollySkinId);
		}
		if (IsSnap)
		{
			output.WriteRawTag((byte)216, (byte)1);
			output.WriteBool(IsSnap);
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
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Id);
		}
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (ConfigType != EntityConfigType.OldEntity)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ConfigType);
		}
		if (EntityType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityType);
		}
		if (pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Pos);
		}
		if (rot_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rot);
		}
		if (initPos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InitPos);
		}
		if (LivingStatus != LivingStatus.Alive)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LivingStatus);
		}
		if (IsVisible)
		{
			num += 2;
		}
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		num += componentPbs_.CalculateSize(_repeated_componentPbs_codec);
		if (DurabilityValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DurabilityValue);
		}
		if (EntityState != EntityState.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EntityState);
		}
		if (initLinearVelocity_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InitLinearVelocity);
		}
		if (IsPosAbnormal)
		{
			num += 2;
		}
		if (PrefabId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PrefabId);
		}
		if (PrefabIncId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(PrefabIncId);
		}
		if (SubEntityType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SubEntityType);
		}
		if (HasCamp)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Camp);
		}
		if (OwnerIncId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(OwnerIncId);
		}
		if (gravityDirection_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GravityDirection);
		}
		if (RoleSkinId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoleSkinId);
		}
		if (IsActorVisible)
		{
			num += 3;
		}
		if (GlideWingSkinId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GlideWingSkinId);
		}
		if (GlideBrollySkinId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GlideBrollySkinId);
		}
		if (IsSnap)
		{
			num += 3;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0L)
		{
			Id = other.Id;
		}
		if (other.ConfigId != 0)
		{
			ConfigId = other.ConfigId;
		}
		if (other.ConfigType != EntityConfigType.OldEntity)
		{
			ConfigType = other.ConfigType;
		}
		if (other.EntityType != 0)
		{
			EntityType = other.EntityType;
		}
		if (other.pos_ != null)
		{
			if (pos_ == null)
			{
				Pos = new Vector();
			}
			Pos.MergeFrom(other.Pos);
		}
		if (other.rot_ != null)
		{
			if (rot_ == null)
			{
				Rot = new Rotator();
			}
			Rot.MergeFrom(other.Rot);
		}
		if (other.initPos_ != null)
		{
			if (initPos_ == null)
			{
				InitPos = new Vector();
			}
			InitPos.MergeFrom(other.InitPos);
		}
		if (other.LivingStatus != LivingStatus.Alive)
		{
			LivingStatus = other.LivingStatus;
		}
		if (other.IsVisible)
		{
			IsVisible = other.IsVisible;
		}
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		componentPbs_.Add((IEnumerable<EntityComponentPb>)other.componentPbs_);
		if (other.DurabilityValue != 0)
		{
			DurabilityValue = other.DurabilityValue;
		}
		if (other.EntityState != EntityState.Default)
		{
			EntityState = other.EntityState;
		}
		if (other.initLinearVelocity_ != null)
		{
			if (initLinearVelocity_ == null)
			{
				InitLinearVelocity = new Vector();
			}
			InitLinearVelocity.MergeFrom(other.InitLinearVelocity);
		}
		if (other.IsPosAbnormal)
		{
			IsPosAbnormal = other.IsPosAbnormal;
		}
		if (other.PrefabId != 0)
		{
			PrefabId = other.PrefabId;
		}
		if (other.PrefabIncId != 0L)
		{
			PrefabIncId = other.PrefabIncId;
		}
		if (other.SubEntityType != 0)
		{
			SubEntityType = other.SubEntityType;
		}
		if (other.HasCamp)
		{
			Camp = other.Camp;
		}
		if (other.OwnerIncId != 0L)
		{
			OwnerIncId = other.OwnerIncId;
		}
		if (other.gravityDirection_ != null)
		{
			if (gravityDirection_ == null)
			{
				GravityDirection = new Vector();
			}
			GravityDirection.MergeFrom(other.GravityDirection);
		}
		if (other.RoleSkinId != 0)
		{
			RoleSkinId = other.RoleSkinId;
		}
		if (other.IsActorVisible)
		{
			IsActorVisible = other.IsActorVisible;
		}
		if (other.GlideWingSkinId != 0)
		{
			GlideWingSkinId = other.GlideWingSkinId;
		}
		if (other.GlideBrollySkinId != 0)
		{
			GlideBrollySkinId = other.GlideBrollySkinId;
		}
		if (other.IsSnap)
		{
			IsSnap = other.IsSnap;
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
			case 8u:
				Id = input.ReadInt64();
				break;
			case 16u:
				ConfigId = input.ReadInt32();
				break;
			case 24u:
				ConfigType = (EntityConfigType)input.ReadEnum();
				break;
			case 32u:
				EntityType = input.ReadInt32();
				break;
			case 42u:
				if (pos_ == null)
				{
					Pos = new Vector();
				}
				input.ReadMessage((IMessage)(object)Pos);
				break;
			case 50u:
				if (rot_ == null)
				{
					Rot = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rot);
				break;
			case 58u:
				if (initPos_ == null)
				{
					InitPos = new Vector();
				}
				input.ReadMessage((IMessage)(object)InitPos);
				break;
			case 64u:
				LivingStatus = (LivingStatus)input.ReadEnum();
				break;
			case 72u:
				IsVisible = input.ReadBool();
				break;
			case 80u:
				PlayerId = input.ReadInt32();
				break;
			case 90u:
				componentPbs_.AddEntriesFrom(ref input, _repeated_componentPbs_codec);
				break;
			case 96u:
				DurabilityValue = input.ReadInt32();
				break;
			case 104u:
				EntityState = (EntityState)input.ReadEnum();
				break;
			case 114u:
				if (initLinearVelocity_ == null)
				{
					InitLinearVelocity = new Vector();
				}
				input.ReadMessage((IMessage)(object)InitLinearVelocity);
				break;
			case 120u:
				IsPosAbnormal = input.ReadBool();
				break;
			case 136u:
				PrefabId = input.ReadInt32();
				break;
			case 144u:
				PrefabIncId = input.ReadInt64();
				break;
			case 152u:
				SubEntityType = input.ReadInt32();
				break;
			case 160u:
				Camp = input.ReadInt32();
				break;
			case 168u:
				OwnerIncId = input.ReadInt64();
				break;
			case 178u:
				if (gravityDirection_ == null)
				{
					GravityDirection = new Vector();
				}
				input.ReadMessage((IMessage)(object)GravityDirection);
				break;
			case 184u:
				RoleSkinId = input.ReadInt32();
				break;
			case 192u:
				IsActorVisible = input.ReadBool();
				break;
			case 200u:
				GlideWingSkinId = input.ReadInt32();
				break;
			case 208u:
				GlideBrollySkinId = input.ReadInt32();
				break;
			case 216u:
				IsSnap = input.ReadBool();
				break;
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CreateBulletRequest)]
public sealed class CreateBulletRequest : IMessage<CreateBulletRequest>, IMessage, IEquatable<CreateBulletRequest>, IDeepCloneable<CreateBulletRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CombatCommonFieldNumber = 3;

	private CombatCommon combatCommon_;

	public const int HandleFieldNumber = 2;

	private ActiveBulletHandle handle_;

	public const int OwnerEntityIdFieldNumber = 14;

	private long ownerEntityId_;

	public const int BulletIdFieldNumber = 12;

	private long bulletId_;

	public const int SkillIdFieldNumber = 15;

	private long skillId_;

	public const int LocationFieldNumber = 6;

	private Vector location_;

	public const int RotationFieldNumber = 11;

	private Rotator rotation_;

	public const int ParentHandleFieldNumber = 1;

	private ActiveBulletHandle parentHandle_;

	public const int TargetIdFieldNumber = 4;

	private long targetId_;

	public const int SpawnEntityIdFieldNumber = 8;

	private long spawnEntityId_;

	public const int SpawnVelocityEntityIdFieldNumber = 10;

	private long spawnVelocityEntityId_;

	public const int IsLocalFieldNumber = 7;

	private bool isLocal_;

	public const int DtTypeFieldNumber = 5;

	private int dtType_;

	public const int RandomInitPosOffsetFieldNumber = 9;

	private Vector randomInitPosOffset_;

	public const int RandomInitSpeedFieldNumber = 13;

	private Vector randomInitSpeed_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatCommon CombatCommon
	{
		get
		{
			return combatCommon_;
		}
		set
		{
			combatCommon_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActiveBulletHandle Handle
	{
		get
		{
			return handle_;
		}
		set
		{
			handle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OwnerEntityId
	{
		get
		{
			return ownerEntityId_;
		}
		set
		{
			ownerEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BulletId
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
	public long SkillId
	{
		get
		{
			return skillId_;
		}
		set
		{
			skillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Location
	{
		get
		{
			return location_;
		}
		set
		{
			location_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator Rotation
	{
		get
		{
			return rotation_;
		}
		set
		{
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActiveBulletHandle ParentHandle
	{
		get
		{
			return parentHandle_;
		}
		set
		{
			parentHandle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TargetId
	{
		get
		{
			return targetId_;
		}
		set
		{
			targetId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SpawnEntityId
	{
		get
		{
			return spawnEntityId_;
		}
		set
		{
			spawnEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SpawnVelocityEntityId
	{
		get
		{
			return spawnVelocityEntityId_;
		}
		set
		{
			spawnVelocityEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsLocal
	{
		get
		{
			return isLocal_;
		}
		set
		{
			isLocal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DtType
	{
		get
		{
			return dtType_;
		}
		set
		{
			dtType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector RandomInitPosOffset
	{
		get
		{
			return randomInitPosOffset_;
		}
		set
		{
			randomInitPosOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector RandomInitSpeed
	{
		get
		{
			return randomInitSpeed_;
		}
		set
		{
			randomInitSpeed_ = value;
		}
	}

	public static CreateBulletRequest Create()
	{
		return new CreateBulletRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CreateBulletRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CreateBulletRequest(CreateBulletRequest other)
		: this()
	{
		combatCommon_ = ((other.combatCommon_ != null) ? other.combatCommon_.Clone() : null);
		handle_ = ((other.handle_ != null) ? other.handle_.Clone() : null);
		ownerEntityId_ = other.ownerEntityId_;
		bulletId_ = other.bulletId_;
		skillId_ = other.skillId_;
		location_ = ((other.location_ != null) ? other.location_.Clone() : null);
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		parentHandle_ = ((other.parentHandle_ != null) ? other.parentHandle_.Clone() : null);
		targetId_ = other.targetId_;
		spawnEntityId_ = other.spawnEntityId_;
		spawnVelocityEntityId_ = other.spawnVelocityEntityId_;
		isLocal_ = other.isLocal_;
		dtType_ = other.dtType_;
		randomInitPosOffset_ = ((other.randomInitPosOffset_ != null) ? other.randomInitPosOffset_.Clone() : null);
		randomInitSpeed_ = ((other.randomInitSpeed_ != null) ? other.randomInitSpeed_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CreateBulletRequest Clone()
	{
		return new CreateBulletRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CreateBulletRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CreateBulletRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(CombatCommon, other.CombatCommon))
		{
			return false;
		}
		if (!object.Equals(Handle, other.Handle))
		{
			return false;
		}
		if (OwnerEntityId != other.OwnerEntityId)
		{
			return false;
		}
		if (BulletId != other.BulletId)
		{
			return false;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (!object.Equals(Location, other.Location))
		{
			return false;
		}
		if (!object.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (!object.Equals(ParentHandle, other.ParentHandle))
		{
			return false;
		}
		if (TargetId != other.TargetId)
		{
			return false;
		}
		if (SpawnEntityId != other.SpawnEntityId)
		{
			return false;
		}
		if (SpawnVelocityEntityId != other.SpawnVelocityEntityId)
		{
			return false;
		}
		if (IsLocal != other.IsLocal)
		{
			return false;
		}
		if (DtType != other.DtType)
		{
			return false;
		}
		if (!object.Equals(RandomInitPosOffset, other.RandomInitPosOffset))
		{
			return false;
		}
		if (!object.Equals(RandomInitSpeed, other.RandomInitSpeed))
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
		if (combatCommon_ != null)
		{
			num ^= CombatCommon.GetHashCode();
		}
		if (handle_ != null)
		{
			num ^= Handle.GetHashCode();
		}
		if (OwnerEntityId != 0L)
		{
			num ^= OwnerEntityId.GetHashCode();
		}
		if (BulletId != 0L)
		{
			num ^= BulletId.GetHashCode();
		}
		if (SkillId != 0L)
		{
			num ^= SkillId.GetHashCode();
		}
		if (location_ != null)
		{
			num ^= Location.GetHashCode();
		}
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
		}
		if (parentHandle_ != null)
		{
			num ^= ParentHandle.GetHashCode();
		}
		if (TargetId != 0L)
		{
			num ^= TargetId.GetHashCode();
		}
		if (SpawnEntityId != 0L)
		{
			num ^= SpawnEntityId.GetHashCode();
		}
		if (SpawnVelocityEntityId != 0L)
		{
			num ^= SpawnVelocityEntityId.GetHashCode();
		}
		if (IsLocal)
		{
			num ^= IsLocal.GetHashCode();
		}
		if (DtType != 0)
		{
			num ^= DtType.GetHashCode();
		}
		if (randomInitPosOffset_ != null)
		{
			num ^= RandomInitPosOffset.GetHashCode();
		}
		if (randomInitSpeed_ != null)
		{
			num ^= RandomInitSpeed.GetHashCode();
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
		if (parentHandle_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)ParentHandle);
		}
		if (handle_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Handle);
		}
		if (combatCommon_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)CombatCommon);
		}
		if (TargetId != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(TargetId);
		}
		if (DtType != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(DtType);
		}
		if (location_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)Location);
		}
		if (IsLocal)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(IsLocal);
		}
		if (SpawnEntityId != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(SpawnEntityId);
		}
		if (randomInitPosOffset_ != null)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)RandomInitPosOffset);
		}
		if (SpawnVelocityEntityId != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(SpawnVelocityEntityId);
		}
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		if (BulletId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(BulletId);
		}
		if (randomInitSpeed_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)RandomInitSpeed);
		}
		if (OwnerEntityId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(OwnerEntityId);
		}
		if (SkillId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(SkillId);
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
		if (combatCommon_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatCommon);
		}
		if (handle_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Handle);
		}
		if (OwnerEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OwnerEntityId);
		}
		if (BulletId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BulletId);
		}
		if (SkillId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SkillId);
		}
		if (location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Location);
		}
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		if (parentHandle_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ParentHandle);
		}
		if (TargetId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetId);
		}
		if (SpawnEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SpawnEntityId);
		}
		if (SpawnVelocityEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SpawnVelocityEntityId);
		}
		if (IsLocal)
		{
			num += 2;
		}
		if (DtType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DtType);
		}
		if (randomInitPosOffset_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RandomInitPosOffset);
		}
		if (randomInitSpeed_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RandomInitSpeed);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CreateBulletRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.combatCommon_ != null)
		{
			if (combatCommon_ == null)
			{
				CombatCommon = new CombatCommon();
			}
			CombatCommon.MergeFrom(other.CombatCommon);
		}
		if (other.handle_ != null)
		{
			if (handle_ == null)
			{
				Handle = new ActiveBulletHandle();
			}
			Handle.MergeFrom(other.Handle);
		}
		if (other.OwnerEntityId != 0L)
		{
			OwnerEntityId = other.OwnerEntityId;
		}
		if (other.BulletId != 0L)
		{
			BulletId = other.BulletId;
		}
		if (other.SkillId != 0L)
		{
			SkillId = other.SkillId;
		}
		if (other.location_ != null)
		{
			if (location_ == null)
			{
				Location = new Vector();
			}
			Location.MergeFrom(other.Location);
		}
		if (other.rotation_ != null)
		{
			if (rotation_ == null)
			{
				Rotation = new Rotator();
			}
			Rotation.MergeFrom(other.Rotation);
		}
		if (other.parentHandle_ != null)
		{
			if (parentHandle_ == null)
			{
				ParentHandle = new ActiveBulletHandle();
			}
			ParentHandle.MergeFrom(other.ParentHandle);
		}
		if (other.TargetId != 0L)
		{
			TargetId = other.TargetId;
		}
		if (other.SpawnEntityId != 0L)
		{
			SpawnEntityId = other.SpawnEntityId;
		}
		if (other.SpawnVelocityEntityId != 0L)
		{
			SpawnVelocityEntityId = other.SpawnVelocityEntityId;
		}
		if (other.IsLocal)
		{
			IsLocal = other.IsLocal;
		}
		if (other.DtType != 0)
		{
			DtType = other.DtType;
		}
		if (other.randomInitPosOffset_ != null)
		{
			if (randomInitPosOffset_ == null)
			{
				RandomInitPosOffset = new Vector();
			}
			RandomInitPosOffset.MergeFrom(other.RandomInitPosOffset);
		}
		if (other.randomInitSpeed_ != null)
		{
			if (randomInitSpeed_ == null)
			{
				RandomInitSpeed = new Vector();
			}
			RandomInitSpeed.MergeFrom(other.RandomInitSpeed);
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
			case 10u:
				if (parentHandle_ == null)
				{
					ParentHandle = new ActiveBulletHandle();
				}
				input.ReadMessage((IMessage)(object)ParentHandle);
				break;
			case 18u:
				if (handle_ == null)
				{
					Handle = new ActiveBulletHandle();
				}
				input.ReadMessage((IMessage)(object)Handle);
				break;
			case 26u:
				if (combatCommon_ == null)
				{
					CombatCommon = new CombatCommon();
				}
				input.ReadMessage((IMessage)(object)CombatCommon);
				break;
			case 32u:
				TargetId = input.ReadInt64();
				break;
			case 40u:
				DtType = input.ReadInt32();
				break;
			case 50u:
				if (location_ == null)
				{
					Location = new Vector();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			case 56u:
				IsLocal = input.ReadBool();
				break;
			case 64u:
				SpawnEntityId = input.ReadInt64();
				break;
			case 74u:
				if (randomInitPosOffset_ == null)
				{
					RandomInitPosOffset = new Vector();
				}
				input.ReadMessage((IMessage)(object)RandomInitPosOffset);
				break;
			case 80u:
				SpawnVelocityEntityId = input.ReadInt64();
				break;
			case 90u:
				if (rotation_ == null)
				{
					Rotation = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 96u:
				BulletId = input.ReadInt64();
				break;
			case 106u:
				if (randomInitSpeed_ == null)
				{
					RandomInitSpeed = new Vector();
				}
				input.ReadMessage((IMessage)(object)RandomInitSpeed);
				break;
			case 112u:
				OwnerEntityId = input.ReadInt64();
				break;
			case 120u:
				SkillId = input.ReadInt64();
				break;
			}
		}
	}
}

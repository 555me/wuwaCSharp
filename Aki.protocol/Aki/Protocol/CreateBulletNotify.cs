using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CreateBulletNotify)]
public sealed class CreateBulletNotify : IMessage<CreateBulletNotify>, IMessage, IEquatable<CreateBulletNotify>, IDeepCloneable<CreateBulletNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int CombatCommonFieldNumber = 240;

	private CombatCommon combatCommon_;

	public const int HandleFieldNumber = 59;

	private ActiveBulletHandle handle_;

	public const int OwnerEntityIdFieldNumber = 125;

	private long ownerEntityId_;

	public const int BulletIdFieldNumber = 165;

	private long bulletId_;

	public const int SkillIdFieldNumber = 31;

	private long skillId_;

	public const int LocationFieldNumber = 170;

	private Vector location_;

	public const int RotationFieldNumber = 101;

	private Rotator rotation_;

	public const int ParentHandleFieldNumber = 39;

	private ActiveBulletHandle parentHandle_;

	public const int TargetIdFieldNumber = 184;

	private long targetId_;

	public const int SpawnEntityIdFieldNumber = 186;

	private long spawnEntityId_;

	public const int SpawnVelocityEntityIdFieldNumber = 3;

	private long spawnVelocityEntityId_;

	public const int TarLocationFieldNumber = 214;

	private Vector tarLocation_;

	public const int DtTypeFieldNumber = 155;

	private int dtType_;

	public const int LocationEntityIdFieldNumber = 207;

	private static readonly long LocationEntityIdDefaultValue;

	private long locationEntityId_;

	public const int SizeFieldNumber = 195;

	private Vector size_;

	public const int RandomInitPosOffsetFieldNumber = 226;

	private Vector randomInitPosOffset_;

	public const int RandomInitSpeedFieldNumber = 103;

	private Vector randomInitSpeed_;

	public const int HitCaseFieldNumber = 6;

	private string hitCase_ = "";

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
	public Vector TarLocation
	{
		get
		{
			return tarLocation_;
		}
		set
		{
			tarLocation_ = value;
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
	public long LocationEntityId
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return locationEntityId_;
			}
			return LocationEntityIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			locationEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLocationEntityId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Size
	{
		get
		{
			return size_;
		}
		set
		{
			size_ = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string HitCase
	{
		get
		{
			return hitCase_;
		}
		set
		{
			hitCase_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static CreateBulletNotify Create()
	{
		return new CreateBulletNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CreateBulletNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CreateBulletNotify(CreateBulletNotify other)
		: this()
	{
		_hasBits0 = other._hasBits0;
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
		tarLocation_ = ((other.tarLocation_ != null) ? other.tarLocation_.Clone() : null);
		dtType_ = other.dtType_;
		locationEntityId_ = other.locationEntityId_;
		size_ = ((other.size_ != null) ? other.size_.Clone() : null);
		randomInitPosOffset_ = ((other.randomInitPosOffset_ != null) ? other.randomInitPosOffset_.Clone() : null);
		randomInitSpeed_ = ((other.randomInitSpeed_ != null) ? other.randomInitSpeed_.Clone() : null);
		hitCase_ = other.hitCase_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CreateBulletNotify Clone()
	{
		return new CreateBulletNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLocationEntityId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CreateBulletNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CreateBulletNotify other)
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
		if (!object.Equals(TarLocation, other.TarLocation))
		{
			return false;
		}
		if (DtType != other.DtType)
		{
			return false;
		}
		if (LocationEntityId != other.LocationEntityId)
		{
			return false;
		}
		if (!object.Equals(Size, other.Size))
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
		if (HitCase != other.HitCase)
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
		if (tarLocation_ != null)
		{
			num ^= TarLocation.GetHashCode();
		}
		if (DtType != 0)
		{
			num ^= DtType.GetHashCode();
		}
		if (HasLocationEntityId)
		{
			num ^= LocationEntityId.GetHashCode();
		}
		if (size_ != null)
		{
			num ^= Size.GetHashCode();
		}
		if (randomInitPosOffset_ != null)
		{
			num ^= RandomInitPosOffset.GetHashCode();
		}
		if (randomInitSpeed_ != null)
		{
			num ^= RandomInitSpeed.GetHashCode();
		}
		if (HitCase.Length != 0)
		{
			num ^= HitCase.GetHashCode();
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
		if (SpawnVelocityEntityId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(SpawnVelocityEntityId);
		}
		if (HitCase.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(HitCase);
		}
		if (SkillId != 0L)
		{
			output.WriteRawTag((byte)248, (byte)1);
			output.WriteInt64(SkillId);
		}
		if (parentHandle_ != null)
		{
			output.WriteRawTag((byte)186, (byte)2);
			output.WriteMessage((IMessage)(object)ParentHandle);
		}
		if (handle_ != null)
		{
			output.WriteRawTag((byte)218, (byte)3);
			output.WriteMessage((IMessage)(object)Handle);
		}
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)170, (byte)6);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		if (randomInitSpeed_ != null)
		{
			output.WriteRawTag((byte)186, (byte)6);
			output.WriteMessage((IMessage)(object)RandomInitSpeed);
		}
		if (OwnerEntityId != 0L)
		{
			output.WriteRawTag((byte)232, (byte)7);
			output.WriteInt64(OwnerEntityId);
		}
		if (DtType != 0)
		{
			output.WriteRawTag((byte)216, (byte)9);
			output.WriteInt32(DtType);
		}
		if (BulletId != 0L)
		{
			output.WriteRawTag((byte)168, (byte)10);
			output.WriteInt64(BulletId);
		}
		if (location_ != null)
		{
			output.WriteRawTag((byte)210, (byte)10);
			output.WriteMessage((IMessage)(object)Location);
		}
		if (TargetId != 0L)
		{
			output.WriteRawTag((byte)192, (byte)11);
			output.WriteInt64(TargetId);
		}
		if (SpawnEntityId != 0L)
		{
			output.WriteRawTag((byte)208, (byte)11);
			output.WriteInt64(SpawnEntityId);
		}
		if (size_ != null)
		{
			output.WriteRawTag((byte)154, (byte)12);
			output.WriteMessage((IMessage)(object)Size);
		}
		if (HasLocationEntityId)
		{
			output.WriteRawTag((byte)248, (byte)12);
			output.WriteInt64(LocationEntityId);
		}
		if (tarLocation_ != null)
		{
			output.WriteRawTag((byte)178, (byte)13);
			output.WriteMessage((IMessage)(object)TarLocation);
		}
		if (randomInitPosOffset_ != null)
		{
			output.WriteRawTag((byte)146, (byte)14);
			output.WriteMessage((IMessage)(object)RandomInitPosOffset);
		}
		if (combatCommon_ != null)
		{
			output.WriteRawTag((byte)130, (byte)15);
			output.WriteMessage((IMessage)(object)CombatCommon);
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
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatCommon);
		}
		if (handle_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Handle);
		}
		if (OwnerEntityId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(OwnerEntityId);
		}
		if (BulletId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(BulletId);
		}
		if (SkillId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(SkillId);
		}
		if (location_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Location);
		}
		if (rotation_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		if (parentHandle_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ParentHandle);
		}
		if (TargetId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(TargetId);
		}
		if (SpawnEntityId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(SpawnEntityId);
		}
		if (SpawnVelocityEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SpawnVelocityEntityId);
		}
		if (tarLocation_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TarLocation);
		}
		if (DtType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DtType);
		}
		if (HasLocationEntityId)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LocationEntityId);
		}
		if (size_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Size);
		}
		if (randomInitPosOffset_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RandomInitPosOffset);
		}
		if (randomInitSpeed_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RandomInitSpeed);
		}
		if (HitCase.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HitCase);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CreateBulletNotify other)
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
		if (other.tarLocation_ != null)
		{
			if (tarLocation_ == null)
			{
				TarLocation = new Vector();
			}
			TarLocation.MergeFrom(other.TarLocation);
		}
		if (other.DtType != 0)
		{
			DtType = other.DtType;
		}
		if (other.HasLocationEntityId)
		{
			LocationEntityId = other.LocationEntityId;
		}
		if (other.size_ != null)
		{
			if (size_ == null)
			{
				Size = new Vector();
			}
			Size.MergeFrom(other.Size);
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
		if (other.HitCase.Length != 0)
		{
			HitCase = other.HitCase;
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
			case 24u:
				SpawnVelocityEntityId = input.ReadInt64();
				break;
			case 50u:
				HitCase = input.ReadString();
				break;
			case 248u:
				SkillId = input.ReadInt64();
				break;
			case 314u:
				if (parentHandle_ == null)
				{
					ParentHandle = new ActiveBulletHandle();
				}
				input.ReadMessage((IMessage)(object)ParentHandle);
				break;
			case 474u:
				if (handle_ == null)
				{
					Handle = new ActiveBulletHandle();
				}
				input.ReadMessage((IMessage)(object)Handle);
				break;
			case 810u:
				if (rotation_ == null)
				{
					Rotation = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 826u:
				if (randomInitSpeed_ == null)
				{
					RandomInitSpeed = new Vector();
				}
				input.ReadMessage((IMessage)(object)RandomInitSpeed);
				break;
			case 1000u:
				OwnerEntityId = input.ReadInt64();
				break;
			case 1240u:
				DtType = input.ReadInt32();
				break;
			case 1320u:
				BulletId = input.ReadInt64();
				break;
			case 1362u:
				if (location_ == null)
				{
					Location = new Vector();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			case 1472u:
				TargetId = input.ReadInt64();
				break;
			case 1488u:
				SpawnEntityId = input.ReadInt64();
				break;
			case 1562u:
				if (size_ == null)
				{
					Size = new Vector();
				}
				input.ReadMessage((IMessage)(object)Size);
				break;
			case 1656u:
				LocationEntityId = input.ReadInt64();
				break;
			case 1714u:
				if (tarLocation_ == null)
				{
					TarLocation = new Vector();
				}
				input.ReadMessage((IMessage)(object)TarLocation);
				break;
			case 1810u:
				if (randomInitPosOffset_ == null)
				{
					RandomInitPosOffset = new Vector();
				}
				input.ReadMessage((IMessage)(object)RandomInitPosOffset);
				break;
			case 1922u:
				if (combatCommon_ == null)
				{
					CombatCommon = new CombatCommon();
				}
				input.ReadMessage((IMessage)(object)CombatCommon);
				break;
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityAttachChangeNotify)]
public sealed class EntityAttachChangeNotify : IMessage<EntityAttachChangeNotify>, IMessage, IEquatable<EntityAttachChangeNotify>, IDeepCloneable<EntityAttachChangeNotify>, IBufferMessage
{
	public enum TargetOneofCase
	{
		None = 0,
		AttachEntity = 3,
		AttachPath = 1
	}

	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 13;

	private long entityId_;

	public const int RelatePosFieldNumber = 11;

	private Vector relatePos_;

	public const int RelateRotFieldNumber = 5;

	private Rotator relateRot_;

	public const int TargetTypeFieldNumber = 10;

	private AttachTargetType targetType_;

	public const int AttachEntityFieldNumber = 3;

	public const int AttachPathFieldNumber = 1;

	private object target_;

	private TargetOneofCase targetCase_;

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
	public Vector RelatePos
	{
		get
		{
			return relatePos_;
		}
		set
		{
			relatePos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator RelateRot
	{
		get
		{
			return relateRot_;
		}
		set
		{
			relateRot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttachTargetType TargetType
	{
		get
		{
			return targetType_;
		}
		set
		{
			targetType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttachTargetEntityInfo AttachEntity
	{
		get
		{
			if (targetCase_ != TargetOneofCase.AttachEntity)
			{
				return null;
			}
			return (AttachTargetEntityInfo)target_;
		}
		set
		{
			target_ = value;
			targetCase_ = ((value != null) ? TargetOneofCase.AttachEntity : TargetOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AttachPath
	{
		get
		{
			if (!HasAttachPath)
			{
				return "";
			}
			return (string)target_;
		}
		set
		{
			target_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
			targetCase_ = TargetOneofCase.AttachPath;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAttachPath => targetCase_ == TargetOneofCase.AttachPath;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TargetOneofCase TargetCase => targetCase_;

	public static EntityAttachChangeNotify Create()
	{
		return new EntityAttachChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityAttachChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityAttachChangeNotify(EntityAttachChangeNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		relatePos_ = ((other.relatePos_ != null) ? other.relatePos_.Clone() : null);
		relateRot_ = ((other.relateRot_ != null) ? other.relateRot_.Clone() : null);
		targetType_ = other.targetType_;
		switch (other.TargetCase)
		{
		case TargetOneofCase.AttachEntity:
			AttachEntity = other.AttachEntity.Clone();
			break;
		case TargetOneofCase.AttachPath:
			AttachPath = other.AttachPath;
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityAttachChangeNotify Clone()
	{
		return new EntityAttachChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAttachPath()
	{
		if (HasAttachPath)
		{
			ClearTarget();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTarget()
	{
		targetCase_ = TargetOneofCase.None;
		target_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityAttachChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityAttachChangeNotify other)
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
		if (!object.Equals(RelatePos, other.RelatePos))
		{
			return false;
		}
		if (!object.Equals(RelateRot, other.RelateRot))
		{
			return false;
		}
		if (TargetType != other.TargetType)
		{
			return false;
		}
		if (!object.Equals(AttachEntity, other.AttachEntity))
		{
			return false;
		}
		if (AttachPath != other.AttachPath)
		{
			return false;
		}
		if (TargetCase != other.TargetCase)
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
		if (relatePos_ != null)
		{
			num ^= RelatePos.GetHashCode();
		}
		if (relateRot_ != null)
		{
			num ^= RelateRot.GetHashCode();
		}
		if (TargetType != AttachTargetType.AttachTargetNone)
		{
			num ^= TargetType.GetHashCode();
		}
		if (targetCase_ == TargetOneofCase.AttachEntity)
		{
			num ^= AttachEntity.GetHashCode();
		}
		if (HasAttachPath)
		{
			num ^= AttachPath.GetHashCode();
		}
		num ^= (int)targetCase_;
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
		if (HasAttachPath)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(AttachPath);
		}
		if (targetCase_ == TargetOneofCase.AttachEntity)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)AttachEntity);
		}
		if (relateRot_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)RelateRot);
		}
		if (TargetType != AttachTargetType.AttachTargetNone)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)TargetType);
		}
		if (relatePos_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)RelatePos);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)104);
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
		if (relatePos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RelatePos);
		}
		if (relateRot_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RelateRot);
		}
		if (TargetType != AttachTargetType.AttachTargetNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TargetType);
		}
		if (targetCase_ == TargetOneofCase.AttachEntity)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AttachEntity);
		}
		if (HasAttachPath)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AttachPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityAttachChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.relatePos_ != null)
		{
			if (relatePos_ == null)
			{
				RelatePos = new Vector();
			}
			RelatePos.MergeFrom(other.RelatePos);
		}
		if (other.relateRot_ != null)
		{
			if (relateRot_ == null)
			{
				RelateRot = new Rotator();
			}
			RelateRot.MergeFrom(other.RelateRot);
		}
		if (other.TargetType != AttachTargetType.AttachTargetNone)
		{
			TargetType = other.TargetType;
		}
		switch (other.TargetCase)
		{
		case TargetOneofCase.AttachEntity:
			if (AttachEntity == null)
			{
				AttachEntity = new AttachTargetEntityInfo();
			}
			AttachEntity.MergeFrom(other.AttachEntity);
			break;
		case TargetOneofCase.AttachPath:
			AttachPath = other.AttachPath;
			break;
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
				AttachPath = input.ReadString();
				break;
			case 26u:
			{
				AttachTargetEntityInfo attachTargetEntityInfo = new AttachTargetEntityInfo();
				if (targetCase_ == TargetOneofCase.AttachEntity)
				{
					attachTargetEntityInfo.MergeFrom(AttachEntity);
				}
				input.ReadMessage((IMessage)(object)attachTargetEntityInfo);
				AttachEntity = attachTargetEntityInfo;
				break;
			}
			case 42u:
				if (relateRot_ == null)
				{
					RelateRot = new Rotator();
				}
				input.ReadMessage((IMessage)(object)RelateRot);
				break;
			case 80u:
				TargetType = (AttachTargetType)input.ReadEnum();
				break;
			case 90u:
				if (relatePos_ == null)
				{
					RelatePos = new Vector();
				}
				input.ReadMessage((IMessage)(object)RelatePos);
				break;
			case 104u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}

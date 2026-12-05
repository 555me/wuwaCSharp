using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityStaticHookMoveRequest)]
public sealed class EntityStaticHookMoveRequest : IMessage<EntityStaticHookMoveRequest>, IMessage, IEquatable<EntityStaticHookMoveRequest>, IDeepCloneable<EntityStaticHookMoveRequest>, IBufferMessage
{
	public enum TargetOneofCase
	{
		None = 0,
		TargetEntityId = 10,
		TargetPos = 15
	}

	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 2;

	private long entityId_;

	public const int HookMoveTypeFieldNumber = 12;

	private StaticHookMoveType hookMoveType_;

	public const int TargetEntityIdFieldNumber = 10;

	public const int TargetPosFieldNumber = 15;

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
	public StaticHookMoveType HookMoveType
	{
		get
		{
			return hookMoveType_;
		}
		set
		{
			hookMoveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TargetEntityId
	{
		get
		{
			if (!HasTargetEntityId)
			{
				return 0L;
			}
			return (long)target_;
		}
		set
		{
			target_ = value;
			targetCase_ = TargetOneofCase.TargetEntityId;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTargetEntityId => targetCase_ == TargetOneofCase.TargetEntityId;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector TargetPos
	{
		get
		{
			if (targetCase_ != TargetOneofCase.TargetPos)
			{
				return null;
			}
			return (Vector)target_;
		}
		set
		{
			target_ = value;
			targetCase_ = ((value != null) ? TargetOneofCase.TargetPos : TargetOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TargetOneofCase TargetCase => targetCase_;

	public static EntityStaticHookMoveRequest Create()
	{
		return new EntityStaticHookMoveRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityStaticHookMoveRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityStaticHookMoveRequest(EntityStaticHookMoveRequest other)
		: this()
	{
		entityId_ = other.entityId_;
		hookMoveType_ = other.hookMoveType_;
		switch (other.TargetCase)
		{
		case TargetOneofCase.TargetEntityId:
			TargetEntityId = other.TargetEntityId;
			break;
		case TargetOneofCase.TargetPos:
			TargetPos = other.TargetPos.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityStaticHookMoveRequest Clone()
	{
		return new EntityStaticHookMoveRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTargetEntityId()
	{
		if (HasTargetEntityId)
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
		return Equals(other as EntityStaticHookMoveRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityStaticHookMoveRequest other)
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
		if (HookMoveType != other.HookMoveType)
		{
			return false;
		}
		if (TargetEntityId != other.TargetEntityId)
		{
			return false;
		}
		if (!object.Equals(TargetPos, other.TargetPos))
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
		if (HookMoveType != StaticHookMoveType.Hook)
		{
			num ^= HookMoveType.GetHashCode();
		}
		if (HasTargetEntityId)
		{
			num ^= TargetEntityId.GetHashCode();
		}
		if (targetCase_ == TargetOneofCase.TargetPos)
		{
			num ^= TargetPos.GetHashCode();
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
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(EntityId);
		}
		if (HasTargetEntityId)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(TargetEntityId);
		}
		if (HookMoveType != StaticHookMoveType.Hook)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)HookMoveType);
		}
		if (targetCase_ == TargetOneofCase.TargetPos)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)TargetPos);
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
		if (HookMoveType != StaticHookMoveType.Hook)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)HookMoveType);
		}
		if (HasTargetEntityId)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetEntityId);
		}
		if (targetCase_ == TargetOneofCase.TargetPos)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TargetPos);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityStaticHookMoveRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.HookMoveType != StaticHookMoveType.Hook)
		{
			HookMoveType = other.HookMoveType;
		}
		switch (other.TargetCase)
		{
		case TargetOneofCase.TargetEntityId:
			TargetEntityId = other.TargetEntityId;
			break;
		case TargetOneofCase.TargetPos:
			if (TargetPos == null)
			{
				TargetPos = new Vector();
			}
			TargetPos.MergeFrom(other.TargetPos);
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
			case 16u:
				EntityId = input.ReadInt64();
				break;
			case 80u:
				TargetEntityId = input.ReadInt64();
				break;
			case 96u:
				HookMoveType = (StaticHookMoveType)input.ReadEnum();
				break;
			case 122u:
			{
				Vector vector = new Vector();
				if (targetCase_ == TargetOneofCase.TargetPos)
				{
					vector.MergeFrom(TargetPos);
				}
				input.ReadMessage((IMessage)(object)vector);
				TargetPos = vector;
				break;
			}
			}
		}
	}
}

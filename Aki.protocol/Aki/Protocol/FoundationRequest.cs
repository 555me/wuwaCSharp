using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FoundationRequest)]
public sealed class FoundationRequest : IMessage<FoundationRequest>, IMessage, IEquatable<FoundationRequest>, IDeepCloneable<FoundationRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 1;

	private long entityId_;

	public const int AccusedEntityIdFieldNumber = 6;

	private long accusedEntityId_;

	public const int ActiveOperateFieldNumber = 9;

	private int activeOperate_;

	public const int PosFieldNumber = 7;

	private Vector pos_;

	public const int RotFieldNumber = 14;

	private Rotator rot_;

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
	public long AccusedEntityId
	{
		get
		{
			return accusedEntityId_;
		}
		set
		{
			accusedEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActiveOperate
	{
		get
		{
			return activeOperate_;
		}
		set
		{
			activeOperate_ = value;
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

	public static FoundationRequest Create()
	{
		return new FoundationRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationRequest(FoundationRequest other)
		: this()
	{
		entityId_ = other.entityId_;
		accusedEntityId_ = other.accusedEntityId_;
		activeOperate_ = other.activeOperate_;
		pos_ = ((other.pos_ != null) ? other.pos_.Clone() : null);
		rot_ = ((other.rot_ != null) ? other.rot_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationRequest Clone()
	{
		return new FoundationRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FoundationRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FoundationRequest other)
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
		if (AccusedEntityId != other.AccusedEntityId)
		{
			return false;
		}
		if (ActiveOperate != other.ActiveOperate)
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
		if (AccusedEntityId != 0L)
		{
			num ^= AccusedEntityId.GetHashCode();
		}
		if (ActiveOperate != 0)
		{
			num ^= ActiveOperate.GetHashCode();
		}
		if (pos_ != null)
		{
			num ^= Pos.GetHashCode();
		}
		if (rot_ != null)
		{
			num ^= Rot.GetHashCode();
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
			output.WriteRawTag((byte)8);
			output.WriteInt64(EntityId);
		}
		if (AccusedEntityId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(AccusedEntityId);
		}
		if (pos_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)Pos);
		}
		if (ActiveOperate != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(ActiveOperate);
		}
		if (rot_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)Rot);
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
		if (AccusedEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AccusedEntityId);
		}
		if (ActiveOperate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActiveOperate);
		}
		if (pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Pos);
		}
		if (rot_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rot);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FoundationRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.AccusedEntityId != 0L)
		{
			AccusedEntityId = other.AccusedEntityId;
		}
		if (other.ActiveOperate != 0)
		{
			ActiveOperate = other.ActiveOperate;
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
				EntityId = input.ReadInt64();
				break;
			case 48u:
				AccusedEntityId = input.ReadInt64();
				break;
			case 58u:
				if (pos_ == null)
				{
					Pos = new Vector();
				}
				input.ReadMessage((IMessage)(object)Pos);
				break;
			case 72u:
				ActiveOperate = input.ReadInt32();
				break;
			case 114u:
				if (rot_ == null)
				{
					Rot = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rot);
				break;
			}
		}
	}
}

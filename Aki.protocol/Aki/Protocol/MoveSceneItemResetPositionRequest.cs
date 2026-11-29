using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MoveSceneItemResetPositionRequest)]
public sealed class MoveSceneItemResetPositionRequest : IMessage<MoveSceneItemResetPositionRequest>, IMessage, IEquatable<MoveSceneItemResetPositionRequest>, IDeepCloneable<MoveSceneItemResetPositionRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 15;

	private long entityId_;

	public const int ResetEntityIdFieldNumber = 3;

	private long resetEntityId_;

	public const int SceneOwnerIdFieldNumber = 6;

	private int sceneOwnerId_;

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
	public long ResetEntityId
	{
		get
		{
			return resetEntityId_;
		}
		set
		{
			resetEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SceneOwnerId
	{
		get
		{
			return sceneOwnerId_;
		}
		set
		{
			sceneOwnerId_ = value;
		}
	}

	public static MoveSceneItemResetPositionRequest Create()
	{
		return new MoveSceneItemResetPositionRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveSceneItemResetPositionRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveSceneItemResetPositionRequest(MoveSceneItemResetPositionRequest other)
		: this()
	{
		entityId_ = other.entityId_;
		resetEntityId_ = other.resetEntityId_;
		sceneOwnerId_ = other.sceneOwnerId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveSceneItemResetPositionRequest Clone()
	{
		return new MoveSceneItemResetPositionRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MoveSceneItemResetPositionRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MoveSceneItemResetPositionRequest other)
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
		if (ResetEntityId != other.ResetEntityId)
		{
			return false;
		}
		if (SceneOwnerId != other.SceneOwnerId)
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
		if (ResetEntityId != 0L)
		{
			num ^= ResetEntityId.GetHashCode();
		}
		if (SceneOwnerId != 0)
		{
			num ^= SceneOwnerId.GetHashCode();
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
		if (ResetEntityId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(ResetEntityId);
		}
		if (SceneOwnerId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(SceneOwnerId);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)120);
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
		if (ResetEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ResetEntityId);
		}
		if (SceneOwnerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SceneOwnerId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MoveSceneItemResetPositionRequest other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.ResetEntityId != 0L)
			{
				ResetEntityId = other.ResetEntityId;
			}
			if (other.SceneOwnerId != 0)
			{
				SceneOwnerId = other.SceneOwnerId;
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
			case 24u:
				ResetEntityId = input.ReadInt64();
				break;
			case 48u:
				SceneOwnerId = input.ReadInt32();
				break;
			case 120u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}

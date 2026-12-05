using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntitySimplyMoveInfoPackagePush)]
public sealed class EntitySimplyMoveInfoPackagePush : IMessage<EntitySimplyMoveInfoPackagePush>, IMessage, IEquatable<EntitySimplyMoveInfoPackagePush>, IDeepCloneable<EntitySimplyMoveInfoPackagePush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MoveInfosFieldNumber = 15;

	private static readonly FieldCodec<EntitySimplyMoveInfo> _repeated_moveInfos_codec = FieldCodec.ForMessage<EntitySimplyMoveInfo>(122u, EntitySimplyMoveInfo.Parser);

	private readonly RepeatedField<EntitySimplyMoveInfo> moveInfos_ = new RepeatedField<EntitySimplyMoveInfo>();

	public const int SceneOwnerIdFieldNumber = 8;

	private int sceneOwnerId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EntitySimplyMoveInfo> MoveInfos => moveInfos_;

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

	public static EntitySimplyMoveInfoPackagePush Create()
	{
		return new EntitySimplyMoveInfoPackagePush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntitySimplyMoveInfoPackagePush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntitySimplyMoveInfoPackagePush(EntitySimplyMoveInfoPackagePush other)
		: this()
	{
		moveInfos_ = other.moveInfos_.Clone();
		sceneOwnerId_ = other.sceneOwnerId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntitySimplyMoveInfoPackagePush Clone()
	{
		return new EntitySimplyMoveInfoPackagePush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntitySimplyMoveInfoPackagePush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntitySimplyMoveInfoPackagePush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!moveInfos_.Equals(other.moveInfos_))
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
		num ^= ((object)moveInfos_).GetHashCode();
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
		if (SceneOwnerId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(SceneOwnerId);
		}
		moveInfos_.WriteTo(ref output, _repeated_moveInfos_codec);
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
		num += moveInfos_.CalculateSize(_repeated_moveInfos_codec);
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
	public void MergeFrom(EntitySimplyMoveInfoPackagePush other)
	{
		if (other != null)
		{
			moveInfos_.Add((IEnumerable<EntitySimplyMoveInfo>)other.moveInfos_);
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
			case 64u:
				SceneOwnerId = input.ReadInt32();
				break;
			case 122u:
				moveInfos_.AddEntriesFrom(ref input, _repeated_moveInfos_codec);
				break;
			}
		}
	}
}

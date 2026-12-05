using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UDPMovePackagePush)]
public sealed class UDPMovePackagePush : IMessage<UDPMovePackagePush>, IMessage, IEquatable<UDPMovePackagePush>, IDeepCloneable<UDPMovePackagePush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MovingEntitiesFieldNumber = 15;

	private static readonly FieldCodec<MovingEntityData> _repeated_movingEntities_codec = FieldCodec.ForMessage<MovingEntityData>(122u, MovingEntityData.Parser);

	private readonly RepeatedField<MovingEntityData> movingEntities_ = new RepeatedField<MovingEntityData>();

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
	public RepeatedField<MovingEntityData> MovingEntities => movingEntities_;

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

	public static UDPMovePackagePush Create()
	{
		return new UDPMovePackagePush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UDPMovePackagePush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UDPMovePackagePush(UDPMovePackagePush other)
		: this()
	{
		movingEntities_ = other.movingEntities_.Clone();
		sceneOwnerId_ = other.sceneOwnerId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UDPMovePackagePush Clone()
	{
		return new UDPMovePackagePush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UDPMovePackagePush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UDPMovePackagePush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!movingEntities_.Equals(other.movingEntities_))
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
		num ^= ((object)movingEntities_).GetHashCode();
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
			output.WriteRawTag((byte)48);
			output.WriteInt32(SceneOwnerId);
		}
		movingEntities_.WriteTo(ref output, _repeated_movingEntities_codec);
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
		num += movingEntities_.CalculateSize(_repeated_movingEntities_codec);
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
	public void MergeFrom(UDPMovePackagePush other)
	{
		if (other != null)
		{
			movingEntities_.Add((IEnumerable<MovingEntityData>)other.movingEntities_);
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
			case 48u:
				SceneOwnerId = input.ReadInt32();
				break;
			case 122u:
				movingEntities_.AddEntriesFrom(ref input, _repeated_movingEntities_codec);
				break;
			}
		}
	}
}

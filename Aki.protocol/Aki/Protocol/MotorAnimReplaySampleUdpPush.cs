using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorAnimReplaySampleUdpPush)]
public sealed class MotorAnimReplaySampleUdpPush : IMessage<MotorAnimReplaySampleUdpPush>, IMessage, IEquatable<MotorAnimReplaySampleUdpPush>, IDeepCloneable<MotorAnimReplaySampleUdpPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MotorAnimEntitiesFieldNumber = 13;

	private static readonly FieldCodec<MotorAnimEntity> _repeated_motorAnimEntities_codec = FieldCodec.ForMessage<MotorAnimEntity>(106u, MotorAnimEntity.Parser);

	private readonly RepeatedField<MotorAnimEntity> motorAnimEntities_ = new RepeatedField<MotorAnimEntity>();

	public const int SceneOwnerIdFieldNumber = 11;

	private int sceneOwnerId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorAnimEntity> MotorAnimEntities => motorAnimEntities_;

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

	public static MotorAnimReplaySampleUdpPush Create()
	{
		return new MotorAnimReplaySampleUdpPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorAnimReplaySampleUdpPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorAnimReplaySampleUdpPush(MotorAnimReplaySampleUdpPush other)
		: this()
	{
		motorAnimEntities_ = other.motorAnimEntities_.Clone();
		sceneOwnerId_ = other.sceneOwnerId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorAnimReplaySampleUdpPush Clone()
	{
		return new MotorAnimReplaySampleUdpPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorAnimReplaySampleUdpPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorAnimReplaySampleUdpPush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!motorAnimEntities_.Equals(other.motorAnimEntities_))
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
		num ^= ((object)motorAnimEntities_).GetHashCode();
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
			output.WriteRawTag((byte)88);
			output.WriteInt32(SceneOwnerId);
		}
		motorAnimEntities_.WriteTo(ref output, _repeated_motorAnimEntities_codec);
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
		num += motorAnimEntities_.CalculateSize(_repeated_motorAnimEntities_codec);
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
	public void MergeFrom(MotorAnimReplaySampleUdpPush other)
	{
		if (other != null)
		{
			motorAnimEntities_.Add((IEnumerable<MotorAnimEntity>)other.motorAnimEntities_);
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
			case 88u:
				SceneOwnerId = input.ReadInt32();
				break;
			case 106u:
				motorAnimEntities_.AddEntriesFrom(ref input, _repeated_motorAnimEntities_codec);
				break;
			}
		}
	}
}

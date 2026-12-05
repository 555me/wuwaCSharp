using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TemplateEntitySpawnerContentNotify)]
public sealed class TemplateEntitySpawnerContentNotify : IMessage<TemplateEntitySpawnerContentNotify>, IMessage, IEquatable<TemplateEntitySpawnerContentNotify>, IDeepCloneable<TemplateEntitySpawnerContentNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 1;

	private long entityId_;

	public const int SpawnerTypeFieldNumber = 4;

	private TemplateSpawnerType spawnerType_;

	public const int CreateEntityInfosFieldNumber = 14;

	private static readonly FieldCodec<SpawnerEntityInfo> _repeated_createEntityInfos_codec = FieldCodec.ForMessage<SpawnerEntityInfo>(114u, SpawnerEntityInfo.Parser);

	private readonly RepeatedField<SpawnerEntityInfo> createEntityInfos_ = new RepeatedField<SpawnerEntityInfo>();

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
	public TemplateSpawnerType SpawnerType
	{
		get
		{
			return spawnerType_;
		}
		set
		{
			spawnerType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SpawnerEntityInfo> CreateEntityInfos => createEntityInfos_;

	public static TemplateEntitySpawnerContentNotify Create()
	{
		return new TemplateEntitySpawnerContentNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemplateEntitySpawnerContentNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemplateEntitySpawnerContentNotify(TemplateEntitySpawnerContentNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		spawnerType_ = other.spawnerType_;
		createEntityInfos_ = other.createEntityInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemplateEntitySpawnerContentNotify Clone()
	{
		return new TemplateEntitySpawnerContentNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TemplateEntitySpawnerContentNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TemplateEntitySpawnerContentNotify other)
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
		if (SpawnerType != other.SpawnerType)
		{
			return false;
		}
		if (!createEntityInfos_.Equals(other.createEntityInfos_))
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
		if (SpawnerType != TemplateSpawnerType.TemplateDefault)
		{
			num ^= SpawnerType.GetHashCode();
		}
		num ^= ((object)createEntityInfos_).GetHashCode();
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
		if (SpawnerType != TemplateSpawnerType.TemplateDefault)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)SpawnerType);
		}
		createEntityInfos_.WriteTo(ref output, _repeated_createEntityInfos_codec);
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
		if (SpawnerType != TemplateSpawnerType.TemplateDefault)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SpawnerType);
		}
		num += createEntityInfos_.CalculateSize(_repeated_createEntityInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TemplateEntitySpawnerContentNotify other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.SpawnerType != TemplateSpawnerType.TemplateDefault)
			{
				SpawnerType = other.SpawnerType;
			}
			createEntityInfos_.Add((IEnumerable<SpawnerEntityInfo>)other.createEntityInfos_);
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
			case 8u:
				EntityId = input.ReadInt64();
				break;
			case 32u:
				SpawnerType = (TemplateSpawnerType)input.ReadEnum();
				break;
			case 114u:
				createEntityInfos_.AddEntriesFrom(ref input, _repeated_createEntityInfos_codec);
				break;
			}
		}
	}
}

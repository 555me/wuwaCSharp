using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityLivingStatusNotify)]
public sealed class EntityLivingStatusNotify : IMessage<EntityLivingStatusNotify>, IMessage, IEquatable<EntityLivingStatusNotify>, IDeepCloneable<EntityLivingStatusNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 6;

	private long id_;

	public const int LivingStatusFieldNumber = 14;

	private LivingStatus livingStatus_;

	public const int DropVisionItemFieldNumber = 4;

	private static readonly FieldCodec<DropVisionItemResult> _repeated_dropVisionItem_codec = FieldCodec.ForMessage<DropVisionItemResult>(34u, DropVisionItemResult.Parser);

	private readonly RepeatedField<DropVisionItemResult> dropVisionItem_ = new RepeatedField<DropVisionItemResult>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LivingStatus LivingStatus
	{
		get
		{
			return livingStatus_;
		}
		set
		{
			livingStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DropVisionItemResult> DropVisionItem => dropVisionItem_;

	public static EntityLivingStatusNotify Create()
	{
		return new EntityLivingStatusNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityLivingStatusNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityLivingStatusNotify(EntityLivingStatusNotify other)
		: this()
	{
		id_ = other.id_;
		livingStatus_ = other.livingStatus_;
		dropVisionItem_ = other.dropVisionItem_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityLivingStatusNotify Clone()
	{
		return new EntityLivingStatusNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityLivingStatusNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityLivingStatusNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (LivingStatus != other.LivingStatus)
		{
			return false;
		}
		if (!dropVisionItem_.Equals(other.dropVisionItem_))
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
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (LivingStatus != LivingStatus.Alive)
		{
			num ^= LivingStatus.GetHashCode();
		}
		num ^= ((object)dropVisionItem_).GetHashCode();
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
		dropVisionItem_.WriteTo(ref output, _repeated_dropVisionItem_codec);
		if (Id != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(Id);
		}
		if (LivingStatus != LivingStatus.Alive)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)LivingStatus);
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
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Id);
		}
		if (LivingStatus != LivingStatus.Alive)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LivingStatus);
		}
		num += dropVisionItem_.CalculateSize(_repeated_dropVisionItem_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityLivingStatusNotify other)
	{
		if (other != null)
		{
			if (other.Id != 0L)
			{
				Id = other.Id;
			}
			if (other.LivingStatus != LivingStatus.Alive)
			{
				LivingStatus = other.LivingStatus;
			}
			dropVisionItem_.Add((IEnumerable<DropVisionItemResult>)other.dropVisionItem_);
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
			case 34u:
				dropVisionItem_.AddEntriesFrom(ref input, _repeated_dropVisionItem_codec);
				break;
			case 48u:
				Id = input.ReadInt64();
				break;
			case 112u:
				LivingStatus = (LivingStatus)input.ReadEnum();
				break;
			}
		}
	}
}

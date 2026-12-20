using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityHeadInfoNotify)]
public sealed class EntityHeadInfoNotify : IMessage<EntityHeadInfoNotify>, IMessage, IEquatable<EntityHeadInfoNotify>, IDeepCloneable<EntityHeadInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 14;

	private long entityId_;

	public const int TidNameFieldNumber = 13;

	private string tidName_ = "";

	public const int IconFieldNumber = 5;

	private string icon_ = "";

	public const int SecondaryNameFieldNumber = 8;

	private string secondaryName_ = "";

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
	public string TidName
	{
		get
		{
			return tidName_;
		}
		set
		{
			tidName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Icon
	{
		get
		{
			return icon_;
		}
		set
		{
			icon_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SecondaryName
	{
		get
		{
			return secondaryName_;
		}
		set
		{
			secondaryName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static EntityHeadInfoNotify Create()
	{
		return new EntityHeadInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityHeadInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityHeadInfoNotify(EntityHeadInfoNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		tidName_ = other.tidName_;
		icon_ = other.icon_;
		secondaryName_ = other.secondaryName_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityHeadInfoNotify Clone()
	{
		return new EntityHeadInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityHeadInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityHeadInfoNotify other)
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
		if (TidName != other.TidName)
		{
			return false;
		}
		if (Icon != other.Icon)
		{
			return false;
		}
		if (SecondaryName != other.SecondaryName)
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
		if (TidName.Length != 0)
		{
			num ^= TidName.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (SecondaryName.Length != 0)
		{
			num ^= SecondaryName.GetHashCode();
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
		if (Icon.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(Icon);
		}
		if (SecondaryName.Length != 0)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(SecondaryName);
		}
		if (TidName.Length != 0)
		{
			output.WriteRawTag((byte)106);
			output.WriteString(TidName);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)112);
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
		if (TidName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TidName);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (SecondaryName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SecondaryName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityHeadInfoNotify other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.TidName.Length != 0)
			{
				TidName = other.TidName;
			}
			if (other.Icon.Length != 0)
			{
				Icon = other.Icon;
			}
			if (other.SecondaryName.Length != 0)
			{
				SecondaryName = other.SecondaryName;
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
			case 42u:
				Icon = input.ReadString();
				break;
			case 66u:
				SecondaryName = input.ReadString();
				break;
			case 106u:
				TidName = input.ReadString();
				break;
			case 112u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneItemAttributeChangeNotify)]
public sealed class SceneItemAttributeChangeNotify : IMessage<SceneItemAttributeChangeNotify>, IMessage, IEquatable<SceneItemAttributeChangeNotify>, IDeepCloneable<SceneItemAttributeChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 12;

	private long entityId_;

	public const int AttributeIdFieldNumber = 15;

	private int attributeId_;

	public const int IsAddFieldNumber = 9;

	private bool isAdd_;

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
	public int AttributeId
	{
		get
		{
			return attributeId_;
		}
		set
		{
			attributeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsAdd
	{
		get
		{
			return isAdd_;
		}
		set
		{
			isAdd_ = value;
		}
	}

	public static SceneItemAttributeChangeNotify Create()
	{
		return new SceneItemAttributeChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemAttributeChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemAttributeChangeNotify(SceneItemAttributeChangeNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		attributeId_ = other.attributeId_;
		isAdd_ = other.isAdd_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemAttributeChangeNotify Clone()
	{
		return new SceneItemAttributeChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneItemAttributeChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneItemAttributeChangeNotify other)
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
		if (AttributeId != other.AttributeId)
		{
			return false;
		}
		if (IsAdd != other.IsAdd)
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
		if (AttributeId != 0)
		{
			num ^= AttributeId.GetHashCode();
		}
		if (IsAdd)
		{
			num ^= IsAdd.GetHashCode();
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
		if (IsAdd)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsAdd);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(EntityId);
		}
		if (AttributeId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(AttributeId);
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
		if (AttributeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttributeId);
		}
		if (IsAdd)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneItemAttributeChangeNotify other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.AttributeId != 0)
			{
				AttributeId = other.AttributeId;
			}
			if (other.IsAdd)
			{
				IsAdd = other.IsAdd;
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
			case 72u:
				IsAdd = input.ReadBool();
				break;
			case 96u:
				EntityId = input.ReadInt64();
				break;
			case 120u:
				AttributeId = input.ReadInt32();
				break;
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityRemoveNotify)]
public sealed class EntityRemoveNotify : IMessage<EntityRemoveNotify>, IMessage, IEquatable<EntityRemoveNotify>, IDeepCloneable<EntityRemoveNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RemoveInfosFieldNumber = 14;

	private static readonly FieldCodec<EntityRemoveInfo> _repeated_removeInfos_codec = FieldCodec.ForMessage<EntityRemoveInfo>(114u, EntityRemoveInfo.Parser);

	private readonly RepeatedField<EntityRemoveInfo> removeInfos_ = new RepeatedField<EntityRemoveInfo>();

	public const int IsRemoveFieldNumber = 10;

	private bool isRemove_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EntityRemoveInfo> RemoveInfos => removeInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsRemove
	{
		get
		{
			return isRemove_;
		}
		set
		{
			isRemove_ = value;
		}
	}

	public static EntityRemoveNotify Create()
	{
		return new EntityRemoveNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityRemoveNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityRemoveNotify(EntityRemoveNotify other)
		: this()
	{
		removeInfos_ = other.removeInfos_.Clone();
		isRemove_ = other.isRemove_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityRemoveNotify Clone()
	{
		return new EntityRemoveNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityRemoveNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityRemoveNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!removeInfos_.Equals(other.removeInfos_))
		{
			return false;
		}
		if (IsRemove != other.IsRemove)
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
		num ^= ((object)removeInfos_).GetHashCode();
		if (IsRemove)
		{
			num ^= IsRemove.GetHashCode();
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
		if (IsRemove)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(IsRemove);
		}
		removeInfos_.WriteTo(ref output, _repeated_removeInfos_codec);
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
		num += removeInfos_.CalculateSize(_repeated_removeInfos_codec);
		if (IsRemove)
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
	public void MergeFrom(EntityRemoveNotify other)
	{
		if (other != null)
		{
			removeInfos_.Add((IEnumerable<EntityRemoveInfo>)other.removeInfos_);
			if (other.IsRemove)
			{
				IsRemove = other.IsRemove;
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
			case 80u:
				IsRemove = input.ReadBool();
				break;
			case 114u:
				removeInfos_.AddEntriesFrom(ref input, _repeated_removeInfos_codec);
				break;
			}
		}
	}
}

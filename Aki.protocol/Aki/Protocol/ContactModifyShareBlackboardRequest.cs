using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ContactModifyShareBlackboardRequest)]
public sealed class ContactModifyShareBlackboardRequest : IMessage<ContactModifyShareBlackboardRequest>, IMessage, IEquatable<ContactModifyShareBlackboardRequest>, IDeepCloneable<ContactModifyShareBlackboardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ShareBlackboardIdFieldNumber = 2;

	private long shareBlackboardId_;

	public const int EntityIdFieldNumber = 6;

	private long entityId_;

	public const int ParamListFieldNumber = 14;

	private static readonly FieldCodec<BlackboardParam> _repeated_paramList_codec = FieldCodec.ForMessage<BlackboardParam>(114u, BlackboardParam.Parser);

	private readonly RepeatedField<BlackboardParam> paramList_ = new RepeatedField<BlackboardParam>();

	public const int RemoveKeysFieldNumber = 3;

	private static readonly FieldCodec<string> _repeated_removeKeys_codec = FieldCodec.ForString(26u);

	private readonly RepeatedField<string> removeKeys_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ShareBlackboardId
	{
		get
		{
			return shareBlackboardId_;
		}
		set
		{
			shareBlackboardId_ = value;
		}
	}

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
	public RepeatedField<BlackboardParam> ParamList => paramList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> RemoveKeys => removeKeys_;

	public static ContactModifyShareBlackboardRequest Create()
	{
		return new ContactModifyShareBlackboardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContactModifyShareBlackboardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContactModifyShareBlackboardRequest(ContactModifyShareBlackboardRequest other)
		: this()
	{
		shareBlackboardId_ = other.shareBlackboardId_;
		entityId_ = other.entityId_;
		paramList_ = other.paramList_.Clone();
		removeKeys_ = other.removeKeys_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContactModifyShareBlackboardRequest Clone()
	{
		return new ContactModifyShareBlackboardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ContactModifyShareBlackboardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ContactModifyShareBlackboardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ShareBlackboardId != other.ShareBlackboardId)
		{
			return false;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (!paramList_.Equals(other.paramList_))
		{
			return false;
		}
		if (!removeKeys_.Equals(other.removeKeys_))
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
		if (ShareBlackboardId != 0L)
		{
			num ^= ShareBlackboardId.GetHashCode();
		}
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		num ^= ((object)paramList_).GetHashCode();
		num ^= ((object)removeKeys_).GetHashCode();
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
		if (ShareBlackboardId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(ShareBlackboardId);
		}
		removeKeys_.WriteTo(ref output, _repeated_removeKeys_codec);
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(EntityId);
		}
		paramList_.WriteTo(ref output, _repeated_paramList_codec);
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
		if (ShareBlackboardId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ShareBlackboardId);
		}
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		num += paramList_.CalculateSize(_repeated_paramList_codec);
		num += removeKeys_.CalculateSize(_repeated_removeKeys_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ContactModifyShareBlackboardRequest other)
	{
		if (other != null)
		{
			if (other.ShareBlackboardId != 0L)
			{
				ShareBlackboardId = other.ShareBlackboardId;
			}
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			paramList_.Add((IEnumerable<BlackboardParam>)other.paramList_);
			removeKeys_.Add((IEnumerable<string>)other.removeKeys_);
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
			case 16u:
				ShareBlackboardId = input.ReadInt64();
				break;
			case 26u:
				removeKeys_.AddEntriesFrom(ref input, _repeated_removeKeys_codec);
				break;
			case 48u:
				EntityId = input.ReadInt64();
				break;
			case 114u:
				paramList_.AddEntriesFrom(ref input, _repeated_paramList_codec);
				break;
			}
		}
	}
}

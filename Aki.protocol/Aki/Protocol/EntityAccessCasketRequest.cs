using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityAccessCasketRequest)]
public sealed class EntityAccessCasketRequest : IMessage<EntityAccessCasketRequest>, IMessage, IEquatable<EntityAccessCasketRequest>, IDeepCloneable<EntityAccessCasketRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIncIdFieldNumber = 5;

	private long entityIncId_;

	public const int AccessEntityIncIdsFieldNumber = 4;

	private static readonly FieldCodec<long> _repeated_accessEntityIncIds_codec = FieldCodec.ForInt64(34u);

	private readonly RepeatedField<long> accessEntityIncIds_ = new RepeatedField<long>();

	public const int IsEnterFieldNumber = 11;

	private bool isEnter_;

	public const int CasketEntityIncIdFieldNumber = 14;

	private long casketEntityIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityIncId
	{
		get
		{
			return entityIncId_;
		}
		set
		{
			entityIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> AccessEntityIncIds => accessEntityIncIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsEnter
	{
		get
		{
			return isEnter_;
		}
		set
		{
			isEnter_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CasketEntityIncId
	{
		get
		{
			return casketEntityIncId_;
		}
		set
		{
			casketEntityIncId_ = value;
		}
	}

	public static EntityAccessCasketRequest Create()
	{
		return new EntityAccessCasketRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityAccessCasketRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityAccessCasketRequest(EntityAccessCasketRequest other)
		: this()
	{
		entityIncId_ = other.entityIncId_;
		accessEntityIncIds_ = other.accessEntityIncIds_.Clone();
		isEnter_ = other.isEnter_;
		casketEntityIncId_ = other.casketEntityIncId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityAccessCasketRequest Clone()
	{
		return new EntityAccessCasketRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityAccessCasketRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityAccessCasketRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityIncId != other.EntityIncId)
		{
			return false;
		}
		if (!accessEntityIncIds_.Equals(other.accessEntityIncIds_))
		{
			return false;
		}
		if (IsEnter != other.IsEnter)
		{
			return false;
		}
		if (CasketEntityIncId != other.CasketEntityIncId)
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
		if (EntityIncId != 0L)
		{
			num ^= EntityIncId.GetHashCode();
		}
		num ^= ((object)accessEntityIncIds_).GetHashCode();
		if (IsEnter)
		{
			num ^= IsEnter.GetHashCode();
		}
		if (CasketEntityIncId != 0L)
		{
			num ^= CasketEntityIncId.GetHashCode();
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
		accessEntityIncIds_.WriteTo(ref output, _repeated_accessEntityIncIds_codec);
		if (EntityIncId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(EntityIncId);
		}
		if (IsEnter)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsEnter);
		}
		if (CasketEntityIncId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(CasketEntityIncId);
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
		if (EntityIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityIncId);
		}
		num += accessEntityIncIds_.CalculateSize(_repeated_accessEntityIncIds_codec);
		if (IsEnter)
		{
			num += 2;
		}
		if (CasketEntityIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CasketEntityIncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityAccessCasketRequest other)
	{
		if (other != null)
		{
			if (other.EntityIncId != 0L)
			{
				EntityIncId = other.EntityIncId;
			}
			accessEntityIncIds_.Add((IEnumerable<long>)other.accessEntityIncIds_);
			if (other.IsEnter)
			{
				IsEnter = other.IsEnter;
			}
			if (other.CasketEntityIncId != 0L)
			{
				CasketEntityIncId = other.CasketEntityIncId;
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
			case 32u:
			case 34u:
				accessEntityIncIds_.AddEntriesFrom(ref input, _repeated_accessEntityIncIds_codec);
				break;
			case 40u:
				EntityIncId = input.ReadInt64();
				break;
			case 88u:
				IsEnter = input.ReadBool();
				break;
			case 112u:
				CasketEntityIncId = input.ReadInt64();
				break;
			}
		}
	}
}

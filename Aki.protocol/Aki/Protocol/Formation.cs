using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class Formation : IMessage<Formation>, IMessage, IEquatable<Formation>, IDeepCloneable<Formation>, IBufferMessage
{
	private static readonly MessageParser<Formation> _parser = new MessageParser<Formation>((Func<Formation>)(() => new Formation()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int RoleIndexFieldNumber = 2;

	private int roleIndex_;

	public const int RoleFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_role_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> role_ = new RepeatedField<int>();

	public const int IsCurrentFieldNumber = 4;

	private bool isCurrent_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Formation> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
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
	public int RoleIndex
	{
		get
		{
			return roleIndex_;
		}
		set
		{
			roleIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Role => role_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsCurrent
	{
		get
		{
			return isCurrent_;
		}
		set
		{
			isCurrent_ = value;
		}
	}

	public static Formation Create()
	{
		return new Formation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Formation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Formation(Formation other)
		: this()
	{
		id_ = other.id_;
		roleIndex_ = other.roleIndex_;
		role_ = other.role_.Clone();
		isCurrent_ = other.isCurrent_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Formation Clone()
	{
		return new Formation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Formation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Formation other)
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
		if (RoleIndex != other.RoleIndex)
		{
			return false;
		}
		if (!role_.Equals(other.role_))
		{
			return false;
		}
		if (IsCurrent != other.IsCurrent)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (RoleIndex != 0)
		{
			num ^= RoleIndex.GetHashCode();
		}
		num ^= ((object)role_).GetHashCode();
		if (IsCurrent)
		{
			num ^= IsCurrent.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (RoleIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RoleIndex);
		}
		role_.WriteTo(ref output, _repeated_role_codec);
		if (IsCurrent)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsCurrent);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (RoleIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleIndex);
		}
		num += role_.CalculateSize(_repeated_role_codec);
		if (IsCurrent)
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
	public void MergeFrom(Formation other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.RoleIndex != 0)
			{
				RoleIndex = other.RoleIndex;
			}
			role_.Add((IEnumerable<int>)other.role_);
			if (other.IsCurrent)
			{
				IsCurrent = other.IsCurrent;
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
			case 8u:
				Id = input.ReadInt32();
				break;
			case 16u:
				RoleIndex = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				role_.AddEntriesFrom(ref input, _repeated_role_codec);
				break;
			case 32u:
				IsCurrent = input.ReadBool();
				break;
			}
		}
	}
}

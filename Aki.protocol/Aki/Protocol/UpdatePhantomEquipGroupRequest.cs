using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UpdatePhantomEquipGroupRequest)]
public sealed class UpdatePhantomEquipGroupRequest : IMessage<UpdatePhantomEquipGroupRequest>, IMessage, IEquatable<UpdatePhantomEquipGroupRequest>, IDeepCloneable<UpdatePhantomEquipGroupRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 13;

	private int index_;

	public const int RoleIdFieldNumber = 11;

	private int roleId_;

	public const int PhantomIncrIdsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_phantomIncrIds_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> phantomIncrIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PhantomIncrIds => phantomIncrIds_;

	public static UpdatePhantomEquipGroupRequest Create()
	{
		return new UpdatePhantomEquipGroupRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdatePhantomEquipGroupRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdatePhantomEquipGroupRequest(UpdatePhantomEquipGroupRequest other)
		: this()
	{
		index_ = other.index_;
		roleId_ = other.roleId_;
		phantomIncrIds_ = other.phantomIncrIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdatePhantomEquipGroupRequest Clone()
	{
		return new UpdatePhantomEquipGroupRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UpdatePhantomEquipGroupRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UpdatePhantomEquipGroupRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (!phantomIncrIds_.Equals(other.phantomIncrIds_))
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
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		num ^= ((object)phantomIncrIds_).GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(RoleId);
		}
		phantomIncrIds_.WriteTo(ref output, _repeated_phantomIncrIds_codec);
		if (Index != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(Index);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		num += phantomIncrIds_.CalculateSize(_repeated_phantomIncrIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UpdatePhantomEquipGroupRequest other)
	{
		if (other != null)
		{
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			phantomIncrIds_.Add((IEnumerable<int>)other.phantomIncrIds_);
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
				RoleId = input.ReadInt32();
				break;
			case 96u:
			case 98u:
				phantomIncrIds_.AddEntriesFrom(ref input, _repeated_phantomIncrIds_codec);
				break;
			case 104u:
				Index = input.ReadInt32();
				break;
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GroupFormation : IMessage<GroupFormation>, IMessage, IEquatable<GroupFormation>, IDeepCloneable<GroupFormation>, IBufferMessage
{
	private static readonly MessageParser<GroupFormation> _parser = new MessageParser<GroupFormation>((Func<GroupFormation>)(() => new GroupFormation()));

	private UnknownFieldSet _unknownFields;

	public const int LevelGroupFieldNumber = 1;

	private int levelGroup_;

	public const int RoleIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_roleIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> roleIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GroupFormation> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelGroup
	{
		get
		{
			return levelGroup_;
		}
		set
		{
			levelGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleIds => roleIds_;

	public static GroupFormation Create()
	{
		return new GroupFormation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GroupFormation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GroupFormation(GroupFormation other)
		: this()
	{
		levelGroup_ = other.levelGroup_;
		roleIds_ = other.roleIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GroupFormation Clone()
	{
		return new GroupFormation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GroupFormation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GroupFormation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelGroup != other.LevelGroup)
		{
			return false;
		}
		if (!roleIds_.Equals(other.roleIds_))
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
		if (LevelGroup != 0)
		{
			num ^= LevelGroup.GetHashCode();
		}
		num ^= ((object)roleIds_).GetHashCode();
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
		if (LevelGroup != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelGroup);
		}
		roleIds_.WriteTo(ref output, _repeated_roleIds_codec);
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
		if (LevelGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelGroup);
		}
		num += roleIds_.CalculateSize(_repeated_roleIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GroupFormation other)
	{
		if (other != null)
		{
			if (other.LevelGroup != 0)
			{
				LevelGroup = other.LevelGroup;
			}
			roleIds_.Add((IEnumerable<int>)other.roleIds_);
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
				LevelGroup = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				roleIds_.AddEntriesFrom(ref input, _repeated_roleIds_codec);
				break;
			}
		}
	}
}

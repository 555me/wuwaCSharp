using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueResFormation : IMessage<RogueResFormation>, IMessage, IEquatable<RogueResFormation>, IDeepCloneable<RogueResFormation>, IBufferMessage
{
	private static readonly MessageParser<RogueResFormation> _parser = new MessageParser<RogueResFormation>((Func<RogueResFormation>)(() => new RogueResFormation()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_roleId_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> roleId_ = new RepeatedField<int>();

	public const int LinkIdFieldNumber = 2;

	private int linkId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RogueResFormation> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleId => roleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LinkId
	{
		get
		{
			return linkId_;
		}
		set
		{
			linkId_ = value;
		}
	}

	public static RogueResFormation Create()
	{
		return new RogueResFormation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResFormation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResFormation(RogueResFormation other)
		: this()
	{
		roleId_ = other.roleId_.Clone();
		linkId_ = other.linkId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResFormation Clone()
	{
		return new RogueResFormation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResFormation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResFormation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roleId_.Equals(other.roleId_))
		{
			return false;
		}
		if (LinkId != other.LinkId)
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
		num ^= ((object)roleId_).GetHashCode();
		if (LinkId != 0)
		{
			num ^= LinkId.GetHashCode();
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
		roleId_.WriteTo(ref output, _repeated_roleId_codec);
		if (LinkId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LinkId);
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
		num += roleId_.CalculateSize(_repeated_roleId_codec);
		if (LinkId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LinkId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResFormation other)
	{
		if (other != null)
		{
			roleId_.Add((IEnumerable<int>)other.roleId_);
			if (other.LinkId != 0)
			{
				LinkId = other.LinkId;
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
			case 10u:
				roleId_.AddEntriesFrom(ref input, _repeated_roleId_codec);
				break;
			case 16u:
				LinkId = input.ReadInt32();
				break;
			}
		}
	}
}

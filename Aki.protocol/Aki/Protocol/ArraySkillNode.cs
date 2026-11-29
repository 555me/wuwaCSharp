using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ArraySkillNode : IMessage<ArraySkillNode>, IMessage, IEquatable<ArraySkillNode>, IDeepCloneable<ArraySkillNode>, IBufferMessage
{
	private static readonly MessageParser<ArraySkillNode> _parser = new MessageParser<ArraySkillNode>((Func<ArraySkillNode>)(() => new ArraySkillNode()));

	private UnknownFieldSet _unknownFields;

	public const int SkillNodeIdFieldNumber = 1;

	private int skillNodeId_;

	public const int IsActiveFieldNumber = 2;

	private bool isActive_;

	public const int SkillIdFieldNumber = 3;

	private int skillId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ArraySkillNode> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillNodeId
	{
		get
		{
			return skillNodeId_;
		}
		set
		{
			skillNodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsActive
	{
		get
		{
			return isActive_;
		}
		set
		{
			isActive_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillId
	{
		get
		{
			return skillId_;
		}
		set
		{
			skillId_ = value;
		}
	}

	public static ArraySkillNode Create()
	{
		return new ArraySkillNode();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ArraySkillNode()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ArraySkillNode(ArraySkillNode other)
		: this()
	{
		skillNodeId_ = other.skillNodeId_;
		isActive_ = other.isActive_;
		skillId_ = other.skillId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ArraySkillNode Clone()
	{
		return new ArraySkillNode(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ArraySkillNode);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ArraySkillNode other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SkillNodeId != other.SkillNodeId)
		{
			return false;
		}
		if (IsActive != other.IsActive)
		{
			return false;
		}
		if (SkillId != other.SkillId)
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
		if (SkillNodeId != 0)
		{
			num ^= SkillNodeId.GetHashCode();
		}
		if (IsActive)
		{
			num ^= IsActive.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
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
		if (SkillNodeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SkillNodeId);
		}
		if (IsActive)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsActive);
		}
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SkillId);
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
		if (SkillNodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillNodeId);
		}
		if (IsActive)
		{
			num += 2;
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ArraySkillNode other)
	{
		if (other != null)
		{
			if (other.SkillNodeId != 0)
			{
				SkillNodeId = other.SkillNodeId;
			}
			if (other.IsActive)
			{
				IsActive = other.IsActive;
			}
			if (other.SkillId != 0)
			{
				SkillId = other.SkillId;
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
				SkillNodeId = input.ReadInt32();
				break;
			case 16u:
				IsActive = input.ReadBool();
				break;
			case 24u:
				SkillId = input.ReadInt32();
				break;
			}
		}
	}
}

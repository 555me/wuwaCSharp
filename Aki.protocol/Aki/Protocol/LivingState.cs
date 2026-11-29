using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LivingState : IMessage<LivingState>, IMessage, IEquatable<LivingState>, IDeepCloneable<LivingState>, IBufferMessage
{
	private static readonly MessageParser<LivingState> _parser = new MessageParser<LivingState>((Func<LivingState>)(() => new LivingState()));

	private UnknownFieldSet _unknownFields;

	public const int GroupFieldNumber = 1;

	private int group_;

	public const int LivingStatusFieldNumber = 2;

	private LivingStatus livingStatus_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LivingState> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Group
	{
		get
		{
			return group_;
		}
		set
		{
			group_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LivingStatus LivingStatus
	{
		get
		{
			return livingStatus_;
		}
		set
		{
			livingStatus_ = value;
		}
	}

	public static LivingState Create()
	{
		return new LivingState();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LivingState()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LivingState(LivingState other)
		: this()
	{
		group_ = other.group_;
		livingStatus_ = other.livingStatus_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LivingState Clone()
	{
		return new LivingState(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LivingState);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LivingState other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Group != other.Group)
		{
			return false;
		}
		if (LivingStatus != other.LivingStatus)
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
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (LivingStatus != LivingStatus.Alive)
		{
			num ^= LivingStatus.GetHashCode();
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
		if (Group != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Group);
		}
		if (LivingStatus != LivingStatus.Alive)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)LivingStatus);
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
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (LivingStatus != LivingStatus.Alive)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LivingStatus);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LivingState other)
	{
		if (other != null)
		{
			if (other.Group != 0)
			{
				Group = other.Group;
			}
			if (other.LivingStatus != LivingStatus.Alive)
			{
				LivingStatus = other.LivingStatus;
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
				Group = input.ReadInt32();
				break;
			case 16u:
				LivingStatus = (LivingStatus)input.ReadEnum();
				break;
			}
		}
	}
}

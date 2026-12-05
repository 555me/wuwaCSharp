using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AudioStatePb : IMessage<AudioStatePb>, IMessage, IEquatable<AudioStatePb>, IDeepCloneable<AudioStatePb>, IBufferMessage
{
	private static readonly MessageParser<AudioStatePb> _parser = new MessageParser<AudioStatePb>((Func<AudioStatePb>)(() => new AudioStatePb()));

	private UnknownFieldSet _unknownFields;

	public const int TreeOwnerIdFieldNumber = 1;

	private int treeOwnerId_;

	public const int TreeIncIdFieldNumber = 2;

	private long treeIncId_;

	public const int GroupFieldNumber = 3;

	private string group_ = "";

	public const int StateFieldNumber = 4;

	private string state_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AudioStatePb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TreeOwnerId
	{
		get
		{
			return treeOwnerId_;
		}
		set
		{
			treeOwnerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TreeIncId
	{
		get
		{
			return treeIncId_;
		}
		set
		{
			treeIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Group
	{
		get
		{
			return group_;
		}
		set
		{
			group_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static AudioStatePb Create()
	{
		return new AudioStatePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AudioStatePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AudioStatePb(AudioStatePb other)
		: this()
	{
		treeOwnerId_ = other.treeOwnerId_;
		treeIncId_ = other.treeIncId_;
		group_ = other.group_;
		state_ = other.state_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AudioStatePb Clone()
	{
		return new AudioStatePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AudioStatePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AudioStatePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TreeOwnerId != other.TreeOwnerId)
		{
			return false;
		}
		if (TreeIncId != other.TreeIncId)
		{
			return false;
		}
		if (Group != other.Group)
		{
			return false;
		}
		if (State != other.State)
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
		if (TreeOwnerId != 0)
		{
			num ^= TreeOwnerId.GetHashCode();
		}
		if (TreeIncId != 0L)
		{
			num ^= TreeIncId.GetHashCode();
		}
		if (Group.Length != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (State.Length != 0)
		{
			num ^= State.GetHashCode();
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
		if (TreeOwnerId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TreeOwnerId);
		}
		if (TreeIncId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(TreeIncId);
		}
		if (Group.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(Group);
		}
		if (State.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(State);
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
		if (TreeOwnerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreeOwnerId);
		}
		if (TreeIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TreeIncId);
		}
		if (Group.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Group);
		}
		if (State.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(State);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AudioStatePb other)
	{
		if (other != null)
		{
			if (other.TreeOwnerId != 0)
			{
				TreeOwnerId = other.TreeOwnerId;
			}
			if (other.TreeIncId != 0L)
			{
				TreeIncId = other.TreeIncId;
			}
			if (other.Group.Length != 0)
			{
				Group = other.Group;
			}
			if (other.State.Length != 0)
			{
				State = other.State;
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
				TreeOwnerId = input.ReadInt32();
				break;
			case 16u:
				TreeIncId = input.ReadInt64();
				break;
			case 26u:
				Group = input.ReadString();
				break;
			case 34u:
				State = input.ReadString();
				break;
			}
		}
	}
}

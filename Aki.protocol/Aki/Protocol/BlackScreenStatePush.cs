using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BlackScreenStatePush)]
public sealed class BlackScreenStatePush : IMessage<BlackScreenStatePush>, IMessage, IEquatable<BlackScreenStatePush>, IDeepCloneable<BlackScreenStatePush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsOpenFieldNumber = 8;

	private bool isOpen_;

	public const int SourceFieldNumber = 14;

	private BlackScreenSourceType source_;

	public const int BlackScreenReasonFieldNumber = 15;

	private string blackScreenReason_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsOpen
	{
		get
		{
			return isOpen_;
		}
		set
		{
			isOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackScreenSourceType Source
	{
		get
		{
			return source_;
		}
		set
		{
			source_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string BlackScreenReason
	{
		get
		{
			return blackScreenReason_;
		}
		set
		{
			blackScreenReason_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static BlackScreenStatePush Create()
	{
		return new BlackScreenStatePush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackScreenStatePush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackScreenStatePush(BlackScreenStatePush other)
		: this()
	{
		isOpen_ = other.isOpen_;
		source_ = other.source_;
		blackScreenReason_ = other.blackScreenReason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackScreenStatePush Clone()
	{
		return new BlackScreenStatePush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BlackScreenStatePush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BlackScreenStatePush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsOpen != other.IsOpen)
		{
			return false;
		}
		if (Source != other.Source)
		{
			return false;
		}
		if (BlackScreenReason != other.BlackScreenReason)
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
		if (IsOpen)
		{
			num ^= IsOpen.GetHashCode();
		}
		if (Source != BlackScreenSourceType.BehaviorTreeNode)
		{
			num ^= Source.GetHashCode();
		}
		if (BlackScreenReason.Length != 0)
		{
			num ^= BlackScreenReason.GetHashCode();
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
		if (IsOpen)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsOpen);
		}
		if (Source != BlackScreenSourceType.BehaviorTreeNode)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)Source);
		}
		if (BlackScreenReason.Length != 0)
		{
			output.WriteRawTag((byte)122);
			output.WriteString(BlackScreenReason);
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
		if (IsOpen)
		{
			num += 2;
		}
		if (Source != BlackScreenSourceType.BehaviorTreeNode)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Source);
		}
		if (BlackScreenReason.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BlackScreenReason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BlackScreenStatePush other)
	{
		if (other != null)
		{
			if (other.IsOpen)
			{
				IsOpen = other.IsOpen;
			}
			if (other.Source != BlackScreenSourceType.BehaviorTreeNode)
			{
				Source = other.Source;
			}
			if (other.BlackScreenReason.Length != 0)
			{
				BlackScreenReason = other.BlackScreenReason;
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
			case 64u:
				IsOpen = input.ReadBool();
				break;
			case 112u:
				Source = (BlackScreenSourceType)input.ReadEnum();
				break;
			case 122u:
				BlackScreenReason = input.ReadString();
				break;
			}
		}
	}
}

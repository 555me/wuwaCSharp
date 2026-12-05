using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ResonInfo : IMessage<ResonInfo>, IMessage, IEquatable<ResonInfo>, IDeepCloneable<ResonInfo>, IBufferMessage
{
	private static readonly MessageParser<ResonInfo> _parser = new MessageParser<ResonInfo>((Func<ResonInfo>)(() => new ResonInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ResonIdFieldNumber = 1;

	private int resonId_;

	public const int IsOpenFieldNumber = 2;

	private bool isOpen_;

	public const int IncreaseFieldNumber = 3;

	private int increase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ResonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ResonId
	{
		get
		{
			return resonId_;
		}
		set
		{
			resonId_ = value;
		}
	}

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
	public int Increase
	{
		get
		{
			return increase_;
		}
		set
		{
			increase_ = value;
		}
	}

	public static ResonInfo Create()
	{
		return new ResonInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResonInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResonInfo(ResonInfo other)
		: this()
	{
		resonId_ = other.resonId_;
		isOpen_ = other.isOpen_;
		increase_ = other.increase_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResonInfo Clone()
	{
		return new ResonInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ResonInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ResonInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ResonId != other.ResonId)
		{
			return false;
		}
		if (IsOpen != other.IsOpen)
		{
			return false;
		}
		if (Increase != other.Increase)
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
		if (ResonId != 0)
		{
			num ^= ResonId.GetHashCode();
		}
		if (IsOpen)
		{
			num ^= IsOpen.GetHashCode();
		}
		if (Increase != 0)
		{
			num ^= Increase.GetHashCode();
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
		if (ResonId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ResonId);
		}
		if (IsOpen)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsOpen);
		}
		if (Increase != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Increase);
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
		if (ResonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ResonId);
		}
		if (IsOpen)
		{
			num += 2;
		}
		if (Increase != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Increase);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ResonInfo other)
	{
		if (other != null)
		{
			if (other.ResonId != 0)
			{
				ResonId = other.ResonId;
			}
			if (other.IsOpen)
			{
				IsOpen = other.IsOpen;
			}
			if (other.Increase != 0)
			{
				Increase = other.Increase;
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
				ResonId = input.ReadInt32();
				break;
			case 16u:
				IsOpen = input.ReadBool();
				break;
			case 24u:
				Increase = input.ReadInt32();
				break;
			}
		}
	}
}

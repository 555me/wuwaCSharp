using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FRActionToyLvUp : IMessage<FRActionToyLvUp>, IMessage, IEquatable<FRActionToyLvUp>, IDeepCloneable<FRActionToyLvUp>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ToyIdFieldNumber = 1;

	private int toyId_;

	public const int ToyLvFieldNumber = 2;

	private long toyLv_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ToyId
	{
		get
		{
			return toyId_;
		}
		set
		{
			toyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ToyLv
	{
		get
		{
			return toyLv_;
		}
		set
		{
			toyLv_ = value;
		}
	}

	public static FRActionToyLvUp Create()
	{
		return new FRActionToyLvUp();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRActionToyLvUp()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRActionToyLvUp(FRActionToyLvUp other)
		: this()
	{
		toyId_ = other.toyId_;
		toyLv_ = other.toyLv_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRActionToyLvUp Clone()
	{
		return new FRActionToyLvUp(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FRActionToyLvUp);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FRActionToyLvUp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ToyId != other.ToyId)
		{
			return false;
		}
		if (ToyLv != other.ToyLv)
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
		if (ToyId != 0)
		{
			num ^= ToyId.GetHashCode();
		}
		if (ToyLv != 0L)
		{
			num ^= ToyLv.GetHashCode();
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
		if (ToyId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ToyId);
		}
		if (ToyLv != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(ToyLv);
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
		if (ToyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ToyId);
		}
		if (ToyLv != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ToyLv);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FRActionToyLvUp other)
	{
		if (other != null)
		{
			if (other.ToyId != 0)
			{
				ToyId = other.ToyId;
			}
			if (other.ToyLv != 0L)
			{
				ToyLv = other.ToyLv;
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
				ToyId = input.ReadInt32();
				break;
			case 16u:
				ToyLv = input.ReadInt64();
				break;
			}
		}
	}
}

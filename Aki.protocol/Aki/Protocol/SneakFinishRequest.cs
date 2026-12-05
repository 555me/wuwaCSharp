using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SneakFinishRequest)]
public sealed class SneakFinishRequest : IMessage<SneakFinishRequest>, IMessage, IEquatable<SneakFinishRequest>, IDeepCloneable<SneakFinishRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SneakIdFieldNumber = 2;

	private int sneakId_;

	public const int FinishTypeFieldNumber = 14;

	private SneakFinishType finishType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SneakId
	{
		get
		{
			return sneakId_;
		}
		set
		{
			sneakId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SneakFinishType FinishType
	{
		get
		{
			return finishType_;
		}
		set
		{
			finishType_ = value;
		}
	}

	public static SneakFinishRequest Create()
	{
		return new SneakFinishRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SneakFinishRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SneakFinishRequest(SneakFinishRequest other)
		: this()
	{
		sneakId_ = other.sneakId_;
		finishType_ = other.finishType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SneakFinishRequest Clone()
	{
		return new SneakFinishRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SneakFinishRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SneakFinishRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SneakId != other.SneakId)
		{
			return false;
		}
		if (FinishType != other.FinishType)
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
		if (SneakId != 0)
		{
			num ^= SneakId.GetHashCode();
		}
		if (FinishType != SneakFinishType.SneakSuccess)
		{
			num ^= FinishType.GetHashCode();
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
		if (SneakId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SneakId);
		}
		if (FinishType != SneakFinishType.SneakSuccess)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)FinishType);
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
		if (SneakId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SneakId);
		}
		if (FinishType != SneakFinishType.SneakSuccess)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FinishType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SneakFinishRequest other)
	{
		if (other != null)
		{
			if (other.SneakId != 0)
			{
				SneakId = other.SneakId;
			}
			if (other.FinishType != SneakFinishType.SneakSuccess)
			{
				FinishType = other.FinishType;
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
			case 16u:
				SneakId = input.ReadInt32();
				break;
			case 112u:
				FinishType = (SneakFinishType)input.ReadEnum();
				break;
			}
		}
	}
}

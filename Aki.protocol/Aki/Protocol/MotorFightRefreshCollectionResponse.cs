using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorFightRefreshCollectionResponse)]
public sealed class MotorFightRefreshCollectionResponse : IMessage<MotorFightRefreshCollectionResponse>, IMessage, IEquatable<MotorFightRefreshCollectionResponse>, IDeepCloneable<MotorFightRefreshCollectionResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 10;

	private ErrorCode errCode_;

	public const int DropsFieldNumber = 1;

	private static readonly FieldCodec<MotorFightCollectionDrop> _repeated_drops_codec = FieldCodec.ForMessage<MotorFightCollectionDrop>(10u, MotorFightCollectionDrop.Parser);

	private readonly RepeatedField<MotorFightCollectionDrop> drops_ = new RepeatedField<MotorFightCollectionDrop>();

	public const int RefreshCollectionTimesFieldNumber = 8;

	private int refreshCollectionTimes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorFightCollectionDrop> Drops => drops_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RefreshCollectionTimes
	{
		get
		{
			return refreshCollectionTimes_;
		}
		set
		{
			refreshCollectionTimes_ = value;
		}
	}

	public static MotorFightRefreshCollectionResponse Create()
	{
		return new MotorFightRefreshCollectionResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRefreshCollectionResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRefreshCollectionResponse(MotorFightRefreshCollectionResponse other)
		: this()
	{
		errCode_ = other.errCode_;
		drops_ = other.drops_.Clone();
		refreshCollectionTimes_ = other.refreshCollectionTimes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRefreshCollectionResponse Clone()
	{
		return new MotorFightRefreshCollectionResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightRefreshCollectionResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightRefreshCollectionResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrCode != other.ErrCode)
		{
			return false;
		}
		if (!drops_.Equals(other.drops_))
		{
			return false;
		}
		if (RefreshCollectionTimes != other.RefreshCollectionTimes)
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
		if (ErrCode != ErrorCode.Success)
		{
			num ^= ErrCode.GetHashCode();
		}
		num ^= ((object)drops_).GetHashCode();
		if (RefreshCollectionTimes != 0)
		{
			num ^= RefreshCollectionTimes.GetHashCode();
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
		drops_.WriteTo(ref output, _repeated_drops_codec);
		if (RefreshCollectionTimes != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(RefreshCollectionTimes);
		}
		if (ErrCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)ErrCode);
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
		if (ErrCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrCode);
		}
		num += drops_.CalculateSize(_repeated_drops_codec);
		if (RefreshCollectionTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshCollectionTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightRefreshCollectionResponse other)
	{
		if (other != null)
		{
			if (other.ErrCode != ErrorCode.Success)
			{
				ErrCode = other.ErrCode;
			}
			drops_.Add((IEnumerable<MotorFightCollectionDrop>)other.drops_);
			if (other.RefreshCollectionTimes != 0)
			{
				RefreshCollectionTimes = other.RefreshCollectionTimes;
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
			case 10u:
				drops_.AddEntriesFrom(ref input, _repeated_drops_codec);
				break;
			case 64u:
				RefreshCollectionTimes = input.ReadInt32();
				break;
			case 80u:
				ErrCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}

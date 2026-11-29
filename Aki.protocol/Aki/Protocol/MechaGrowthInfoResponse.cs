using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaGrowthInfoResponse)]
public sealed class MechaGrowthInfoResponse : IMessage<MechaGrowthInfoResponse>, IMessage, IEquatable<MechaGrowthInfoResponse>, IDeepCloneable<MechaGrowthInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 3;

	private ErrorCode errorCode_;

	public const int GrowthsFieldNumber = 9;

	private static readonly FieldCodec<MechaGrowthPb> _repeated_growths_codec = FieldCodec.ForMessage<MechaGrowthPb>(74u, MechaGrowthPb.Parser);

	private readonly RepeatedField<MechaGrowthPb> growths_ = new RepeatedField<MechaGrowthPb>();

	public const int ExpItemGainDailyFieldNumber = 1;

	private int expItemGainDaily_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MechaGrowthPb> Growths => growths_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExpItemGainDaily
	{
		get
		{
			return expItemGainDaily_;
		}
		set
		{
			expItemGainDaily_ = value;
		}
	}

	public static MechaGrowthInfoResponse Create()
	{
		return new MechaGrowthInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaGrowthInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaGrowthInfoResponse(MechaGrowthInfoResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		growths_ = other.growths_.Clone();
		expItemGainDaily_ = other.expItemGainDaily_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaGrowthInfoResponse Clone()
	{
		return new MechaGrowthInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaGrowthInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaGrowthInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!growths_.Equals(other.growths_))
		{
			return false;
		}
		if (ExpItemGainDaily != other.ExpItemGainDaily)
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		num ^= ((object)growths_).GetHashCode();
		if (ExpItemGainDaily != 0)
		{
			num ^= ExpItemGainDaily.GetHashCode();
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
		if (ExpItemGainDaily != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ExpItemGainDaily);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ErrorCode);
		}
		growths_.WriteTo(ref output, _repeated_growths_codec);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		num += growths_.CalculateSize(_repeated_growths_codec);
		if (ExpItemGainDaily != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExpItemGainDaily);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaGrowthInfoResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			growths_.Add((IEnumerable<MechaGrowthPb>)other.growths_);
			if (other.ExpItemGainDaily != 0)
			{
				ExpItemGainDaily = other.ExpItemGainDaily;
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
				ExpItemGainDaily = input.ReadInt32();
				break;
			case 24u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 74u:
				growths_.AddEntriesFrom(ref input, _repeated_growths_codec);
				break;
			}
		}
	}
}

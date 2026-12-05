using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBatchDirectRefiningResponse)]
public sealed class PhantomBatchDirectRefiningResponse : IMessage<PhantomBatchDirectRefiningResponse>, IMessage, IEquatable<PhantomBatchDirectRefiningResponse>, IDeepCloneable<PhantomBatchDirectRefiningResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 8;

	private ErrorCode errorCode_;

	public const int ItemsFieldNumber = 11;

	private static readonly FieldCodec<AddCountItemInfo> _repeated_items_codec = FieldCodec.ForMessage<AddCountItemInfo>(90u, AddCountItemInfo.Parser);

	private readonly RepeatedField<AddCountItemInfo> items_ = new RepeatedField<AddCountItemInfo>();

	public const int CostPhantomsFieldNumber = 3;

	private static readonly FieldCodec<PhantomItem> _repeated_costPhantoms_codec = FieldCodec.ForMessage<PhantomItem>(26u, PhantomItem.Parser);

	private readonly RepeatedField<PhantomItem> costPhantoms_ = new RepeatedField<PhantomItem>();

	public const int DirectRefineWeekTimesFieldNumber = 2;

	private int directRefineWeekTimes_;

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
	public RepeatedField<AddCountItemInfo> Items => items_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomItem> CostPhantoms => costPhantoms_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DirectRefineWeekTimes
	{
		get
		{
			return directRefineWeekTimes_;
		}
		set
		{
			directRefineWeekTimes_ = value;
		}
	}

	public static PhantomBatchDirectRefiningResponse Create()
	{
		return new PhantomBatchDirectRefiningResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBatchDirectRefiningResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBatchDirectRefiningResponse(PhantomBatchDirectRefiningResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		items_ = other.items_.Clone();
		costPhantoms_ = other.costPhantoms_.Clone();
		directRefineWeekTimes_ = other.directRefineWeekTimes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBatchDirectRefiningResponse Clone()
	{
		return new PhantomBatchDirectRefiningResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBatchDirectRefiningResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBatchDirectRefiningResponse other)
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
		if (!items_.Equals(other.items_))
		{
			return false;
		}
		if (!costPhantoms_.Equals(other.costPhantoms_))
		{
			return false;
		}
		if (DirectRefineWeekTimes != other.DirectRefineWeekTimes)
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
		num ^= ((object)items_).GetHashCode();
		num ^= ((object)costPhantoms_).GetHashCode();
		if (DirectRefineWeekTimes != 0)
		{
			num ^= DirectRefineWeekTimes.GetHashCode();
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
		if (DirectRefineWeekTimes != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(DirectRefineWeekTimes);
		}
		costPhantoms_.WriteTo(ref output, _repeated_costPhantoms_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)64);
			output.WriteEnum((int)ErrorCode);
		}
		items_.WriteTo(ref output, _repeated_items_codec);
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
		num += items_.CalculateSize(_repeated_items_codec);
		num += costPhantoms_.CalculateSize(_repeated_costPhantoms_codec);
		if (DirectRefineWeekTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DirectRefineWeekTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBatchDirectRefiningResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			items_.Add((IEnumerable<AddCountItemInfo>)other.items_);
			costPhantoms_.Add((IEnumerable<PhantomItem>)other.costPhantoms_);
			if (other.DirectRefineWeekTimes != 0)
			{
				DirectRefineWeekTimes = other.DirectRefineWeekTimes;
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
				DirectRefineWeekTimes = input.ReadInt32();
				break;
			case 26u:
				costPhantoms_.AddEntriesFrom(ref input, _repeated_costPhantoms_codec);
				break;
			case 64u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 90u:
				items_.AddEntriesFrom(ref input, _repeated_items_codec);
				break;
			}
		}
	}
}

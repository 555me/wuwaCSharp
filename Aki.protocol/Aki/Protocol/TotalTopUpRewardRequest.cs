using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TotalTopUpRewardRequest)]
public sealed class TotalTopUpRewardRequest : IMessage<TotalTopUpRewardRequest>, IMessage, IEquatable<TotalTopUpRewardRequest>, IDeepCloneable<TotalTopUpRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TotalTopUpRewardIdFieldNumber = 8;

	private int totalTopUpRewardId_;

	public const int SelectedIdFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_selectedId_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> selectedId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalTopUpRewardId
	{
		get
		{
			return totalTopUpRewardId_;
		}
		set
		{
			totalTopUpRewardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SelectedId => selectedId_;

	public static TotalTopUpRewardRequest Create()
	{
		return new TotalTopUpRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TotalTopUpRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TotalTopUpRewardRequest(TotalTopUpRewardRequest other)
		: this()
	{
		totalTopUpRewardId_ = other.totalTopUpRewardId_;
		selectedId_ = other.selectedId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TotalTopUpRewardRequest Clone()
	{
		return new TotalTopUpRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TotalTopUpRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TotalTopUpRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TotalTopUpRewardId != other.TotalTopUpRewardId)
		{
			return false;
		}
		if (!selectedId_.Equals(other.selectedId_))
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
		if (TotalTopUpRewardId != 0)
		{
			num ^= TotalTopUpRewardId.GetHashCode();
		}
		num ^= ((object)selectedId_).GetHashCode();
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
		if (TotalTopUpRewardId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(TotalTopUpRewardId);
		}
		selectedId_.WriteTo(ref output, _repeated_selectedId_codec);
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
		if (TotalTopUpRewardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalTopUpRewardId);
		}
		num += selectedId_.CalculateSize(_repeated_selectedId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TotalTopUpRewardRequest other)
	{
		if (other != null)
		{
			if (other.TotalTopUpRewardId != 0)
			{
				TotalTopUpRewardId = other.TotalTopUpRewardId;
			}
			selectedId_.Add((IEnumerable<int>)other.selectedId_);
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
				TotalTopUpRewardId = input.ReadInt32();
				break;
			case 104u:
			case 106u:
				selectedId_.AddEntriesFrom(ref input, _repeated_selectedId_codec);
				break;
			}
		}
	}
}

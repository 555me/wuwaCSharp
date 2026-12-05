using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GachaAccumulateRewardRequest)]
public sealed class GachaAccumulateRewardRequest : IMessage<GachaAccumulateRewardRequest>, IMessage, IEquatable<GachaAccumulateRewardRequest>, IDeepCloneable<GachaAccumulateRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GachaAccumulateIdFieldNumber = 11;

	private int gachaAccumulateId_;

	public const int RewardIdFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_rewardId_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> rewardId_ = new RepeatedField<int>();

	public const int SelectedIdFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_selectedId_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> selectedId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GachaAccumulateId
	{
		get
		{
			return gachaAccumulateId_;
		}
		set
		{
			gachaAccumulateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardId => rewardId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SelectedId => selectedId_;

	public static GachaAccumulateRewardRequest Create()
	{
		return new GachaAccumulateRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaAccumulateRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaAccumulateRewardRequest(GachaAccumulateRewardRequest other)
		: this()
	{
		gachaAccumulateId_ = other.gachaAccumulateId_;
		rewardId_ = other.rewardId_.Clone();
		selectedId_ = other.selectedId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaAccumulateRewardRequest Clone()
	{
		return new GachaAccumulateRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GachaAccumulateRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GachaAccumulateRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GachaAccumulateId != other.GachaAccumulateId)
		{
			return false;
		}
		if (!rewardId_.Equals(other.rewardId_))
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
		if (GachaAccumulateId != 0)
		{
			num ^= GachaAccumulateId.GetHashCode();
		}
		num ^= ((object)rewardId_).GetHashCode();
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
		rewardId_.WriteTo(ref output, _repeated_rewardId_codec);
		if (GachaAccumulateId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(GachaAccumulateId);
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
		if (GachaAccumulateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GachaAccumulateId);
		}
		num += rewardId_.CalculateSize(_repeated_rewardId_codec);
		num += selectedId_.CalculateSize(_repeated_selectedId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GachaAccumulateRewardRequest other)
	{
		if (other != null)
		{
			if (other.GachaAccumulateId != 0)
			{
				GachaAccumulateId = other.GachaAccumulateId;
			}
			rewardId_.Add((IEnumerable<int>)other.rewardId_);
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
			case 66u:
				rewardId_.AddEntriesFrom(ref input, _repeated_rewardId_codec);
				break;
			case 88u:
				GachaAccumulateId = input.ReadInt32();
				break;
			case 112u:
			case 114u:
				selectedId_.AddEntriesFrom(ref input, _repeated_selectedId_codec);
				break;
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InfluenceRewardResponse)]
public sealed class InfluenceRewardResponse : IMessage<InfluenceRewardResponse>, IMessage, IEquatable<InfluenceRewardResponse>, IDeepCloneable<InfluenceRewardResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 12;

	private ErrorCode code_;

	public const int InfluenceIdFieldNumber = 8;

	private int influenceId_;

	public const int RewardIndexFieldNumber = 3;

	private int rewardIndex_;

	public const int RewardItemsFieldNumber = 13;

	private static readonly Codec<int, int> _map_rewardItems_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 106u);

	private readonly MapField<int, int> rewardItems_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InfluenceId
	{
		get
		{
			return influenceId_;
		}
		set
		{
			influenceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardIndex
	{
		get
		{
			return rewardIndex_;
		}
		set
		{
			rewardIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> RewardItems => rewardItems_;

	public static InfluenceRewardResponse Create()
	{
		return new InfluenceRewardResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfluenceRewardResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfluenceRewardResponse(InfluenceRewardResponse other)
		: this()
	{
		code_ = other.code_;
		influenceId_ = other.influenceId_;
		rewardIndex_ = other.rewardIndex_;
		rewardItems_ = other.rewardItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfluenceRewardResponse Clone()
	{
		return new InfluenceRewardResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InfluenceRewardResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InfluenceRewardResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (InfluenceId != other.InfluenceId)
		{
			return false;
		}
		if (RewardIndex != other.RewardIndex)
		{
			return false;
		}
		if (!RewardItems.Equals(other.RewardItems))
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		if (InfluenceId != 0)
		{
			num ^= InfluenceId.GetHashCode();
		}
		if (RewardIndex != 0)
		{
			num ^= RewardIndex.GetHashCode();
		}
		num ^= ((object)RewardItems).GetHashCode();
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
		if (RewardIndex != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RewardIndex);
		}
		if (InfluenceId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(InfluenceId);
		}
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)Code);
		}
		rewardItems_.WriteTo(ref output, _map_rewardItems_codec);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		if (InfluenceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InfluenceId);
		}
		if (RewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardIndex);
		}
		num += rewardItems_.CalculateSize(_map_rewardItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InfluenceRewardResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			if (other.InfluenceId != 0)
			{
				InfluenceId = other.InfluenceId;
			}
			if (other.RewardIndex != 0)
			{
				RewardIndex = other.RewardIndex;
			}
			rewardItems_.MergeFrom((IDictionary<int, int>)other.rewardItems_);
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
			case 24u:
				RewardIndex = input.ReadInt32();
				break;
			case 64u:
				InfluenceId = input.ReadInt32();
				break;
			case 96u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 106u:
				rewardItems_.AddEntriesFrom(ref input, _map_rewardItems_codec);
				break;
			}
		}
	}
}

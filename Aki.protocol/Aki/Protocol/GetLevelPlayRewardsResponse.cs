using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GetLevelPlayRewardsResponse)]
public sealed class GetLevelPlayRewardsResponse : IMessage<GetLevelPlayRewardsResponse>, IMessage, IEquatable<GetLevelPlayRewardsResponse>, IDeepCloneable<GetLevelPlayRewardsResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 12;

	private ErrorCode errorCode_;

	public const int RewardNodeIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_rewardNodeIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> rewardNodeIds_ = new RepeatedField<int>();

	public const int TreasureBoxIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_treasureBoxIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> treasureBoxIds_ = new RepeatedField<int>();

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
	public RepeatedField<int> RewardNodeIds => rewardNodeIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TreasureBoxIds => treasureBoxIds_;

	public static GetLevelPlayRewardsResponse Create()
	{
		return new GetLevelPlayRewardsResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetLevelPlayRewardsResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetLevelPlayRewardsResponse(GetLevelPlayRewardsResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		rewardNodeIds_ = other.rewardNodeIds_.Clone();
		treasureBoxIds_ = other.treasureBoxIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetLevelPlayRewardsResponse Clone()
	{
		return new GetLevelPlayRewardsResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GetLevelPlayRewardsResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GetLevelPlayRewardsResponse other)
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
		if (!rewardNodeIds_.Equals(other.rewardNodeIds_))
		{
			return false;
		}
		if (!treasureBoxIds_.Equals(other.treasureBoxIds_))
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
		num ^= ((object)rewardNodeIds_).GetHashCode();
		num ^= ((object)treasureBoxIds_).GetHashCode();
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
		rewardNodeIds_.WriteTo(ref output, _repeated_rewardNodeIds_codec);
		treasureBoxIds_.WriteTo(ref output, _repeated_treasureBoxIds_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)ErrorCode);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		num += rewardNodeIds_.CalculateSize(_repeated_rewardNodeIds_codec);
		num += treasureBoxIds_.CalculateSize(_repeated_treasureBoxIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GetLevelPlayRewardsResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			rewardNodeIds_.Add((IEnumerable<int>)other.rewardNodeIds_);
			treasureBoxIds_.Add((IEnumerable<int>)other.treasureBoxIds_);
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
			case 26u:
				rewardNodeIds_.AddEntriesFrom(ref input, _repeated_rewardNodeIds_codec);
				break;
			case 56u:
			case 58u:
				treasureBoxIds_.AddEntriesFrom(ref input, _repeated_treasureBoxIds_codec);
				break;
			case 96u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}

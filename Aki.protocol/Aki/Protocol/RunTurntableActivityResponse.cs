using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RunTurntableActivityResponse)]
public sealed class RunTurntableActivityResponse : IMessage<RunTurntableActivityResponse>, IMessage, IEquatable<RunTurntableActivityResponse>, IDeepCloneable<RunTurntableActivityResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 4;

	private ErrorCode errorCode_;

	public const int RewardIdFieldNumber = 13;

	private int rewardId_;

	public const int IsFinishCurRoundFieldNumber = 9;

	private bool isFinishCurRound_;

	public const int ItemMapFieldNumber = 14;

	private static readonly Codec<int, int> _map_itemMap_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 114u);

	private readonly MapField<int, int> itemMap_ = new MapField<int, int>();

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
	public int RewardId
	{
		get
		{
			return rewardId_;
		}
		set
		{
			rewardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFinishCurRound
	{
		get
		{
			return isFinishCurRound_;
		}
		set
		{
			isFinishCurRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> ItemMap => itemMap_;

	public static RunTurntableActivityResponse Create()
	{
		return new RunTurntableActivityResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RunTurntableActivityResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RunTurntableActivityResponse(RunTurntableActivityResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		rewardId_ = other.rewardId_;
		isFinishCurRound_ = other.isFinishCurRound_;
		itemMap_ = other.itemMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RunTurntableActivityResponse Clone()
	{
		return new RunTurntableActivityResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RunTurntableActivityResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RunTurntableActivityResponse other)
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
		if (RewardId != other.RewardId)
		{
			return false;
		}
		if (IsFinishCurRound != other.IsFinishCurRound)
		{
			return false;
		}
		if (!ItemMap.Equals(other.ItemMap))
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
		if (RewardId != 0)
		{
			num ^= RewardId.GetHashCode();
		}
		if (IsFinishCurRound)
		{
			num ^= IsFinishCurRound.GetHashCode();
		}
		num ^= ((object)ItemMap).GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)ErrorCode);
		}
		if (IsFinishCurRound)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsFinishCurRound);
		}
		if (RewardId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(RewardId);
		}
		itemMap_.WriteTo(ref output, _map_itemMap_codec);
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
		if (RewardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardId);
		}
		if (IsFinishCurRound)
		{
			num += 2;
		}
		num += itemMap_.CalculateSize(_map_itemMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RunTurntableActivityResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.RewardId != 0)
			{
				RewardId = other.RewardId;
			}
			if (other.IsFinishCurRound)
			{
				IsFinishCurRound = other.IsFinishCurRound;
			}
			itemMap_.MergeFrom((IDictionary<int, int>)other.itemMap_);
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
			case 32u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 72u:
				IsFinishCurRound = input.ReadBool();
				break;
			case 104u:
				RewardId = input.ReadInt32();
				break;
			case 114u:
				itemMap_.AddEntriesFrom(ref input, _map_itemMap_codec);
				break;
			}
		}
	}
}

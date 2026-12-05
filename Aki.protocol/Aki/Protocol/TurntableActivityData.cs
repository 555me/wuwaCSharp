using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TurntableActivityData : IMessage<TurntableActivityData>, IMessage, IEquatable<TurntableActivityData>, IDeepCloneable<TurntableActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsAllFinishFieldNumber = 1;

	private bool isAllFinish_;

	public const int CurRoundFieldNumber = 2;

	private int curRound_;

	public const int RewardedItemFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_rewardedItem_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> rewardedItem_ = new RepeatedField<int>();

	public const int TurntableTasksFieldNumber = 4;

	private static readonly FieldCodec<ActivityTask> _repeated_turntableTasks_codec = FieldCodec.ForMessage<ActivityTask>(34u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> turntableTasks_ = new RepeatedField<ActivityTask>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsAllFinish
	{
		get
		{
			return isAllFinish_;
		}
		set
		{
			isAllFinish_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurRound
	{
		get
		{
			return curRound_;
		}
		set
		{
			curRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardedItem => rewardedItem_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> TurntableTasks => turntableTasks_;

	public static TurntableActivityData Create()
	{
		return new TurntableActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TurntableActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TurntableActivityData(TurntableActivityData other)
		: this()
	{
		isAllFinish_ = other.isAllFinish_;
		curRound_ = other.curRound_;
		rewardedItem_ = other.rewardedItem_.Clone();
		turntableTasks_ = other.turntableTasks_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TurntableActivityData Clone()
	{
		return new TurntableActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TurntableActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TurntableActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsAllFinish != other.IsAllFinish)
		{
			return false;
		}
		if (CurRound != other.CurRound)
		{
			return false;
		}
		if (!rewardedItem_.Equals(other.rewardedItem_))
		{
			return false;
		}
		if (!turntableTasks_.Equals(other.turntableTasks_))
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
		if (IsAllFinish)
		{
			num ^= IsAllFinish.GetHashCode();
		}
		if (CurRound != 0)
		{
			num ^= CurRound.GetHashCode();
		}
		num ^= ((object)rewardedItem_).GetHashCode();
		num ^= ((object)turntableTasks_).GetHashCode();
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
		if (IsAllFinish)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsAllFinish);
		}
		if (CurRound != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurRound);
		}
		rewardedItem_.WriteTo(ref output, _repeated_rewardedItem_codec);
		turntableTasks_.WriteTo(ref output, _repeated_turntableTasks_codec);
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
		if (IsAllFinish)
		{
			num += 2;
		}
		if (CurRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurRound);
		}
		num += rewardedItem_.CalculateSize(_repeated_rewardedItem_codec);
		num += turntableTasks_.CalculateSize(_repeated_turntableTasks_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TurntableActivityData other)
	{
		if (other != null)
		{
			if (other.IsAllFinish)
			{
				IsAllFinish = other.IsAllFinish;
			}
			if (other.CurRound != 0)
			{
				CurRound = other.CurRound;
			}
			rewardedItem_.Add((IEnumerable<int>)other.rewardedItem_);
			turntableTasks_.Add((IEnumerable<ActivityTask>)other.turntableTasks_);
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
				IsAllFinish = input.ReadBool();
				break;
			case 16u:
				CurRound = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				rewardedItem_.AddEntriesFrom(ref input, _repeated_rewardedItem_codec);
				break;
			case 34u:
				turntableTasks_.AddEntriesFrom(ref input, _repeated_turntableTasks_codec);
				break;
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleQuestStateNotify)]
public sealed class RoleQuestStateNotify : IMessage<RoleQuestStateNotify>, IMessage, IEquatable<RoleQuestStateNotify>, IDeepCloneable<RoleQuestStateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockPointFieldNumber = 4;

	private int unlockPoint_;

	public const int MaxUnlockPointFieldNumber = 7;

	private int maxUnlockPoint_;

	public const int InProgressFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_inProgress_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> inProgress_ = new RepeatedField<int>();

	public const int UnlockFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_unlock_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> unlock_ = new RepeatedField<int>();

	public const int OverFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_over_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> over_ = new RepeatedField<int>();

	public const int LastAddPointTimeFieldNumber = 8;

	private long lastAddPointTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnlockPoint
	{
		get
		{
			return unlockPoint_;
		}
		set
		{
			unlockPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxUnlockPoint
	{
		get
		{
			return maxUnlockPoint_;
		}
		set
		{
			maxUnlockPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> InProgress => inProgress_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Unlock => unlock_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Over => over_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LastAddPointTime
	{
		get
		{
			return lastAddPointTime_;
		}
		set
		{
			lastAddPointTime_ = value;
		}
	}

	public static RoleQuestStateNotify Create()
	{
		return new RoleQuestStateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleQuestStateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleQuestStateNotify(RoleQuestStateNotify other)
		: this()
	{
		unlockPoint_ = other.unlockPoint_;
		maxUnlockPoint_ = other.maxUnlockPoint_;
		inProgress_ = other.inProgress_.Clone();
		unlock_ = other.unlock_.Clone();
		over_ = other.over_.Clone();
		lastAddPointTime_ = other.lastAddPointTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleQuestStateNotify Clone()
	{
		return new RoleQuestStateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleQuestStateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleQuestStateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UnlockPoint != other.UnlockPoint)
		{
			return false;
		}
		if (MaxUnlockPoint != other.MaxUnlockPoint)
		{
			return false;
		}
		if (!inProgress_.Equals(other.inProgress_))
		{
			return false;
		}
		if (!unlock_.Equals(other.unlock_))
		{
			return false;
		}
		if (!over_.Equals(other.over_))
		{
			return false;
		}
		if (LastAddPointTime != other.LastAddPointTime)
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
		if (UnlockPoint != 0)
		{
			num ^= UnlockPoint.GetHashCode();
		}
		if (MaxUnlockPoint != 0)
		{
			num ^= MaxUnlockPoint.GetHashCode();
		}
		num ^= ((object)inProgress_).GetHashCode();
		num ^= ((object)unlock_).GetHashCode();
		num ^= ((object)over_).GetHashCode();
		if (LastAddPointTime != 0L)
		{
			num ^= LastAddPointTime.GetHashCode();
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
		if (UnlockPoint != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(UnlockPoint);
		}
		if (MaxUnlockPoint != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(MaxUnlockPoint);
		}
		if (LastAddPointTime != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(LastAddPointTime);
		}
		over_.WriteTo(ref output, _repeated_over_codec);
		inProgress_.WriteTo(ref output, _repeated_inProgress_codec);
		unlock_.WriteTo(ref output, _repeated_unlock_codec);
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
		if (UnlockPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockPoint);
		}
		if (MaxUnlockPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxUnlockPoint);
		}
		num += inProgress_.CalculateSize(_repeated_inProgress_codec);
		num += unlock_.CalculateSize(_repeated_unlock_codec);
		num += over_.CalculateSize(_repeated_over_codec);
		if (LastAddPointTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastAddPointTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleQuestStateNotify other)
	{
		if (other != null)
		{
			if (other.UnlockPoint != 0)
			{
				UnlockPoint = other.UnlockPoint;
			}
			if (other.MaxUnlockPoint != 0)
			{
				MaxUnlockPoint = other.MaxUnlockPoint;
			}
			inProgress_.Add((IEnumerable<int>)other.inProgress_);
			unlock_.Add((IEnumerable<int>)other.unlock_);
			over_.Add((IEnumerable<int>)other.over_);
			if (other.LastAddPointTime != 0L)
			{
				LastAddPointTime = other.LastAddPointTime;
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
			case 32u:
				UnlockPoint = input.ReadInt32();
				break;
			case 56u:
				MaxUnlockPoint = input.ReadInt32();
				break;
			case 64u:
				LastAddPointTime = input.ReadInt64();
				break;
			case 72u:
			case 74u:
				over_.AddEntriesFrom(ref input, _repeated_over_codec);
				break;
			case 88u:
			case 90u:
				inProgress_.AddEntriesFrom(ref input, _repeated_inProgress_codec);
				break;
			case 104u:
			case 106u:
				unlock_.AddEntriesFrom(ref input, _repeated_unlock_codec);
				break;
			}
		}
	}
}

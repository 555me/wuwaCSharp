using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DailyQuestUnlockAreaNotify)]
public sealed class DailyQuestUnlockAreaNotify : IMessage<DailyQuestUnlockAreaNotify>, IMessage, IEquatable<DailyQuestUnlockAreaNotify>, IDeepCloneable<DailyQuestUnlockAreaNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockAreaIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_unlockAreaIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> unlockAreaIds_ = new RepeatedField<int>();

	public const int UnlockInfluenceIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_unlockInfluenceIds_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> unlockInfluenceIds_ = new RepeatedField<int>();

	public const int CurrChoosedAreaFieldNumber = 10;

	private int currChoosedArea_;

	public const int CurrChoosedInfluenceFieldNumber = 13;

	private int currChoosedInfluence_;

	public const int IsInitFieldNumber = 3;

	private bool isInit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockAreaIds => unlockAreaIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockInfluenceIds => unlockInfluenceIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurrChoosedArea
	{
		get
		{
			return currChoosedArea_;
		}
		set
		{
			currChoosedArea_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurrChoosedInfluence
	{
		get
		{
			return currChoosedInfluence_;
		}
		set
		{
			currChoosedInfluence_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsInit
	{
		get
		{
			return isInit_;
		}
		set
		{
			isInit_ = value;
		}
	}

	public static DailyQuestUnlockAreaNotify Create()
	{
		return new DailyQuestUnlockAreaNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyQuestUnlockAreaNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyQuestUnlockAreaNotify(DailyQuestUnlockAreaNotify other)
		: this()
	{
		unlockAreaIds_ = other.unlockAreaIds_.Clone();
		unlockInfluenceIds_ = other.unlockInfluenceIds_.Clone();
		currChoosedArea_ = other.currChoosedArea_;
		currChoosedInfluence_ = other.currChoosedInfluence_;
		isInit_ = other.isInit_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyQuestUnlockAreaNotify Clone()
	{
		return new DailyQuestUnlockAreaNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DailyQuestUnlockAreaNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DailyQuestUnlockAreaNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!unlockAreaIds_.Equals(other.unlockAreaIds_))
		{
			return false;
		}
		if (!unlockInfluenceIds_.Equals(other.unlockInfluenceIds_))
		{
			return false;
		}
		if (CurrChoosedArea != other.CurrChoosedArea)
		{
			return false;
		}
		if (CurrChoosedInfluence != other.CurrChoosedInfluence)
		{
			return false;
		}
		if (IsInit != other.IsInit)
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
		num ^= ((object)unlockAreaIds_).GetHashCode();
		num ^= ((object)unlockInfluenceIds_).GetHashCode();
		if (CurrChoosedArea != 0)
		{
			num ^= CurrChoosedArea.GetHashCode();
		}
		if (CurrChoosedInfluence != 0)
		{
			num ^= CurrChoosedInfluence.GetHashCode();
		}
		if (IsInit)
		{
			num ^= IsInit.GetHashCode();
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
		unlockAreaIds_.WriteTo(ref output, _repeated_unlockAreaIds_codec);
		if (IsInit)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsInit);
		}
		if (CurrChoosedArea != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(CurrChoosedArea);
		}
		unlockInfluenceIds_.WriteTo(ref output, _repeated_unlockInfluenceIds_codec);
		if (CurrChoosedInfluence != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(CurrChoosedInfluence);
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
		num += unlockAreaIds_.CalculateSize(_repeated_unlockAreaIds_codec);
		num += unlockInfluenceIds_.CalculateSize(_repeated_unlockInfluenceIds_codec);
		if (CurrChoosedArea != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrChoosedArea);
		}
		if (CurrChoosedInfluence != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrChoosedInfluence);
		}
		if (IsInit)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DailyQuestUnlockAreaNotify other)
	{
		if (other != null)
		{
			unlockAreaIds_.Add((IEnumerable<int>)other.unlockAreaIds_);
			unlockInfluenceIds_.Add((IEnumerable<int>)other.unlockInfluenceIds_);
			if (other.CurrChoosedArea != 0)
			{
				CurrChoosedArea = other.CurrChoosedArea;
			}
			if (other.CurrChoosedInfluence != 0)
			{
				CurrChoosedInfluence = other.CurrChoosedInfluence;
			}
			if (other.IsInit)
			{
				IsInit = other.IsInit;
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
			case 18u:
				unlockAreaIds_.AddEntriesFrom(ref input, _repeated_unlockAreaIds_codec);
				break;
			case 24u:
				IsInit = input.ReadBool();
				break;
			case 80u:
				CurrChoosedArea = input.ReadInt32();
				break;
			case 88u:
			case 90u:
				unlockInfluenceIds_.AddEntriesFrom(ref input, _repeated_unlockInfluenceIds_codec);
				break;
			case 104u:
				CurrChoosedInfluence = input.ReadInt32();
				break;
			}
		}
	}
}

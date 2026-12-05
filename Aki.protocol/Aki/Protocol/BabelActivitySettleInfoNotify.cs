using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BabelActivitySettleInfoNotify)]
public sealed class BabelActivitySettleInfoNotify : IMessage<BabelActivitySettleInfoNotify>, IMessage, IEquatable<BabelActivitySettleInfoNotify>, IDeepCloneable<BabelActivitySettleInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StarFieldNumber = 3;

	private int star_;

	public const int IsPassFieldNumber = 14;

	private bool isPass_;

	public const int IsActivityCloseFieldNumber = 12;

	private bool isActivityClose_;

	public const int PassTimeFieldNumber = 13;

	private long passTime_;

	public const int NewBabelBuffIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_newBabelBuffIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> newBabelBuffIds_ = new RepeatedField<int>();

	public const int NewBabelDeTermIdFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_newBabelDeTermId_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> newBabelDeTermId_ = new RepeatedField<int>();

	public const int UseTimeFieldNumber = 7;

	private int useTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Star
	{
		get
		{
			return star_;
		}
		set
		{
			star_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsPass
	{
		get
		{
			return isPass_;
		}
		set
		{
			isPass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsActivityClose
	{
		get
		{
			return isActivityClose_;
		}
		set
		{
			isActivityClose_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PassTime
	{
		get
		{
			return passTime_;
		}
		set
		{
			passTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> NewBabelBuffIds => newBabelBuffIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> NewBabelDeTermId => newBabelDeTermId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UseTime
	{
		get
		{
			return useTime_;
		}
		set
		{
			useTime_ = value;
		}
	}

	public static BabelActivitySettleInfoNotify Create()
	{
		return new BabelActivitySettleInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivitySettleInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivitySettleInfoNotify(BabelActivitySettleInfoNotify other)
		: this()
	{
		star_ = other.star_;
		isPass_ = other.isPass_;
		isActivityClose_ = other.isActivityClose_;
		passTime_ = other.passTime_;
		newBabelBuffIds_ = other.newBabelBuffIds_.Clone();
		newBabelDeTermId_ = other.newBabelDeTermId_.Clone();
		useTime_ = other.useTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivitySettleInfoNotify Clone()
	{
		return new BabelActivitySettleInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BabelActivitySettleInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BabelActivitySettleInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Star != other.Star)
		{
			return false;
		}
		if (IsPass != other.IsPass)
		{
			return false;
		}
		if (IsActivityClose != other.IsActivityClose)
		{
			return false;
		}
		if (PassTime != other.PassTime)
		{
			return false;
		}
		if (!newBabelBuffIds_.Equals(other.newBabelBuffIds_))
		{
			return false;
		}
		if (!newBabelDeTermId_.Equals(other.newBabelDeTermId_))
		{
			return false;
		}
		if (UseTime != other.UseTime)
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
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (IsPass)
		{
			num ^= IsPass.GetHashCode();
		}
		if (IsActivityClose)
		{
			num ^= IsActivityClose.GetHashCode();
		}
		if (PassTime != 0L)
		{
			num ^= PassTime.GetHashCode();
		}
		num ^= ((object)newBabelBuffIds_).GetHashCode();
		num ^= ((object)newBabelDeTermId_).GetHashCode();
		if (UseTime != 0)
		{
			num ^= UseTime.GetHashCode();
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
		if (Star != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Star);
		}
		newBabelBuffIds_.WriteTo(ref output, _repeated_newBabelBuffIds_codec);
		if (UseTime != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(UseTime);
		}
		newBabelDeTermId_.WriteTo(ref output, _repeated_newBabelDeTermId_codec);
		if (IsActivityClose)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(IsActivityClose);
		}
		if (PassTime != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(PassTime);
		}
		if (IsPass)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(IsPass);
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
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (IsPass)
		{
			num += 2;
		}
		if (IsActivityClose)
		{
			num += 2;
		}
		if (PassTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PassTime);
		}
		num += newBabelBuffIds_.CalculateSize(_repeated_newBabelBuffIds_codec);
		num += newBabelDeTermId_.CalculateSize(_repeated_newBabelDeTermId_codec);
		if (UseTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BabelActivitySettleInfoNotify other)
	{
		if (other != null)
		{
			if (other.Star != 0)
			{
				Star = other.Star;
			}
			if (other.IsPass)
			{
				IsPass = other.IsPass;
			}
			if (other.IsActivityClose)
			{
				IsActivityClose = other.IsActivityClose;
			}
			if (other.PassTime != 0L)
			{
				PassTime = other.PassTime;
			}
			newBabelBuffIds_.Add((IEnumerable<int>)other.newBabelBuffIds_);
			newBabelDeTermId_.Add((IEnumerable<int>)other.newBabelDeTermId_);
			if (other.UseTime != 0)
			{
				UseTime = other.UseTime;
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
			case 24u:
				Star = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				newBabelBuffIds_.AddEntriesFrom(ref input, _repeated_newBabelBuffIds_codec);
				break;
			case 56u:
				UseTime = input.ReadInt32();
				break;
			case 80u:
			case 82u:
				newBabelDeTermId_.AddEntriesFrom(ref input, _repeated_newBabelDeTermId_codec);
				break;
			case 96u:
				IsActivityClose = input.ReadBool();
				break;
			case 104u:
				PassTime = input.ReadInt64();
				break;
			case 112u:
				IsPass = input.ReadBool();
				break;
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InstSettleNotify)]
public sealed class InstSettleNotify : IMessage<InstSettleNotify>, IMessage, IEquatable<InstSettleNotify>, IDeepCloneable<InstSettleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsSuccessFieldNumber = 3;

	private bool isSuccess_;

	public const int RewardFailTipsFieldNumber = 9;

	private bool rewardFailTips_;

	public const int MagnificationFieldNumber = 6;

	private int magnification_;

	public const int FromFieldNumber = 14;

	private DoubleDropFrom from_;

	public const int RewardItemsFieldNumber = 4;

	private static readonly Codec<int, RewardItemInfoList> _map_rewardItems_codec = new Codec<int, RewardItemInfoList>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<RewardItemInfoList>(18u, RewardItemInfoList.Parser), 34u);

	private readonly MapField<int, RewardItemInfoList> rewardItems_ = new MapField<int, RewardItemInfoList>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSuccess
	{
		get
		{
			return isSuccess_;
		}
		set
		{
			isSuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RewardFailTips
	{
		get
		{
			return rewardFailTips_;
		}
		set
		{
			rewardFailTips_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Magnification
	{
		get
		{
			return magnification_;
		}
		set
		{
			magnification_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DoubleDropFrom From
	{
		get
		{
			return from_;
		}
		set
		{
			from_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, RewardItemInfoList> RewardItems => rewardItems_;

	public static InstSettleNotify Create()
	{
		return new InstSettleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstSettleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstSettleNotify(InstSettleNotify other)
		: this()
	{
		isSuccess_ = other.isSuccess_;
		rewardFailTips_ = other.rewardFailTips_;
		magnification_ = other.magnification_;
		from_ = other.from_;
		rewardItems_ = other.rewardItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstSettleNotify Clone()
	{
		return new InstSettleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InstSettleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InstSettleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsSuccess != other.IsSuccess)
		{
			return false;
		}
		if (RewardFailTips != other.RewardFailTips)
		{
			return false;
		}
		if (Magnification != other.Magnification)
		{
			return false;
		}
		if (From != other.From)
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
		if (IsSuccess)
		{
			num ^= IsSuccess.GetHashCode();
		}
		if (RewardFailTips)
		{
			num ^= RewardFailTips.GetHashCode();
		}
		if (Magnification != 0)
		{
			num ^= Magnification.GetHashCode();
		}
		if (From != DoubleDropFrom.UnDefineDouble)
		{
			num ^= From.GetHashCode();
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
		if (IsSuccess)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsSuccess);
		}
		rewardItems_.WriteTo(ref output, _map_rewardItems_codec);
		if (Magnification != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(Magnification);
		}
		if (RewardFailTips)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(RewardFailTips);
		}
		if (From != DoubleDropFrom.UnDefineDouble)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)From);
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
		if (IsSuccess)
		{
			num += 2;
		}
		if (RewardFailTips)
		{
			num += 2;
		}
		if (Magnification != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Magnification);
		}
		if (From != DoubleDropFrom.UnDefineDouble)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)From);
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
	public void MergeFrom(InstSettleNotify other)
	{
		if (other != null)
		{
			if (other.IsSuccess)
			{
				IsSuccess = other.IsSuccess;
			}
			if (other.RewardFailTips)
			{
				RewardFailTips = other.RewardFailTips;
			}
			if (other.Magnification != 0)
			{
				Magnification = other.Magnification;
			}
			if (other.From != DoubleDropFrom.UnDefineDouble)
			{
				From = other.From;
			}
			rewardItems_.MergeFrom((IDictionary<int, RewardItemInfoList>)other.rewardItems_);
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
				IsSuccess = input.ReadBool();
				break;
			case 34u:
				rewardItems_.AddEntriesFrom(ref input, _map_rewardItems_codec);
				break;
			case 48u:
				Magnification = input.ReadInt32();
				break;
			case 72u:
				RewardFailTips = input.ReadBool();
				break;
			case 112u:
				From = (DoubleDropFrom)input.ReadEnum();
				break;
			}
		}
	}
}

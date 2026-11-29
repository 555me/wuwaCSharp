using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SurvivorsOption : IMessage<SurvivorsOption>, IMessage, IEquatable<SurvivorsOption>, IDeepCloneable<SurvivorsOption>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsSelectFieldNumber = 1001;

	private bool isSelect_;

	public const int CanGiveUpFieldNumber = 1002;

	private bool canGiveUp_;

	public const int CanMultiSelectFieldNumber = 1003;

	private bool canMultiSelect_;

	public const int MaxSelectCountFieldNumber = 1004;

	private int maxSelectCount_;

	public const int UseSelectCountFieldNumber = 1005;

	private int useSelectCount_;

	public const int UseRefreshCountFieldNumber = 1007;

	private int useRefreshCount_;

	public const int RefreshItemFieldNumber = 1008;

	private int refreshItem_;

	public const int RefreshCostFieldNumber = 1009;

	private int refreshCost_;

	public const int GoodsDetailsFieldNumber = 1;

	private static readonly FieldCodec<GoodsDetail> _repeated_goodsDetails_codec = FieldCodec.ForMessage<GoodsDetail>(10u, GoodsDetail.Parser);

	private readonly RepeatedField<GoodsDetail> goodsDetails_ = new RepeatedField<GoodsDetail>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSelect
	{
		get
		{
			return isSelect_;
		}
		set
		{
			isSelect_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanGiveUp
	{
		get
		{
			return canGiveUp_;
		}
		set
		{
			canGiveUp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanMultiSelect
	{
		get
		{
			return canMultiSelect_;
		}
		set
		{
			canMultiSelect_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxSelectCount
	{
		get
		{
			return maxSelectCount_;
		}
		set
		{
			maxSelectCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UseSelectCount
	{
		get
		{
			return useSelectCount_;
		}
		set
		{
			useSelectCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UseRefreshCount
	{
		get
		{
			return useRefreshCount_;
		}
		set
		{
			useRefreshCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RefreshItem
	{
		get
		{
			return refreshItem_;
		}
		set
		{
			refreshItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RefreshCost
	{
		get
		{
			return refreshCost_;
		}
		set
		{
			refreshCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GoodsDetail> GoodsDetails => goodsDetails_;

	public static SurvivorsOption Create()
	{
		return new SurvivorsOption();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsOption()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsOption(SurvivorsOption other)
		: this()
	{
		isSelect_ = other.isSelect_;
		canGiveUp_ = other.canGiveUp_;
		canMultiSelect_ = other.canMultiSelect_;
		maxSelectCount_ = other.maxSelectCount_;
		useSelectCount_ = other.useSelectCount_;
		useRefreshCount_ = other.useRefreshCount_;
		refreshItem_ = other.refreshItem_;
		refreshCost_ = other.refreshCost_;
		goodsDetails_ = other.goodsDetails_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsOption Clone()
	{
		return new SurvivorsOption(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsOption);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsOption other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsSelect != other.IsSelect)
		{
			return false;
		}
		if (CanGiveUp != other.CanGiveUp)
		{
			return false;
		}
		if (CanMultiSelect != other.CanMultiSelect)
		{
			return false;
		}
		if (MaxSelectCount != other.MaxSelectCount)
		{
			return false;
		}
		if (UseSelectCount != other.UseSelectCount)
		{
			return false;
		}
		if (UseRefreshCount != other.UseRefreshCount)
		{
			return false;
		}
		if (RefreshItem != other.RefreshItem)
		{
			return false;
		}
		if (RefreshCost != other.RefreshCost)
		{
			return false;
		}
		if (!goodsDetails_.Equals(other.goodsDetails_))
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
		if (IsSelect)
		{
			num ^= IsSelect.GetHashCode();
		}
		if (CanGiveUp)
		{
			num ^= CanGiveUp.GetHashCode();
		}
		if (CanMultiSelect)
		{
			num ^= CanMultiSelect.GetHashCode();
		}
		if (MaxSelectCount != 0)
		{
			num ^= MaxSelectCount.GetHashCode();
		}
		if (UseSelectCount != 0)
		{
			num ^= UseSelectCount.GetHashCode();
		}
		if (UseRefreshCount != 0)
		{
			num ^= UseRefreshCount.GetHashCode();
		}
		if (RefreshItem != 0)
		{
			num ^= RefreshItem.GetHashCode();
		}
		if (RefreshCost != 0)
		{
			num ^= RefreshCost.GetHashCode();
		}
		num ^= ((object)goodsDetails_).GetHashCode();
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
		goodsDetails_.WriteTo(ref output, _repeated_goodsDetails_codec);
		if (IsSelect)
		{
			output.WriteRawTag((byte)200, (byte)62);
			output.WriteBool(IsSelect);
		}
		if (CanGiveUp)
		{
			output.WriteRawTag((byte)208, (byte)62);
			output.WriteBool(CanGiveUp);
		}
		if (CanMultiSelect)
		{
			output.WriteRawTag((byte)216, (byte)62);
			output.WriteBool(CanMultiSelect);
		}
		if (MaxSelectCount != 0)
		{
			output.WriteRawTag((byte)224, (byte)62);
			output.WriteInt32(MaxSelectCount);
		}
		if (UseSelectCount != 0)
		{
			output.WriteRawTag((byte)232, (byte)62);
			output.WriteInt32(UseSelectCount);
		}
		if (UseRefreshCount != 0)
		{
			output.WriteRawTag((byte)248, (byte)62);
			output.WriteInt32(UseRefreshCount);
		}
		if (RefreshItem != 0)
		{
			output.WriteRawTag((byte)128, (byte)63);
			output.WriteInt32(RefreshItem);
		}
		if (RefreshCost != 0)
		{
			output.WriteRawTag((byte)136, (byte)63);
			output.WriteInt32(RefreshCost);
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
		if (IsSelect)
		{
			num += 3;
		}
		if (CanGiveUp)
		{
			num += 3;
		}
		if (CanMultiSelect)
		{
			num += 3;
		}
		if (MaxSelectCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MaxSelectCount);
		}
		if (UseSelectCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(UseSelectCount);
		}
		if (UseRefreshCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(UseRefreshCount);
		}
		if (RefreshItem != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RefreshItem);
		}
		if (RefreshCost != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RefreshCost);
		}
		num += goodsDetails_.CalculateSize(_repeated_goodsDetails_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsOption other)
	{
		if (other != null)
		{
			if (other.IsSelect)
			{
				IsSelect = other.IsSelect;
			}
			if (other.CanGiveUp)
			{
				CanGiveUp = other.CanGiveUp;
			}
			if (other.CanMultiSelect)
			{
				CanMultiSelect = other.CanMultiSelect;
			}
			if (other.MaxSelectCount != 0)
			{
				MaxSelectCount = other.MaxSelectCount;
			}
			if (other.UseSelectCount != 0)
			{
				UseSelectCount = other.UseSelectCount;
			}
			if (other.UseRefreshCount != 0)
			{
				UseRefreshCount = other.UseRefreshCount;
			}
			if (other.RefreshItem != 0)
			{
				RefreshItem = other.RefreshItem;
			}
			if (other.RefreshCost != 0)
			{
				RefreshCost = other.RefreshCost;
			}
			goodsDetails_.Add((IEnumerable<GoodsDetail>)other.goodsDetails_);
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
			case 10u:
				goodsDetails_.AddEntriesFrom(ref input, _repeated_goodsDetails_codec);
				break;
			case 8008u:
				IsSelect = input.ReadBool();
				break;
			case 8016u:
				CanGiveUp = input.ReadBool();
				break;
			case 8024u:
				CanMultiSelect = input.ReadBool();
				break;
			case 8032u:
				MaxSelectCount = input.ReadInt32();
				break;
			case 8040u:
				UseSelectCount = input.ReadInt32();
				break;
			case 8056u:
				UseRefreshCount = input.ReadInt32();
				break;
			case 8064u:
				RefreshItem = input.ReadInt32();
				break;
			case 8072u:
				RefreshCost = input.ReadInt32();
				break;
			}
		}
	}
}

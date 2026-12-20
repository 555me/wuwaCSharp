using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TreasureChestCountIncrementNotify)]
public sealed class TreasureChestCountIncrementNotify : IMessage<TreasureChestCountIncrementNotify>, IMessage, IEquatable<TreasureChestCountIncrementNotify>, IDeepCloneable<TreasureChestCountIncrementNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StatTypeFieldNumber = 2;

	private TreasureChestStatType statType_;

	public const int InstanceIdListFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_instanceIdList_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> instanceIdList_ = new RepeatedField<int>();

	public const int AreaIdListFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_areaIdList_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> areaIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureChestStatType StatType
	{
		get
		{
			return statType_;
		}
		set
		{
			statType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> InstanceIdList => instanceIdList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> AreaIdList => areaIdList_;

	public static TreasureChestCountIncrementNotify Create()
	{
		return new TreasureChestCountIncrementNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureChestCountIncrementNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureChestCountIncrementNotify(TreasureChestCountIncrementNotify other)
		: this()
	{
		statType_ = other.statType_;
		instanceIdList_ = other.instanceIdList_.Clone();
		areaIdList_ = other.areaIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureChestCountIncrementNotify Clone()
	{
		return new TreasureChestCountIncrementNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TreasureChestCountIncrementNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TreasureChestCountIncrementNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StatType != other.StatType)
		{
			return false;
		}
		if (!instanceIdList_.Equals(other.instanceIdList_))
		{
			return false;
		}
		if (!areaIdList_.Equals(other.areaIdList_))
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
		if (StatType != TreasureChestStatType.OneTime)
		{
			num ^= StatType.GetHashCode();
		}
		num ^= ((object)instanceIdList_).GetHashCode();
		num ^= ((object)areaIdList_).GetHashCode();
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
		if (StatType != TreasureChestStatType.OneTime)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)StatType);
		}
		areaIdList_.WriteTo(ref output, _repeated_areaIdList_codec);
		instanceIdList_.WriteTo(ref output, _repeated_instanceIdList_codec);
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
		if (StatType != TreasureChestStatType.OneTime)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)StatType);
		}
		num += instanceIdList_.CalculateSize(_repeated_instanceIdList_codec);
		num += areaIdList_.CalculateSize(_repeated_areaIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TreasureChestCountIncrementNotify other)
	{
		if (other != null)
		{
			if (other.StatType != TreasureChestStatType.OneTime)
			{
				StatType = other.StatType;
			}
			instanceIdList_.Add((IEnumerable<int>)other.instanceIdList_);
			areaIdList_.Add((IEnumerable<int>)other.areaIdList_);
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
				StatType = (TreasureChestStatType)input.ReadEnum();
				break;
			case 96u:
			case 98u:
				areaIdList_.AddEntriesFrom(ref input, _repeated_areaIdList_codec);
				break;
			case 104u:
			case 106u:
				instanceIdList_.AddEntriesFrom(ref input, _repeated_instanceIdList_codec);
				break;
			}
		}
	}
}

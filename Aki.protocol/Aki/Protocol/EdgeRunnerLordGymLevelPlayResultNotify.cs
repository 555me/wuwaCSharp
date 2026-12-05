using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EdgeRunnerLordGymLevelPlayResultNotify)]
public sealed class EdgeRunnerLordGymLevelPlayResultNotify : IMessage<EdgeRunnerLordGymLevelPlayResultNotify>, IMessage, IEquatable<EdgeRunnerLordGymLevelPlayResultNotify>, IDeepCloneable<EdgeRunnerLordGymLevelPlayResultNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsSuccessFieldNumber = 12;

	private bool isSuccess_;

	public const int IsNewRecordFieldNumber = 13;

	private bool isNewRecord_;

	public const int LordGymPassRecordFieldNumber = 3;

	private EdgeRunnerLordGymPassRecord lordGymPassRecord_;

	public const int FailLoadGymIdFieldNumber = 14;

	private int failLoadGymId_;

	public const int ItemDatasFieldNumber = 2;

	private static readonly FieldCodec<ItemData> _repeated_itemDatas_codec = FieldCodec.ForMessage<ItemData>(18u, ItemData.Parser);

	private readonly RepeatedField<ItemData> itemDatas_ = new RepeatedField<ItemData>();

	public const int IsPkgFullFieldNumber = 4;

	private bool isPkgFull_;

	public const int PassTimeFieldNumber = 8;

	private int passTime_;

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
	public bool IsNewRecord
	{
		get
		{
			return isNewRecord_;
		}
		set
		{
			isNewRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerLordGymPassRecord LordGymPassRecord
	{
		get
		{
			return lordGymPassRecord_;
		}
		set
		{
			lordGymPassRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FailLoadGymId
	{
		get
		{
			return failLoadGymId_;
		}
		set
		{
			failLoadGymId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ItemData> ItemDatas => itemDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsPkgFull
	{
		get
		{
			return isPkgFull_;
		}
		set
		{
			isPkgFull_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PassTime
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

	public static EdgeRunnerLordGymLevelPlayResultNotify Create()
	{
		return new EdgeRunnerLordGymLevelPlayResultNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerLordGymLevelPlayResultNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerLordGymLevelPlayResultNotify(EdgeRunnerLordGymLevelPlayResultNotify other)
		: this()
	{
		isSuccess_ = other.isSuccess_;
		isNewRecord_ = other.isNewRecord_;
		lordGymPassRecord_ = ((other.lordGymPassRecord_ != null) ? other.lordGymPassRecord_.Clone() : null);
		failLoadGymId_ = other.failLoadGymId_;
		itemDatas_ = other.itemDatas_.Clone();
		isPkgFull_ = other.isPkgFull_;
		passTime_ = other.passTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerLordGymLevelPlayResultNotify Clone()
	{
		return new EdgeRunnerLordGymLevelPlayResultNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EdgeRunnerLordGymLevelPlayResultNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EdgeRunnerLordGymLevelPlayResultNotify other)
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
		if (IsNewRecord != other.IsNewRecord)
		{
			return false;
		}
		if (!object.Equals(LordGymPassRecord, other.LordGymPassRecord))
		{
			return false;
		}
		if (FailLoadGymId != other.FailLoadGymId)
		{
			return false;
		}
		if (!itemDatas_.Equals(other.itemDatas_))
		{
			return false;
		}
		if (IsPkgFull != other.IsPkgFull)
		{
			return false;
		}
		if (PassTime != other.PassTime)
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
		if (IsNewRecord)
		{
			num ^= IsNewRecord.GetHashCode();
		}
		if (lordGymPassRecord_ != null)
		{
			num ^= LordGymPassRecord.GetHashCode();
		}
		if (FailLoadGymId != 0)
		{
			num ^= FailLoadGymId.GetHashCode();
		}
		num ^= ((object)itemDatas_).GetHashCode();
		if (IsPkgFull)
		{
			num ^= IsPkgFull.GetHashCode();
		}
		if (PassTime != 0)
		{
			num ^= PassTime.GetHashCode();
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
		itemDatas_.WriteTo(ref output, _repeated_itemDatas_codec);
		if (lordGymPassRecord_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)LordGymPassRecord);
		}
		if (IsPkgFull)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsPkgFull);
		}
		if (PassTime != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(PassTime);
		}
		if (IsSuccess)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(IsSuccess);
		}
		if (IsNewRecord)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(IsNewRecord);
		}
		if (FailLoadGymId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(FailLoadGymId);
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
		if (IsNewRecord)
		{
			num += 2;
		}
		if (lordGymPassRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LordGymPassRecord);
		}
		if (FailLoadGymId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FailLoadGymId);
		}
		num += itemDatas_.CalculateSize(_repeated_itemDatas_codec);
		if (IsPkgFull)
		{
			num += 2;
		}
		if (PassTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EdgeRunnerLordGymLevelPlayResultNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IsSuccess)
		{
			IsSuccess = other.IsSuccess;
		}
		if (other.IsNewRecord)
		{
			IsNewRecord = other.IsNewRecord;
		}
		if (other.lordGymPassRecord_ != null)
		{
			if (lordGymPassRecord_ == null)
			{
				LordGymPassRecord = new EdgeRunnerLordGymPassRecord();
			}
			LordGymPassRecord.MergeFrom(other.LordGymPassRecord);
		}
		if (other.FailLoadGymId != 0)
		{
			FailLoadGymId = other.FailLoadGymId;
		}
		itemDatas_.Add((IEnumerable<ItemData>)other.itemDatas_);
		if (other.IsPkgFull)
		{
			IsPkgFull = other.IsPkgFull;
		}
		if (other.PassTime != 0)
		{
			PassTime = other.PassTime;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 18u:
				itemDatas_.AddEntriesFrom(ref input, _repeated_itemDatas_codec);
				break;
			case 26u:
				if (lordGymPassRecord_ == null)
				{
					LordGymPassRecord = new EdgeRunnerLordGymPassRecord();
				}
				input.ReadMessage((IMessage)(object)LordGymPassRecord);
				break;
			case 32u:
				IsPkgFull = input.ReadBool();
				break;
			case 64u:
				PassTime = input.ReadInt32();
				break;
			case 96u:
				IsSuccess = input.ReadBool();
				break;
			case 104u:
				IsNewRecord = input.ReadBool();
				break;
			case 112u:
				FailLoadGymId = input.ReadInt32();
				break;
			}
		}
	}
}

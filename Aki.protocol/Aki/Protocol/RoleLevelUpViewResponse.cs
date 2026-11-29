using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleLevelUpViewResponse)]
public sealed class RoleLevelUpViewResponse : IMessage<RoleLevelUpViewResponse>, IMessage, IEquatable<RoleLevelUpViewResponse>, IDeepCloneable<RoleLevelUpViewResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 6;

	private ErrorCode code_;

	public const int LevelFieldNumber = 14;

	private int level_;

	public const int LevelExpInfoFieldNumber = 3;

	private static readonly FieldCodec<ArrayIntInt> _repeated_levelExpInfo_codec = FieldCodec.ForMessage<ArrayIntInt>(26u, ArrayIntInt.Parser);

	private readonly RepeatedField<ArrayIntInt> levelExpInfo_ = new RepeatedField<ArrayIntInt>();

	public const int ExpFieldNumber = 15;

	private int exp_;

	public const int AddExpFieldNumber = 2;

	private int addExp_;

	public const int FinalPropFieldNumber = 9;

	private static readonly FieldCodec<ArrayIntDouble> _repeated_finalProp_codec = FieldCodec.ForMessage<ArrayIntDouble>(74u, ArrayIntDouble.Parser);

	private readonly RepeatedField<ArrayIntDouble> finalProp_ = new RepeatedField<ArrayIntDouble>();

	public const int CostListFieldNumber = 8;

	private static readonly FieldCodec<ArrayIntInt> _repeated_costList_codec = FieldCodec.ForMessage<ArrayIntInt>(66u, ArrayIntInt.Parser);

	private readonly RepeatedField<ArrayIntInt> costList_ = new RepeatedField<ArrayIntInt>();

	public const int OverflowListFieldNumber = 10;

	private static readonly FieldCodec<ArrayIntInt> _repeated_overflowList_codec = FieldCodec.ForMessage<ArrayIntInt>(82u, ArrayIntInt.Parser);

	private readonly RepeatedField<ArrayIntInt> overflowList_ = new RepeatedField<ArrayIntInt>();

	public const int ItemListFieldNumber = 13;

	private static readonly FieldCodec<ArrayIntInt> _repeated_itemList_codec = FieldCodec.ForMessage<ArrayIntInt>(106u, ArrayIntInt.Parser);

	private readonly RepeatedField<ArrayIntInt> itemList_ = new RepeatedField<ArrayIntInt>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArrayIntInt> LevelExpInfo => levelExpInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Exp
	{
		get
		{
			return exp_;
		}
		set
		{
			exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AddExp
	{
		get
		{
			return addExp_;
		}
		set
		{
			addExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArrayIntDouble> FinalProp => finalProp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArrayIntInt> CostList => costList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArrayIntInt> OverflowList => overflowList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArrayIntInt> ItemList => itemList_;

	public static RoleLevelUpViewResponse Create()
	{
		return new RoleLevelUpViewResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleLevelUpViewResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleLevelUpViewResponse(RoleLevelUpViewResponse other)
		: this()
	{
		code_ = other.code_;
		level_ = other.level_;
		levelExpInfo_ = other.levelExpInfo_.Clone();
		exp_ = other.exp_;
		addExp_ = other.addExp_;
		finalProp_ = other.finalProp_.Clone();
		costList_ = other.costList_.Clone();
		overflowList_ = other.overflowList_.Clone();
		itemList_ = other.itemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleLevelUpViewResponse Clone()
	{
		return new RoleLevelUpViewResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleLevelUpViewResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleLevelUpViewResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (!levelExpInfo_.Equals(other.levelExpInfo_))
		{
			return false;
		}
		if (Exp != other.Exp)
		{
			return false;
		}
		if (AddExp != other.AddExp)
		{
			return false;
		}
		if (!finalProp_.Equals(other.finalProp_))
		{
			return false;
		}
		if (!costList_.Equals(other.costList_))
		{
			return false;
		}
		if (!overflowList_.Equals(other.overflowList_))
		{
			return false;
		}
		if (!itemList_.Equals(other.itemList_))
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= ((object)levelExpInfo_).GetHashCode();
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (AddExp != 0)
		{
			num ^= AddExp.GetHashCode();
		}
		num ^= ((object)finalProp_).GetHashCode();
		num ^= ((object)costList_).GetHashCode();
		num ^= ((object)overflowList_).GetHashCode();
		num ^= ((object)itemList_).GetHashCode();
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
		if (AddExp != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(AddExp);
		}
		levelExpInfo_.WriteTo(ref output, _repeated_levelExpInfo_codec);
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)Code);
		}
		costList_.WriteTo(ref output, _repeated_costList_codec);
		finalProp_.WriteTo(ref output, _repeated_finalProp_codec);
		overflowList_.WriteTo(ref output, _repeated_overflowList_codec);
		itemList_.WriteTo(ref output, _repeated_itemList_codec);
		if (Level != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(Exp);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += levelExpInfo_.CalculateSize(_repeated_levelExpInfo_codec);
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (AddExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddExp);
		}
		num += finalProp_.CalculateSize(_repeated_finalProp_codec);
		num += costList_.CalculateSize(_repeated_costList_codec);
		num += overflowList_.CalculateSize(_repeated_overflowList_codec);
		num += itemList_.CalculateSize(_repeated_itemList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleLevelUpViewResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			levelExpInfo_.Add((IEnumerable<ArrayIntInt>)other.levelExpInfo_);
			if (other.Exp != 0)
			{
				Exp = other.Exp;
			}
			if (other.AddExp != 0)
			{
				AddExp = other.AddExp;
			}
			finalProp_.Add((IEnumerable<ArrayIntDouble>)other.finalProp_);
			costList_.Add((IEnumerable<ArrayIntInt>)other.costList_);
			overflowList_.Add((IEnumerable<ArrayIntInt>)other.overflowList_);
			itemList_.Add((IEnumerable<ArrayIntInt>)other.itemList_);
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
				AddExp = input.ReadInt32();
				break;
			case 26u:
				levelExpInfo_.AddEntriesFrom(ref input, _repeated_levelExpInfo_codec);
				break;
			case 48u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 66u:
				costList_.AddEntriesFrom(ref input, _repeated_costList_codec);
				break;
			case 74u:
				finalProp_.AddEntriesFrom(ref input, _repeated_finalProp_codec);
				break;
			case 82u:
				overflowList_.AddEntriesFrom(ref input, _repeated_overflowList_codec);
				break;
			case 106u:
				itemList_.AddEntriesFrom(ref input, _repeated_itemList_codec);
				break;
			case 112u:
				Level = input.ReadInt32();
				break;
			case 120u:
				Exp = input.ReadInt32();
				break;
			}
		}
	}
}

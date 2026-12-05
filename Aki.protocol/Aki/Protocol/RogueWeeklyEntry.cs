using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueWeeklyEntry : IMessage<RogueWeeklyEntry>, IMessage, IEquatable<RogueWeeklyEntry>, IDeepCloneable<RogueWeeklyEntry>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		RogueWeeklyBuff = 4,
		RogueWeeklyGoods = 5
	}

	private static readonly MessageParser<RogueWeeklyEntry> _parser = new MessageParser<RogueWeeklyEntry>((Func<RogueWeeklyEntry>)(() => new RogueWeeklyEntry()));

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int index_;

	public const int TypeFieldNumber = 2;

	private RogueWeeklyEntryType type_;

	public const int ConfigIdFieldNumber = 3;

	private int configId_;

	public const int RogueWeeklyBuffFieldNumber = 4;

	public const int RogueWeeklyGoodsFieldNumber = 5;

	public const int IsRecommendFieldNumber = 100;

	private bool isRecommend_;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RogueWeeklyEntry> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyEntryType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyBuff RogueWeeklyBuff
	{
		get
		{
			if (dataCase_ != DataOneofCase.RogueWeeklyBuff)
			{
				return null;
			}
			return (RogueWeeklyBuff)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RogueWeeklyBuff : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyGoods RogueWeeklyGoods
	{
		get
		{
			if (dataCase_ != DataOneofCase.RogueWeeklyGoods)
			{
				return null;
			}
			return (RogueWeeklyGoods)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RogueWeeklyGoods : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsRecommend
	{
		get
		{
			return isRecommend_;
		}
		set
		{
			isRecommend_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static RogueWeeklyEntry Create()
	{
		return new RogueWeeklyEntry();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyEntry()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyEntry(RogueWeeklyEntry other)
		: this()
	{
		index_ = other.index_;
		type_ = other.type_;
		configId_ = other.configId_;
		isRecommend_ = other.isRecommend_;
		switch (other.DataCase)
		{
		case DataOneofCase.RogueWeeklyBuff:
			RogueWeeklyBuff = other.RogueWeeklyBuff.Clone();
			break;
		case DataOneofCase.RogueWeeklyGoods:
			RogueWeeklyGoods = other.RogueWeeklyGoods.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyEntry Clone()
	{
		return new RogueWeeklyEntry(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueWeeklyEntry);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueWeeklyEntry other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (!object.Equals(RogueWeeklyBuff, other.RogueWeeklyBuff))
		{
			return false;
		}
		if (!object.Equals(RogueWeeklyGoods, other.RogueWeeklyGoods))
		{
			return false;
		}
		if (IsRecommend != other.IsRecommend)
		{
			return false;
		}
		if (DataCase != other.DataCase)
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
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (Type != RogueWeeklyEntryType.Unknow)
		{
			num ^= Type.GetHashCode();
		}
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RogueWeeklyBuff)
		{
			num ^= RogueWeeklyBuff.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RogueWeeklyGoods)
		{
			num ^= RogueWeeklyGoods.GetHashCode();
		}
		if (IsRecommend)
		{
			num ^= IsRecommend.GetHashCode();
		}
		num ^= (int)dataCase_;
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
		if (Index != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Index);
		}
		if (Type != RogueWeeklyEntryType.Unknow)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
		}
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ConfigId);
		}
		if (dataCase_ == DataOneofCase.RogueWeeklyBuff)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)RogueWeeklyBuff);
		}
		if (dataCase_ == DataOneofCase.RogueWeeklyGoods)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)RogueWeeklyGoods);
		}
		if (IsRecommend)
		{
			output.WriteRawTag((byte)160, (byte)6);
			output.WriteBool(IsRecommend);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (Type != RogueWeeklyEntryType.Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (dataCase_ == DataOneofCase.RogueWeeklyBuff)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueWeeklyBuff);
		}
		if (dataCase_ == DataOneofCase.RogueWeeklyGoods)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueWeeklyGoods);
		}
		if (IsRecommend)
		{
			num += 3;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueWeeklyEntry other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Index != 0)
		{
			Index = other.Index;
		}
		if (other.Type != RogueWeeklyEntryType.Unknow)
		{
			Type = other.Type;
		}
		if (other.ConfigId != 0)
		{
			ConfigId = other.ConfigId;
		}
		if (other.IsRecommend)
		{
			IsRecommend = other.IsRecommend;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.RogueWeeklyBuff:
			if (RogueWeeklyBuff == null)
			{
				RogueWeeklyBuff = new RogueWeeklyBuff();
			}
			RogueWeeklyBuff.MergeFrom(other.RogueWeeklyBuff);
			break;
		case DataOneofCase.RogueWeeklyGoods:
			if (RogueWeeklyGoods == null)
			{
				RogueWeeklyGoods = new RogueWeeklyGoods();
			}
			RogueWeeklyGoods.MergeFrom(other.RogueWeeklyGoods);
			break;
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
			case 8u:
				Index = input.ReadInt32();
				break;
			case 16u:
				Type = (RogueWeeklyEntryType)input.ReadEnum();
				break;
			case 24u:
				ConfigId = input.ReadInt32();
				break;
			case 34u:
			{
				RogueWeeklyBuff rogueWeeklyBuff = new RogueWeeklyBuff();
				if (dataCase_ == DataOneofCase.RogueWeeklyBuff)
				{
					rogueWeeklyBuff.MergeFrom(RogueWeeklyBuff);
				}
				input.ReadMessage((IMessage)(object)rogueWeeklyBuff);
				RogueWeeklyBuff = rogueWeeklyBuff;
				break;
			}
			case 42u:
			{
				RogueWeeklyGoods rogueWeeklyGoods = new RogueWeeklyGoods();
				if (dataCase_ == DataOneofCase.RogueWeeklyGoods)
				{
					rogueWeeklyGoods.MergeFrom(RogueWeeklyGoods);
				}
				input.ReadMessage((IMessage)(object)rogueWeeklyGoods);
				RogueWeeklyGoods = rogueWeeklyGoods;
				break;
			}
			case 800u:
				IsRecommend = input.ReadBool();
				break;
			}
		}
	}
}

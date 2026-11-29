using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueViewUnit : IMessage<RogueViewUnit>, IMessage, IEquatable<RogueViewUnit>, IDeepCloneable<RogueViewUnit>, IBufferMessage
{
	public enum DataOneofCase
	{
		None,
		RoguelikeEventGainNotify,
		ItemObtainNotify
	}

	private static readonly MessageParser<RogueViewUnit> _parser = new MessageParser<RogueViewUnit>((Func<RogueViewUnit>)(() => new RogueViewUnit()));

	private UnknownFieldSet _unknownFields;

	public const int RoguelikeEventGainNotifyFieldNumber = 1;

	public const int ItemObtainNotifyFieldNumber = 2;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RogueViewUnit> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeEventGainNotify RoguelikeEventGainNotify
	{
		get
		{
			if (dataCase_ != DataOneofCase.RoguelikeEventGainNotify)
			{
				return null;
			}
			return (RoguelikeEventGainNotify)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RoguelikeEventGainNotify : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemObtainNotify ItemObtainNotify
	{
		get
		{
			if (dataCase_ != DataOneofCase.ItemObtainNotify)
			{
				return null;
			}
			return (ItemObtainNotify)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ItemObtainNotify : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static RogueViewUnit Create()
	{
		return new RogueViewUnit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueViewUnit()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueViewUnit(RogueViewUnit other)
		: this()
	{
		switch (other.DataCase)
		{
		case DataOneofCase.RoguelikeEventGainNotify:
			RoguelikeEventGainNotify = other.RoguelikeEventGainNotify.Clone();
			break;
		case DataOneofCase.ItemObtainNotify:
			ItemObtainNotify = other.ItemObtainNotify.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueViewUnit Clone()
	{
		return new RogueViewUnit(this);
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
		return Equals(other as RogueViewUnit);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueViewUnit other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RoguelikeEventGainNotify, other.RoguelikeEventGainNotify))
		{
			return false;
		}
		if (!object.Equals(ItemObtainNotify, other.ItemObtainNotify))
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
		if (dataCase_ == DataOneofCase.RoguelikeEventGainNotify)
		{
			num ^= RoguelikeEventGainNotify.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ItemObtainNotify)
		{
			num ^= ItemObtainNotify.GetHashCode();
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
		if (dataCase_ == DataOneofCase.RoguelikeEventGainNotify)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)RoguelikeEventGainNotify);
		}
		if (dataCase_ == DataOneofCase.ItemObtainNotify)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)ItemObtainNotify);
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
		if (dataCase_ == DataOneofCase.RoguelikeEventGainNotify)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoguelikeEventGainNotify);
		}
		if (dataCase_ == DataOneofCase.ItemObtainNotify)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ItemObtainNotify);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueViewUnit other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.RoguelikeEventGainNotify:
			if (RoguelikeEventGainNotify == null)
			{
				RoguelikeEventGainNotify = new RoguelikeEventGainNotify();
			}
			RoguelikeEventGainNotify.MergeFrom(other.RoguelikeEventGainNotify);
			break;
		case DataOneofCase.ItemObtainNotify:
			if (ItemObtainNotify == null)
			{
				ItemObtainNotify = new ItemObtainNotify();
			}
			ItemObtainNotify.MergeFrom(other.ItemObtainNotify);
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
			case 10u:
			{
				RoguelikeEventGainNotify roguelikeEventGainNotify = new RoguelikeEventGainNotify();
				if (dataCase_ == DataOneofCase.RoguelikeEventGainNotify)
				{
					roguelikeEventGainNotify.MergeFrom(RoguelikeEventGainNotify);
				}
				input.ReadMessage((IMessage)(object)roguelikeEventGainNotify);
				RoguelikeEventGainNotify = roguelikeEventGainNotify;
				break;
			}
			case 18u:
			{
				ItemObtainNotify itemObtainNotify = new ItemObtainNotify();
				if (dataCase_ == DataOneofCase.ItemObtainNotify)
				{
					itemObtainNotify.MergeFrom(ItemObtainNotify);
				}
				input.ReadMessage((IMessage)(object)itemObtainNotify);
				ItemObtainNotify = itemObtainNotify;
				break;
			}
			}
		}
	}
}

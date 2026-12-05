using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AddTreasureBoxSlotResponse)]
public sealed class AddTreasureBoxSlotResponse : IMessage<AddTreasureBoxSlotResponse>, IMessage, IEquatable<AddTreasureBoxSlotResponse>, IDeepCloneable<AddTreasureBoxSlotResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 5;

	private ErrorCode code_;

	public const int TreasureBoxSlotInfoFieldNumber = 12;

	private TreasureBoxSlotInfo treasureBoxSlotInfo_;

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
	public TreasureBoxSlotInfo TreasureBoxSlotInfo
	{
		get
		{
			return treasureBoxSlotInfo_;
		}
		set
		{
			treasureBoxSlotInfo_ = value;
		}
	}

	public static AddTreasureBoxSlotResponse Create()
	{
		return new AddTreasureBoxSlotResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddTreasureBoxSlotResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddTreasureBoxSlotResponse(AddTreasureBoxSlotResponse other)
		: this()
	{
		code_ = other.code_;
		treasureBoxSlotInfo_ = ((other.treasureBoxSlotInfo_ != null) ? other.treasureBoxSlotInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddTreasureBoxSlotResponse Clone()
	{
		return new AddTreasureBoxSlotResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AddTreasureBoxSlotResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AddTreasureBoxSlotResponse other)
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
		if (!object.Equals(TreasureBoxSlotInfo, other.TreasureBoxSlotInfo))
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
		if (treasureBoxSlotInfo_ != null)
		{
			num ^= TreasureBoxSlotInfo.GetHashCode();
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
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)Code);
		}
		if (treasureBoxSlotInfo_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)TreasureBoxSlotInfo);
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
		if (treasureBoxSlotInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TreasureBoxSlotInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AddTreasureBoxSlotResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Code != ErrorCode.Success)
		{
			Code = other.Code;
		}
		if (other.treasureBoxSlotInfo_ != null)
		{
			if (treasureBoxSlotInfo_ == null)
			{
				TreasureBoxSlotInfo = new TreasureBoxSlotInfo();
			}
			TreasureBoxSlotInfo.MergeFrom(other.TreasureBoxSlotInfo);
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
			case 40u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 98u:
				if (treasureBoxSlotInfo_ == null)
				{
					TreasureBoxSlotInfo = new TreasureBoxSlotInfo();
				}
				input.ReadMessage((IMessage)(object)TreasureBoxSlotInfo);
				break;
			}
		}
	}
}

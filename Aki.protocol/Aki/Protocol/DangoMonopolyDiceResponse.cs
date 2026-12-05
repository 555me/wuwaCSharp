using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DangoMonopolyDiceResponse)]
public sealed class DangoMonopolyDiceResponse : IMessage<DangoMonopolyDiceResponse>, IMessage, IEquatable<DangoMonopolyDiceResponse>, IDeepCloneable<DangoMonopolyDiceResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 3;

	private ErrorCode errorCode_;

	public const int DiceNumFieldNumber = 1;

	private int diceNum_;

	public const int PropertyDataFieldNumber = 7;

	private DangoMonopolyPropertyData propertyData_;

	public const int PropertyIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_propertyIds_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> propertyIds_ = new RepeatedField<int>();

	public const int MoveGridNumFieldNumber = 8;

	private int moveGridNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DiceNum
	{
		get
		{
			return diceNum_;
		}
		set
		{
			diceNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyPropertyData PropertyData
	{
		get
		{
			return propertyData_;
		}
		set
		{
			propertyData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PropertyIds => propertyIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MoveGridNum
	{
		get
		{
			return moveGridNum_;
		}
		set
		{
			moveGridNum_ = value;
		}
	}

	public static DangoMonopolyDiceResponse Create()
	{
		return new DangoMonopolyDiceResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyDiceResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyDiceResponse(DangoMonopolyDiceResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		diceNum_ = other.diceNum_;
		propertyData_ = ((other.propertyData_ != null) ? other.propertyData_.Clone() : null);
		propertyIds_ = other.propertyIds_.Clone();
		moveGridNum_ = other.moveGridNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyDiceResponse Clone()
	{
		return new DangoMonopolyDiceResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoMonopolyDiceResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoMonopolyDiceResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (DiceNum != other.DiceNum)
		{
			return false;
		}
		if (!object.Equals(PropertyData, other.PropertyData))
		{
			return false;
		}
		if (!propertyIds_.Equals(other.propertyIds_))
		{
			return false;
		}
		if (MoveGridNum != other.MoveGridNum)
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (DiceNum != 0)
		{
			num ^= DiceNum.GetHashCode();
		}
		if (propertyData_ != null)
		{
			num ^= PropertyData.GetHashCode();
		}
		num ^= ((object)propertyIds_).GetHashCode();
		if (MoveGridNum != 0)
		{
			num ^= MoveGridNum.GetHashCode();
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
		if (DiceNum != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(DiceNum);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ErrorCode);
		}
		if (propertyData_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)PropertyData);
		}
		if (MoveGridNum != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(MoveGridNum);
		}
		propertyIds_.WriteTo(ref output, _repeated_propertyIds_codec);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (DiceNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiceNum);
		}
		if (propertyData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PropertyData);
		}
		num += propertyIds_.CalculateSize(_repeated_propertyIds_codec);
		if (MoveGridNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoveGridNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoMonopolyDiceResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.DiceNum != 0)
		{
			DiceNum = other.DiceNum;
		}
		if (other.propertyData_ != null)
		{
			if (propertyData_ == null)
			{
				PropertyData = new DangoMonopolyPropertyData();
			}
			PropertyData.MergeFrom(other.PropertyData);
		}
		propertyIds_.Add((IEnumerable<int>)other.propertyIds_);
		if (other.MoveGridNum != 0)
		{
			MoveGridNum = other.MoveGridNum;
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
				DiceNum = input.ReadInt32();
				break;
			case 24u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 58u:
				if (propertyData_ == null)
				{
					PropertyData = new DangoMonopolyPropertyData();
				}
				input.ReadMessage((IMessage)(object)PropertyData);
				break;
			case 64u:
				MoveGridNum = input.ReadInt32();
				break;
			case 104u:
			case 106u:
				propertyIds_.AddEntriesFrom(ref input, _repeated_propertyIds_codec);
				break;
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoverRogueRefreshGainResponse)]
public sealed class RoverRogueRefreshGainResponse : IMessage<RoverRogueRefreshGainResponse>, IMessage, IEquatable<RoverRogueRefreshGainResponse>, IDeepCloneable<RoverRogueRefreshGainResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 6;

	private ErrorCode errorCode_;

	public const int ChooseDataFieldNumber = 15;

	private RoverRogueChooseData chooseData_;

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
	public RoverRogueChooseData ChooseData
	{
		get
		{
			return chooseData_;
		}
		set
		{
			chooseData_ = value;
		}
	}

	public static RoverRogueRefreshGainResponse Create()
	{
		return new RoverRogueRefreshGainResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueRefreshGainResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueRefreshGainResponse(RoverRogueRefreshGainResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		chooseData_ = ((other.chooseData_ != null) ? other.chooseData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueRefreshGainResponse Clone()
	{
		return new RoverRogueRefreshGainResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueRefreshGainResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueRefreshGainResponse other)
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
		if (!object.Equals(ChooseData, other.ChooseData))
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
		if (chooseData_ != null)
		{
			num ^= ChooseData.GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)ErrorCode);
		}
		if (chooseData_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)ChooseData);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (chooseData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChooseData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueRefreshGainResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.chooseData_ != null)
		{
			if (chooseData_ == null)
			{
				ChooseData = new RoverRogueChooseData();
			}
			ChooseData.MergeFrom(other.ChooseData);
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
			case 48u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 122u:
				if (chooseData_ == null)
				{
					ChooseData = new RoverRogueChooseData();
				}
				input.ReadMessage((IMessage)(object)ChooseData);
				break;
			}
		}
	}
}

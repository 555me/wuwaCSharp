using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GiantDeliveryItemResponse)]
public sealed class GiantDeliveryItemResponse : IMessage<GiantDeliveryItemResponse>, IMessage, IEquatable<GiantDeliveryItemResponse>, IDeepCloneable<GiantDeliveryItemResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 7;

	private ErrorCode errorCode_;

	public const int GiantEcoInfoFieldNumber = 14;

	private GiantEcoInfoPb giantEcoInfo_;

	public const int TopQualityFieldNumber = 10;

	private int topQuality_;

	public const int HasRewardFieldNumber = 3;

	private bool hasReward_;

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
	public GiantEcoInfoPb GiantEcoInfo
	{
		get
		{
			return giantEcoInfo_;
		}
		set
		{
			giantEcoInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TopQuality
	{
		get
		{
			return topQuality_;
		}
		set
		{
			topQuality_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasReward
	{
		get
		{
			return hasReward_;
		}
		set
		{
			hasReward_ = value;
		}
	}

	public static GiantDeliveryItemResponse Create()
	{
		return new GiantDeliveryItemResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantDeliveryItemResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantDeliveryItemResponse(GiantDeliveryItemResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		giantEcoInfo_ = ((other.giantEcoInfo_ != null) ? other.giantEcoInfo_.Clone() : null);
		topQuality_ = other.topQuality_;
		hasReward_ = other.hasReward_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantDeliveryItemResponse Clone()
	{
		return new GiantDeliveryItemResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GiantDeliveryItemResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GiantDeliveryItemResponse other)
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
		if (!object.Equals(GiantEcoInfo, other.GiantEcoInfo))
		{
			return false;
		}
		if (TopQuality != other.TopQuality)
		{
			return false;
		}
		if (HasReward != other.HasReward)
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
		if (giantEcoInfo_ != null)
		{
			num ^= GiantEcoInfo.GetHashCode();
		}
		if (TopQuality != 0)
		{
			num ^= TopQuality.GetHashCode();
		}
		if (HasReward)
		{
			num ^= HasReward.GetHashCode();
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
		if (HasReward)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(HasReward);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)ErrorCode);
		}
		if (TopQuality != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(TopQuality);
		}
		if (giantEcoInfo_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)GiantEcoInfo);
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
		if (giantEcoInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GiantEcoInfo);
		}
		if (TopQuality != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TopQuality);
		}
		if (HasReward)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GiantDeliveryItemResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.giantEcoInfo_ != null)
		{
			if (giantEcoInfo_ == null)
			{
				GiantEcoInfo = new GiantEcoInfoPb();
			}
			GiantEcoInfo.MergeFrom(other.GiantEcoInfo);
		}
		if (other.TopQuality != 0)
		{
			TopQuality = other.TopQuality;
		}
		if (other.HasReward)
		{
			HasReward = other.HasReward;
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
			case 24u:
				HasReward = input.ReadBool();
				break;
			case 56u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 80u:
				TopQuality = input.ReadInt32();
				break;
			case 114u:
				if (giantEcoInfo_ == null)
				{
					GiantEcoInfo = new GiantEcoInfoPb();
				}
				input.ReadMessage((IMessage)(object)GiantEcoInfo);
				break;
			}
		}
	}
}

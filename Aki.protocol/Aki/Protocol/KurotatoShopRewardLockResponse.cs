using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KurotatoShopRewardLockResponse)]
public sealed class KurotatoShopRewardLockResponse : IMessage<KurotatoShopRewardLockResponse>, IMessage, IEquatable<KurotatoShopRewardLockResponse>, IDeepCloneable<KurotatoShopRewardLockResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 13;

	private ErrorCode errorCode_;

	public const int PanelPbDataFieldNumber = 12;

	private KurotatoShopPanelPbData panelPbData_;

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
	public KurotatoShopPanelPbData PanelPbData
	{
		get
		{
			return panelPbData_;
		}
		set
		{
			panelPbData_ = value;
		}
	}

	public static KurotatoShopRewardLockResponse Create()
	{
		return new KurotatoShopRewardLockResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoShopRewardLockResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoShopRewardLockResponse(KurotatoShopRewardLockResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		panelPbData_ = ((other.panelPbData_ != null) ? other.panelPbData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoShopRewardLockResponse Clone()
	{
		return new KurotatoShopRewardLockResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoShopRewardLockResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoShopRewardLockResponse other)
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
		if (!object.Equals(PanelPbData, other.PanelPbData))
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
		if (panelPbData_ != null)
		{
			num ^= PanelPbData.GetHashCode();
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
		if (panelPbData_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)PanelPbData);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)ErrorCode);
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
		if (panelPbData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PanelPbData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoShopRewardLockResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.panelPbData_ != null)
		{
			if (panelPbData_ == null)
			{
				PanelPbData = new KurotatoShopPanelPbData();
			}
			PanelPbData.MergeFrom(other.PanelPbData);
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
			case 98u:
				if (panelPbData_ == null)
				{
					PanelPbData = new KurotatoShopPanelPbData();
				}
				input.ReadMessage((IMessage)(object)PanelPbData);
				break;
			case 104u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}

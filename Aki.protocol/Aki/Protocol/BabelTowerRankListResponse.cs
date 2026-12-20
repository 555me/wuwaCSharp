using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BabelTowerRankListResponse)]
public sealed class BabelTowerRankListResponse : IMessage<BabelTowerRankListResponse>, IMessage, IEquatable<BabelTowerRankListResponse>, IDeepCloneable<BabelTowerRankListResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private ErrorCode errorCode_;

	public const int FriendPassDataFieldNumber = 2;

	private static readonly FieldCodec<PublicBabelTowerInfo> _repeated_friendPassData_codec = FieldCodec.ForMessage<PublicBabelTowerInfo>(18u, PublicBabelTowerInfo.Parser);

	private readonly RepeatedField<PublicBabelTowerInfo> friendPassData_ = new RepeatedField<PublicBabelTowerInfo>();

	public const int SelfPassDataFieldNumber = 13;

	private PublicBabelTowerInfo selfPassData_;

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
	public RepeatedField<PublicBabelTowerInfo> FriendPassData => friendPassData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicBabelTowerInfo SelfPassData
	{
		get
		{
			return selfPassData_;
		}
		set
		{
			selfPassData_ = value;
		}
	}

	public static BabelTowerRankListResponse Create()
	{
		return new BabelTowerRankListResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelTowerRankListResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelTowerRankListResponse(BabelTowerRankListResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		friendPassData_ = other.friendPassData_.Clone();
		selfPassData_ = ((other.selfPassData_ != null) ? other.selfPassData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelTowerRankListResponse Clone()
	{
		return new BabelTowerRankListResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BabelTowerRankListResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BabelTowerRankListResponse other)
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
		if (!friendPassData_.Equals(other.friendPassData_))
		{
			return false;
		}
		if (!object.Equals(SelfPassData, other.SelfPassData))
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
		num ^= ((object)friendPassData_).GetHashCode();
		if (selfPassData_ != null)
		{
			num ^= SelfPassData.GetHashCode();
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
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)ErrorCode);
		}
		friendPassData_.WriteTo(ref output, _repeated_friendPassData_codec);
		if (selfPassData_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)SelfPassData);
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
		num += friendPassData_.CalculateSize(_repeated_friendPassData_codec);
		if (selfPassData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SelfPassData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BabelTowerRankListResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		friendPassData_.Add((IEnumerable<PublicBabelTowerInfo>)other.friendPassData_);
		if (other.selfPassData_ != null)
		{
			if (selfPassData_ == null)
			{
				SelfPassData = new PublicBabelTowerInfo();
			}
			SelfPassData.MergeFrom(other.SelfPassData);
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
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 18u:
				friendPassData_.AddEntriesFrom(ref input, _repeated_friendPassData_codec);
				break;
			case 106u:
				if (selfPassData_ == null)
				{
					SelfPassData = new PublicBabelTowerInfo();
				}
				input.ReadMessage((IMessage)(object)SelfPassData);
				break;
			}
		}
	}
}

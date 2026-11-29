using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PinballFriendRankResponse)]
public sealed class PinballFriendRankResponse : IMessage<PinballFriendRankResponse>, IMessage, IEquatable<PinballFriendRankResponse>, IDeepCloneable<PinballFriendRankResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 12;

	private ErrorCode errorCode_;

	public const int RankDataFieldNumber = 10;

	private static readonly FieldCodec<PinballRankData> _repeated_rankData_codec = FieldCodec.ForMessage<PinballRankData>(82u, PinballRankData.Parser);

	private readonly RepeatedField<PinballRankData> rankData_ = new RepeatedField<PinballRankData>();

	public const int PlayerSelfFieldNumber = 13;

	private PinballRankData playerSelf_;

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
	public RepeatedField<PinballRankData> RankData => rankData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballRankData PlayerSelf
	{
		get
		{
			return playerSelf_;
		}
		set
		{
			playerSelf_ = value;
		}
	}

	public static PinballFriendRankResponse Create()
	{
		return new PinballFriendRankResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballFriendRankResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballFriendRankResponse(PinballFriendRankResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		rankData_ = other.rankData_.Clone();
		playerSelf_ = ((other.playerSelf_ != null) ? other.playerSelf_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballFriendRankResponse Clone()
	{
		return new PinballFriendRankResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballFriendRankResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballFriendRankResponse other)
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
		if (!rankData_.Equals(other.rankData_))
		{
			return false;
		}
		if (!object.Equals(PlayerSelf, other.PlayerSelf))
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
		num ^= ((object)rankData_).GetHashCode();
		if (playerSelf_ != null)
		{
			num ^= PlayerSelf.GetHashCode();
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
		rankData_.WriteTo(ref output, _repeated_rankData_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)ErrorCode);
		}
		if (playerSelf_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)PlayerSelf);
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
		num += rankData_.CalculateSize(_repeated_rankData_codec);
		if (playerSelf_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayerSelf);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballFriendRankResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		rankData_.Add((IEnumerable<PinballRankData>)other.rankData_);
		if (other.playerSelf_ != null)
		{
			if (playerSelf_ == null)
			{
				PlayerSelf = new PinballRankData();
			}
			PlayerSelf.MergeFrom(other.PlayerSelf);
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
			case 82u:
				rankData_.AddEntriesFrom(ref input, _repeated_rankData_codec);
				break;
			case 96u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 106u:
				if (playerSelf_ == null)
				{
					PlayerSelf = new PinballRankData();
				}
				input.ReadMessage((IMessage)(object)PlayerSelf);
				break;
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TowerDefenceRandListResponse)]
public sealed class TowerDefenceRandListResponse : IMessage<TowerDefenceRandListResponse>, IMessage, IEquatable<TowerDefenceRandListResponse>, IDeepCloneable<TowerDefenceRandListResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 14;

	private ErrorCode errorCode_;

	public const int FriendPassDataFieldNumber = 12;

	private static readonly FieldCodec<OneTowerDefencePassInfo> _repeated_friendPassData_codec = FieldCodec.ForMessage<OneTowerDefencePassInfo>(98u, OneTowerDefencePassInfo.Parser);

	private readonly RepeatedField<OneTowerDefencePassInfo> friendPassData_ = new RepeatedField<OneTowerDefencePassInfo>();

	public const int SelfPassDataFieldNumber = 8;

	private static readonly FieldCodec<OneTowerDefencePassInfo> _repeated_selfPassData_codec = FieldCodec.ForMessage<OneTowerDefencePassInfo>(66u, OneTowerDefencePassInfo.Parser);

	private readonly RepeatedField<OneTowerDefencePassInfo> selfPassData_ = new RepeatedField<OneTowerDefencePassInfo>();

	public const int ShowNameFieldNumber = 15;

	private bool showName_;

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
	public RepeatedField<OneTowerDefencePassInfo> FriendPassData => friendPassData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OneTowerDefencePassInfo> SelfPassData => selfPassData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ShowName
	{
		get
		{
			return showName_;
		}
		set
		{
			showName_ = value;
		}
	}

	public static TowerDefenceRandListResponse Create()
	{
		return new TowerDefenceRandListResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceRandListResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceRandListResponse(TowerDefenceRandListResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		friendPassData_ = other.friendPassData_.Clone();
		selfPassData_ = other.selfPassData_.Clone();
		showName_ = other.showName_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceRandListResponse Clone()
	{
		return new TowerDefenceRandListResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerDefenceRandListResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerDefenceRandListResponse other)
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
		if (!selfPassData_.Equals(other.selfPassData_))
		{
			return false;
		}
		if (ShowName != other.ShowName)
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
		num ^= ((object)selfPassData_).GetHashCode();
		if (ShowName)
		{
			num ^= ShowName.GetHashCode();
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
		selfPassData_.WriteTo(ref output, _repeated_selfPassData_codec);
		friendPassData_.WriteTo(ref output, _repeated_friendPassData_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)ErrorCode);
		}
		if (ShowName)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(ShowName);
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
		num += selfPassData_.CalculateSize(_repeated_selfPassData_codec);
		if (ShowName)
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
	public void MergeFrom(TowerDefenceRandListResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			friendPassData_.Add((IEnumerable<OneTowerDefencePassInfo>)other.friendPassData_);
			selfPassData_.Add((IEnumerable<OneTowerDefencePassInfo>)other.selfPassData_);
			if (other.ShowName)
			{
				ShowName = other.ShowName;
			}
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
			case 66u:
				selfPassData_.AddEntriesFrom(ref input, _repeated_selfPassData_codec);
				break;
			case 98u:
				friendPassData_.AddEntriesFrom(ref input, _repeated_friendPassData_codec);
				break;
			case 112u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 120u:
				ShowName = input.ReadBool();
				break;
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DollSmallMapInfoResponse)]
public sealed class DollSmallMapInfoResponse : IMessage<DollSmallMapInfoResponse>, IMessage, IEquatable<DollSmallMapInfoResponse>, IDeepCloneable<DollSmallMapInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 15;

	private ErrorCode errorCode_;

	public const int SceneUnlimitedScoreInfosFieldNumber = 12;

	private static readonly FieldCodec<SceneUnlimitedScoreInfo> _repeated_sceneUnlimitedScoreInfos_codec = FieldCodec.ForMessage<SceneUnlimitedScoreInfo>(98u, SceneUnlimitedScoreInfo.Parser);

	private readonly RepeatedField<SceneUnlimitedScoreInfo> sceneUnlimitedScoreInfos_ = new RepeatedField<SceneUnlimitedScoreInfo>();

	public const int SceneDollDeliveryInfosFieldNumber = 8;

	private static readonly FieldCodec<SceneDollDeliveryInfo> _repeated_sceneDollDeliveryInfos_codec = FieldCodec.ForMessage<SceneDollDeliveryInfo>(66u, SceneDollDeliveryInfo.Parser);

	private readonly RepeatedField<SceneDollDeliveryInfo> sceneDollDeliveryInfos_ = new RepeatedField<SceneDollDeliveryInfo>();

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
	public RepeatedField<SceneUnlimitedScoreInfo> SceneUnlimitedScoreInfos => sceneUnlimitedScoreInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SceneDollDeliveryInfo> SceneDollDeliveryInfos => sceneDollDeliveryInfos_;

	public static DollSmallMapInfoResponse Create()
	{
		return new DollSmallMapInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollSmallMapInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollSmallMapInfoResponse(DollSmallMapInfoResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		sceneUnlimitedScoreInfos_ = other.sceneUnlimitedScoreInfos_.Clone();
		sceneDollDeliveryInfos_ = other.sceneDollDeliveryInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollSmallMapInfoResponse Clone()
	{
		return new DollSmallMapInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DollSmallMapInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DollSmallMapInfoResponse other)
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
		if (!sceneUnlimitedScoreInfos_.Equals(other.sceneUnlimitedScoreInfos_))
		{
			return false;
		}
		if (!sceneDollDeliveryInfos_.Equals(other.sceneDollDeliveryInfos_))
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
		num ^= ((object)sceneUnlimitedScoreInfos_).GetHashCode();
		num ^= ((object)sceneDollDeliveryInfos_).GetHashCode();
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
		sceneDollDeliveryInfos_.WriteTo(ref output, _repeated_sceneDollDeliveryInfos_codec);
		sceneUnlimitedScoreInfos_.WriteTo(ref output, _repeated_sceneUnlimitedScoreInfos_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)120);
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
		num += sceneUnlimitedScoreInfos_.CalculateSize(_repeated_sceneUnlimitedScoreInfos_codec);
		num += sceneDollDeliveryInfos_.CalculateSize(_repeated_sceneDollDeliveryInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DollSmallMapInfoResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			sceneUnlimitedScoreInfos_.Add((IEnumerable<SceneUnlimitedScoreInfo>)other.sceneUnlimitedScoreInfos_);
			sceneDollDeliveryInfos_.Add((IEnumerable<SceneDollDeliveryInfo>)other.sceneDollDeliveryInfos_);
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
				sceneDollDeliveryInfos_.AddEntriesFrom(ref input, _repeated_sceneDollDeliveryInfos_codec);
				break;
			case 98u:
				sceneUnlimitedScoreInfos_.AddEntriesFrom(ref input, _repeated_sceneUnlimitedScoreInfos_codec);
				break;
			case 120u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}

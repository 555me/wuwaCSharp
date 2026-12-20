using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomMusicInfoResponse)]
public sealed class PhantomMusicInfoResponse : IMessage<PhantomMusicInfoResponse>, IMessage, IEquatable<PhantomMusicInfoResponse>, IDeepCloneable<PhantomMusicInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurMusicIdFieldNumber = 11;

	private int curMusicId_;

	public const int ErrorCodeFieldNumber = 13;

	private ErrorCode errorCode_;

	public const int AlbumTimeInfosFieldNumber = 14;

	private static readonly FieldCodec<PhonographAlbumTimeInfo> _repeated_albumTimeInfos_codec = FieldCodec.ForMessage<PhonographAlbumTimeInfo>(114u, PhonographAlbumTimeInfo.Parser);

	private readonly RepeatedField<PhonographAlbumTimeInfo> albumTimeInfos_ = new RepeatedField<PhonographAlbumTimeInfo>();

	public const int CollectMusicIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_collectMusicIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> collectMusicIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurMusicId
	{
		get
		{
			return curMusicId_;
		}
		set
		{
			curMusicId_ = value;
		}
	}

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
	public RepeatedField<PhonographAlbumTimeInfo> AlbumTimeInfos => albumTimeInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CollectMusicIds => collectMusicIds_;

	public static PhantomMusicInfoResponse Create()
	{
		return new PhantomMusicInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomMusicInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomMusicInfoResponse(PhantomMusicInfoResponse other)
		: this()
	{
		curMusicId_ = other.curMusicId_;
		errorCode_ = other.errorCode_;
		albumTimeInfos_ = other.albumTimeInfos_.Clone();
		collectMusicIds_ = other.collectMusicIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomMusicInfoResponse Clone()
	{
		return new PhantomMusicInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomMusicInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomMusicInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurMusicId != other.CurMusicId)
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!albumTimeInfos_.Equals(other.albumTimeInfos_))
		{
			return false;
		}
		if (!collectMusicIds_.Equals(other.collectMusicIds_))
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
		if (CurMusicId != 0)
		{
			num ^= CurMusicId.GetHashCode();
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		num ^= ((object)albumTimeInfos_).GetHashCode();
		num ^= ((object)collectMusicIds_).GetHashCode();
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
		collectMusicIds_.WriteTo(ref output, _repeated_collectMusicIds_codec);
		if (CurMusicId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(CurMusicId);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)ErrorCode);
		}
		albumTimeInfos_.WriteTo(ref output, _repeated_albumTimeInfos_codec);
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
		if (CurMusicId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurMusicId);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		num += albumTimeInfos_.CalculateSize(_repeated_albumTimeInfos_codec);
		num += collectMusicIds_.CalculateSize(_repeated_collectMusicIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomMusicInfoResponse other)
	{
		if (other != null)
		{
			if (other.CurMusicId != 0)
			{
				CurMusicId = other.CurMusicId;
			}
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			albumTimeInfos_.Add((IEnumerable<PhonographAlbumTimeInfo>)other.albumTimeInfos_);
			collectMusicIds_.Add((IEnumerable<int>)other.collectMusicIds_);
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
			case 16u:
			case 18u:
				collectMusicIds_.AddEntriesFrom(ref input, _repeated_collectMusicIds_codec);
				break;
			case 88u:
				CurMusicId = input.ReadInt32();
				break;
			case 104u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 114u:
				albumTimeInfos_.AddEntriesFrom(ref input, _repeated_albumTimeInfos_codec);
				break;
			}
		}
	}
}

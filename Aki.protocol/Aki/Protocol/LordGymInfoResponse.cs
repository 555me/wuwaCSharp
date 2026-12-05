using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LordGymInfoResponse)]
public sealed class LordGymInfoResponse : IMessage<LordGymInfoResponse>, IMessage, IEquatable<LordGymInfoResponse>, IDeepCloneable<LordGymInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockLoadGymIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_unlockLoadGymIds_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> unlockLoadGymIds_ = new RepeatedField<int>();

	public const int ReadLoadGymIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_readLoadGymIds_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> readLoadGymIds_ = new RepeatedField<int>();

	public const int LordGymPassRecordsFieldNumber = 15;

	private static readonly FieldCodec<LordGymPassRecord> _repeated_lordGymPassRecords_codec = FieldCodec.ForMessage<LordGymPassRecord>(122u, LordGymPassRecord.Parser);

	private readonly RepeatedField<LordGymPassRecord> lordGymPassRecords_ = new RepeatedField<LordGymPassRecord>();

	public const int EntranceInfosFieldNumber = 5;

	private static readonly FieldCodec<LordGymEntranceInfo> _repeated_entranceInfos_codec = FieldCodec.ForMessage<LordGymEntranceInfo>(42u, LordGymEntranceInfo.Parser);

	private readonly RepeatedField<LordGymEntranceInfo> entranceInfos_ = new RepeatedField<LordGymEntranceInfo>();

	public const int LordGymGroupInfosFieldNumber = 12;

	private static readonly FieldCodec<LordGymGroupInfo> _repeated_lordGymGroupInfos_codec = FieldCodec.ForMessage<LordGymGroupInfo>(98u, LordGymGroupInfo.Parser);

	private readonly RepeatedField<LordGymGroupInfo> lordGymGroupInfos_ = new RepeatedField<LordGymGroupInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockLoadGymIds => unlockLoadGymIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ReadLoadGymIds => readLoadGymIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LordGymPassRecord> LordGymPassRecords => lordGymPassRecords_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LordGymEntranceInfo> EntranceInfos => entranceInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LordGymGroupInfo> LordGymGroupInfos => lordGymGroupInfos_;

	public static LordGymInfoResponse Create()
	{
		return new LordGymInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LordGymInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LordGymInfoResponse(LordGymInfoResponse other)
		: this()
	{
		unlockLoadGymIds_ = other.unlockLoadGymIds_.Clone();
		readLoadGymIds_ = other.readLoadGymIds_.Clone();
		lordGymPassRecords_ = other.lordGymPassRecords_.Clone();
		entranceInfos_ = other.entranceInfos_.Clone();
		lordGymGroupInfos_ = other.lordGymGroupInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LordGymInfoResponse Clone()
	{
		return new LordGymInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LordGymInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LordGymInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!unlockLoadGymIds_.Equals(other.unlockLoadGymIds_))
		{
			return false;
		}
		if (!readLoadGymIds_.Equals(other.readLoadGymIds_))
		{
			return false;
		}
		if (!lordGymPassRecords_.Equals(other.lordGymPassRecords_))
		{
			return false;
		}
		if (!entranceInfos_.Equals(other.entranceInfos_))
		{
			return false;
		}
		if (!lordGymGroupInfos_.Equals(other.lordGymGroupInfos_))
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
		num ^= ((object)unlockLoadGymIds_).GetHashCode();
		num ^= ((object)readLoadGymIds_).GetHashCode();
		num ^= ((object)lordGymPassRecords_).GetHashCode();
		num ^= ((object)entranceInfos_).GetHashCode();
		num ^= ((object)lordGymGroupInfos_).GetHashCode();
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
		entranceInfos_.WriteTo(ref output, _repeated_entranceInfos_codec);
		readLoadGymIds_.WriteTo(ref output, _repeated_readLoadGymIds_codec);
		lordGymGroupInfos_.WriteTo(ref output, _repeated_lordGymGroupInfos_codec);
		unlockLoadGymIds_.WriteTo(ref output, _repeated_unlockLoadGymIds_codec);
		lordGymPassRecords_.WriteTo(ref output, _repeated_lordGymPassRecords_codec);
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
		num += unlockLoadGymIds_.CalculateSize(_repeated_unlockLoadGymIds_codec);
		num += readLoadGymIds_.CalculateSize(_repeated_readLoadGymIds_codec);
		num += lordGymPassRecords_.CalculateSize(_repeated_lordGymPassRecords_codec);
		num += entranceInfos_.CalculateSize(_repeated_entranceInfos_codec);
		num += lordGymGroupInfos_.CalculateSize(_repeated_lordGymGroupInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LordGymInfoResponse other)
	{
		if (other != null)
		{
			unlockLoadGymIds_.Add((IEnumerable<int>)other.unlockLoadGymIds_);
			readLoadGymIds_.Add((IEnumerable<int>)other.readLoadGymIds_);
			lordGymPassRecords_.Add((IEnumerable<LordGymPassRecord>)other.lordGymPassRecords_);
			entranceInfos_.Add((IEnumerable<LordGymEntranceInfo>)other.entranceInfos_);
			lordGymGroupInfos_.Add((IEnumerable<LordGymGroupInfo>)other.lordGymGroupInfos_);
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
			case 42u:
				entranceInfos_.AddEntriesFrom(ref input, _repeated_entranceInfos_codec);
				break;
			case 88u:
			case 90u:
				readLoadGymIds_.AddEntriesFrom(ref input, _repeated_readLoadGymIds_codec);
				break;
			case 98u:
				lordGymGroupInfos_.AddEntriesFrom(ref input, _repeated_lordGymGroupInfos_codec);
				break;
			case 104u:
			case 106u:
				unlockLoadGymIds_.AddEntriesFrom(ref input, _repeated_unlockLoadGymIds_codec);
				break;
			case 122u:
				lordGymPassRecords_.AddEntriesFrom(ref input, _repeated_lordGymPassRecords_codec);
				break;
			}
		}
	}
}

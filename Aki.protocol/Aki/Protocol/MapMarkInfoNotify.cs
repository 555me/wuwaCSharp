using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MapMarkInfoNotify)]
public sealed class MapMarkInfoNotify : IMessage<MapMarkInfoNotify>, IMessage, IEquatable<MapMarkInfoNotify>, IDeepCloneable<MapMarkInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InfoListFieldNumber = 5;

	private static readonly FieldCodec<MarkPointInfo> _repeated_infoList_codec = FieldCodec.ForMessage<MarkPointInfo>(42u, MarkPointInfo.Parser);

	private readonly RepeatedField<MarkPointInfo> infoList_ = new RepeatedField<MarkPointInfo>();

	public const int ShowMarkIdsFieldNumber = 6;

	private static readonly FieldCodec<MapMarkShowInfo> _repeated_showMarkIds_codec = FieldCodec.ForMessage<MapMarkShowInfo>(50u, MapMarkShowInfo.Parser);

	private readonly RepeatedField<MapMarkShowInfo> showMarkIds_ = new RepeatedField<MapMarkShowInfo>();

	public const int UnlockMarkIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_unlockMarkIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> unlockMarkIds_ = new RepeatedField<int>();

	public const int EntityMapMarkInfoFieldNumber = 14;

	private static readonly FieldCodec<EntityMapMarkInfoPb> _repeated_entityMapMarkInfo_codec = FieldCodec.ForMessage<EntityMapMarkInfoPb>(114u, EntityMapMarkInfoPb.Parser);

	private readonly RepeatedField<EntityMapMarkInfoPb> entityMapMarkInfo_ = new RepeatedField<EntityMapMarkInfoPb>();

	public const int SystemMarkHideInfoFieldNumber = 2;

	private static readonly FieldCodec<SystemMarkHideInfoPb> _repeated_systemMarkHideInfo_codec = FieldCodec.ForMessage<SystemMarkHideInfoPb>(18u, SystemMarkHideInfoPb.Parser);

	private readonly RepeatedField<SystemMarkHideInfoPb> systemMarkHideInfo_ = new RepeatedField<SystemMarkHideInfoPb>();

	public const int CompleteMarkIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_completeMarkIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> completeMarkIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MarkPointInfo> InfoList => infoList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MapMarkShowInfo> ShowMarkIds => showMarkIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockMarkIds => unlockMarkIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EntityMapMarkInfoPb> EntityMapMarkInfo => entityMapMarkInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SystemMarkHideInfoPb> SystemMarkHideInfo => systemMarkHideInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CompleteMarkIds => completeMarkIds_;

	public static MapMarkInfoNotify Create()
	{
		return new MapMarkInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapMarkInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapMarkInfoNotify(MapMarkInfoNotify other)
		: this()
	{
		infoList_ = other.infoList_.Clone();
		showMarkIds_ = other.showMarkIds_.Clone();
		unlockMarkIds_ = other.unlockMarkIds_.Clone();
		entityMapMarkInfo_ = other.entityMapMarkInfo_.Clone();
		systemMarkHideInfo_ = other.systemMarkHideInfo_.Clone();
		completeMarkIds_ = other.completeMarkIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapMarkInfoNotify Clone()
	{
		return new MapMarkInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MapMarkInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MapMarkInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!infoList_.Equals(other.infoList_))
		{
			return false;
		}
		if (!showMarkIds_.Equals(other.showMarkIds_))
		{
			return false;
		}
		if (!unlockMarkIds_.Equals(other.unlockMarkIds_))
		{
			return false;
		}
		if (!entityMapMarkInfo_.Equals(other.entityMapMarkInfo_))
		{
			return false;
		}
		if (!systemMarkHideInfo_.Equals(other.systemMarkHideInfo_))
		{
			return false;
		}
		if (!completeMarkIds_.Equals(other.completeMarkIds_))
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
		num ^= ((object)infoList_).GetHashCode();
		num ^= ((object)showMarkIds_).GetHashCode();
		num ^= ((object)unlockMarkIds_).GetHashCode();
		num ^= ((object)entityMapMarkInfo_).GetHashCode();
		num ^= ((object)systemMarkHideInfo_).GetHashCode();
		num ^= ((object)completeMarkIds_).GetHashCode();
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
		systemMarkHideInfo_.WriteTo(ref output, _repeated_systemMarkHideInfo_codec);
		completeMarkIds_.WriteTo(ref output, _repeated_completeMarkIds_codec);
		infoList_.WriteTo(ref output, _repeated_infoList_codec);
		showMarkIds_.WriteTo(ref output, _repeated_showMarkIds_codec);
		unlockMarkIds_.WriteTo(ref output, _repeated_unlockMarkIds_codec);
		entityMapMarkInfo_.WriteTo(ref output, _repeated_entityMapMarkInfo_codec);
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
		num += infoList_.CalculateSize(_repeated_infoList_codec);
		num += showMarkIds_.CalculateSize(_repeated_showMarkIds_codec);
		num += unlockMarkIds_.CalculateSize(_repeated_unlockMarkIds_codec);
		num += entityMapMarkInfo_.CalculateSize(_repeated_entityMapMarkInfo_codec);
		num += systemMarkHideInfo_.CalculateSize(_repeated_systemMarkHideInfo_codec);
		num += completeMarkIds_.CalculateSize(_repeated_completeMarkIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MapMarkInfoNotify other)
	{
		if (other != null)
		{
			infoList_.Add((IEnumerable<MarkPointInfo>)other.infoList_);
			showMarkIds_.Add((IEnumerable<MapMarkShowInfo>)other.showMarkIds_);
			unlockMarkIds_.Add((IEnumerable<int>)other.unlockMarkIds_);
			entityMapMarkInfo_.Add((IEnumerable<EntityMapMarkInfoPb>)other.entityMapMarkInfo_);
			systemMarkHideInfo_.Add((IEnumerable<SystemMarkHideInfoPb>)other.systemMarkHideInfo_);
			completeMarkIds_.Add((IEnumerable<int>)other.completeMarkIds_);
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
			case 18u:
				systemMarkHideInfo_.AddEntriesFrom(ref input, _repeated_systemMarkHideInfo_codec);
				break;
			case 32u:
			case 34u:
				completeMarkIds_.AddEntriesFrom(ref input, _repeated_completeMarkIds_codec);
				break;
			case 42u:
				infoList_.AddEntriesFrom(ref input, _repeated_infoList_codec);
				break;
			case 50u:
				showMarkIds_.AddEntriesFrom(ref input, _repeated_showMarkIds_codec);
				break;
			case 72u:
			case 74u:
				unlockMarkIds_.AddEntriesFrom(ref input, _repeated_unlockMarkIds_codec);
				break;
			case 114u:
				entityMapMarkInfo_.AddEntriesFrom(ref input, _repeated_entityMapMarkInfo_codec);
				break;
			}
		}
	}
}

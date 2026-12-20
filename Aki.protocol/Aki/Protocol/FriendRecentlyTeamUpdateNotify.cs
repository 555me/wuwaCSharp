using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FriendRecentlyTeamUpdateNotify)]
public sealed class FriendRecentlyTeamUpdateNotify : IMessage<FriendRecentlyTeamUpdateNotify>, IMessage, IEquatable<FriendRecentlyTeamUpdateNotify>, IDeepCloneable<FriendRecentlyTeamUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AddInfosFieldNumber = 7;

	private static readonly FieldCodec<RecentlyTeamInfo> _repeated_addInfos_codec = FieldCodec.ForMessage<RecentlyTeamInfo>(58u, RecentlyTeamInfo.Parser);

	private readonly RepeatedField<RecentlyTeamInfo> addInfos_ = new RepeatedField<RecentlyTeamInfo>();

	public const int TimeUpdateFieldNumber = 13;

	private static readonly Codec<int, long> _map_timeUpdate_codec = new Codec<int, long>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt64(16u, 0L), 106u);

	private readonly MapField<int, long> timeUpdate_ = new MapField<int, long>();

	public const int RemoveIdsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_removeIds_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> removeIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RecentlyTeamInfo> AddInfos => addInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, long> TimeUpdate => timeUpdate_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RemoveIds => removeIds_;

	public static FriendRecentlyTeamUpdateNotify Create()
	{
		return new FriendRecentlyTeamUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FriendRecentlyTeamUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FriendRecentlyTeamUpdateNotify(FriendRecentlyTeamUpdateNotify other)
		: this()
	{
		addInfos_ = other.addInfos_.Clone();
		timeUpdate_ = other.timeUpdate_.Clone();
		removeIds_ = other.removeIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FriendRecentlyTeamUpdateNotify Clone()
	{
		return new FriendRecentlyTeamUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FriendRecentlyTeamUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FriendRecentlyTeamUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!addInfos_.Equals(other.addInfos_))
		{
			return false;
		}
		if (!TimeUpdate.Equals(other.TimeUpdate))
		{
			return false;
		}
		if (!removeIds_.Equals(other.removeIds_))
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
		num ^= ((object)addInfos_).GetHashCode();
		num ^= ((object)TimeUpdate).GetHashCode();
		num ^= ((object)removeIds_).GetHashCode();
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
		addInfos_.WriteTo(ref output, _repeated_addInfos_codec);
		removeIds_.WriteTo(ref output, _repeated_removeIds_codec);
		timeUpdate_.WriteTo(ref output, _map_timeUpdate_codec);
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
		num += addInfos_.CalculateSize(_repeated_addInfos_codec);
		num += timeUpdate_.CalculateSize(_map_timeUpdate_codec);
		num += removeIds_.CalculateSize(_repeated_removeIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FriendRecentlyTeamUpdateNotify other)
	{
		if (other != null)
		{
			addInfos_.Add((IEnumerable<RecentlyTeamInfo>)other.addInfos_);
			timeUpdate_.MergeFrom((IDictionary<int, long>)other.timeUpdate_);
			removeIds_.Add((IEnumerable<int>)other.removeIds_);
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
			case 58u:
				addInfos_.AddEntriesFrom(ref input, _repeated_addInfos_codec);
				break;
			case 96u:
			case 98u:
				removeIds_.AddEntriesFrom(ref input, _repeated_removeIds_codec);
				break;
			case 106u:
				timeUpdate_.AddEntriesFrom(ref input, _map_timeUpdate_codec);
				break;
			}
		}
	}
}

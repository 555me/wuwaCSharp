using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleFavorListNotify)]
public sealed class RoleFavorListNotify : IMessage<RoleFavorListNotify>, IMessage, IEquatable<RoleFavorListNotify>, IDeepCloneable<RoleFavorListNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FavorListFieldNumber = 14;

	private static readonly FieldCodec<RoleFavor> _repeated_favorList_codec = FieldCodec.ForMessage<RoleFavor>(114u, RoleFavor.Parser);

	private readonly RepeatedField<RoleFavor> favorList_ = new RepeatedField<RoleFavor>();

	public const int RoleConditionInfoMapFieldNumber = 9;

	private static readonly Codec<int, ConditionInfo> _map_roleConditionInfoMap_codec = new Codec<int, ConditionInfo>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<ConditionInfo>(18u, ConditionInfo.Parser), 74u);

	private readonly MapField<int, ConditionInfo> roleConditionInfoMap_ = new MapField<int, ConditionInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleFavor> FavorList => favorList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, ConditionInfo> RoleConditionInfoMap => roleConditionInfoMap_;

	public static RoleFavorListNotify Create()
	{
		return new RoleFavorListNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorListNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorListNotify(RoleFavorListNotify other)
		: this()
	{
		favorList_ = other.favorList_.Clone();
		roleConditionInfoMap_ = other.roleConditionInfoMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorListNotify Clone()
	{
		return new RoleFavorListNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleFavorListNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleFavorListNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!favorList_.Equals(other.favorList_))
		{
			return false;
		}
		if (!RoleConditionInfoMap.Equals(other.RoleConditionInfoMap))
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
		num ^= ((object)favorList_).GetHashCode();
		num ^= ((object)RoleConditionInfoMap).GetHashCode();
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
		roleConditionInfoMap_.WriteTo(ref output, _map_roleConditionInfoMap_codec);
		favorList_.WriteTo(ref output, _repeated_favorList_codec);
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
		num += favorList_.CalculateSize(_repeated_favorList_codec);
		num += roleConditionInfoMap_.CalculateSize(_map_roleConditionInfoMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleFavorListNotify other)
	{
		if (other != null)
		{
			favorList_.Add((IEnumerable<RoleFavor>)other.favorList_);
			roleConditionInfoMap_.MergeFrom((IDictionary<int, ConditionInfo>)other.roleConditionInfoMap_);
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
			case 74u:
				roleConditionInfoMap_.AddEntriesFrom(ref input, _map_roleConditionInfoMap_codec);
				break;
			case 114u:
				favorList_.AddEntriesFrom(ref input, _repeated_favorList_codec);
				break;
			}
		}
	}
}

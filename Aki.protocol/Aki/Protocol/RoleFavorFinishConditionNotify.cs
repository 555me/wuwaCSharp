using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleFavorFinishConditionNotify)]
public sealed class RoleFavorFinishConditionNotify : IMessage<RoleFavorFinishConditionNotify>, IMessage, IEquatable<RoleFavorFinishConditionNotify>, IDeepCloneable<RoleFavorFinishConditionNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleConditionInfoMapFieldNumber = 12;

	private static readonly Codec<int, ConditionInfo> _map_roleConditionInfoMap_codec = new Codec<int, ConditionInfo>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<ConditionInfo>(18u, ConditionInfo.Parser), 98u);

	private readonly MapField<int, ConditionInfo> roleConditionInfoMap_ = new MapField<int, ConditionInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, ConditionInfo> RoleConditionInfoMap => roleConditionInfoMap_;

	public static RoleFavorFinishConditionNotify Create()
	{
		return new RoleFavorFinishConditionNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorFinishConditionNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorFinishConditionNotify(RoleFavorFinishConditionNotify other)
		: this()
	{
		roleConditionInfoMap_ = other.roleConditionInfoMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorFinishConditionNotify Clone()
	{
		return new RoleFavorFinishConditionNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleFavorFinishConditionNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleFavorFinishConditionNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		num += roleConditionInfoMap_.CalculateSize(_map_roleConditionInfoMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleFavorFinishConditionNotify other)
	{
		if (other != null)
		{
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
			if (num != 98)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				roleConditionInfoMap_.AddEntriesFrom(ref input, _map_roleConditionInfoMap_codec);
			}
		}
	}
}

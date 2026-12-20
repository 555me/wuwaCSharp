using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LevelPlayVarListResponse)]
public sealed class LevelPlayVarListResponse : IMessage<LevelPlayVarListResponse>, IMessage, IEquatable<LevelPlayVarListResponse>, IDeepCloneable<LevelPlayVarListResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelPlayVarInfosFieldNumber = 12;

	private static readonly Codec<int, LevelPlayVarInfo> _map_levelPlayVarInfos_codec = new Codec<int, LevelPlayVarInfo>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<LevelPlayVarInfo>(18u, LevelPlayVarInfo.Parser), 98u);

	private readonly MapField<int, LevelPlayVarInfo> levelPlayVarInfos_ = new MapField<int, LevelPlayVarInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, LevelPlayVarInfo> LevelPlayVarInfos => levelPlayVarInfos_;

	public static LevelPlayVarListResponse Create()
	{
		return new LevelPlayVarListResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayVarListResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayVarListResponse(LevelPlayVarListResponse other)
		: this()
	{
		levelPlayVarInfos_ = other.levelPlayVarInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayVarListResponse Clone()
	{
		return new LevelPlayVarListResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LevelPlayVarListResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LevelPlayVarListResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!LevelPlayVarInfos.Equals(other.LevelPlayVarInfos))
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
		num ^= ((object)LevelPlayVarInfos).GetHashCode();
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
		levelPlayVarInfos_.WriteTo(ref output, _map_levelPlayVarInfos_codec);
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
		num += levelPlayVarInfos_.CalculateSize(_map_levelPlayVarInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LevelPlayVarListResponse other)
	{
		if (other != null)
		{
			levelPlayVarInfos_.MergeFrom((IDictionary<int, LevelPlayVarInfo>)other.levelPlayVarInfos_);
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
				levelPlayVarInfos_.AddEntriesFrom(ref input, _map_levelPlayVarInfos_codec);
			}
		}
	}
}

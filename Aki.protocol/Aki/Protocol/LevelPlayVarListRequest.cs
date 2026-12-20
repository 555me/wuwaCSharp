using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LevelPlayVarListRequest)]
public sealed class LevelPlayVarListRequest : IMessage<LevelPlayVarListRequest>, IMessage, IEquatable<LevelPlayVarListRequest>, IDeepCloneable<LevelPlayVarListRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelPlayVarQueriesFieldNumber = 6;

	private static readonly FieldCodec<LevelPlayVarQuery> _repeated_levelPlayVarQueries_codec = FieldCodec.ForMessage<LevelPlayVarQuery>(50u, LevelPlayVarQuery.Parser);

	private readonly RepeatedField<LevelPlayVarQuery> levelPlayVarQueries_ = new RepeatedField<LevelPlayVarQuery>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LevelPlayVarQuery> LevelPlayVarQueries => levelPlayVarQueries_;

	public static LevelPlayVarListRequest Create()
	{
		return new LevelPlayVarListRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayVarListRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayVarListRequest(LevelPlayVarListRequest other)
		: this()
	{
		levelPlayVarQueries_ = other.levelPlayVarQueries_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayVarListRequest Clone()
	{
		return new LevelPlayVarListRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LevelPlayVarListRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LevelPlayVarListRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!levelPlayVarQueries_.Equals(other.levelPlayVarQueries_))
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
		num ^= ((object)levelPlayVarQueries_).GetHashCode();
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
		levelPlayVarQueries_.WriteTo(ref output, _repeated_levelPlayVarQueries_codec);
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
		num += levelPlayVarQueries_.CalculateSize(_repeated_levelPlayVarQueries_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LevelPlayVarListRequest other)
	{
		if (other != null)
		{
			levelPlayVarQueries_.Add((IEnumerable<LevelPlayVarQuery>)other.levelPlayVarQueries_);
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
			if (num != 50)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				levelPlayVarQueries_.AddEntriesFrom(ref input, _repeated_levelPlayVarQueries_codec);
			}
		}
	}
}

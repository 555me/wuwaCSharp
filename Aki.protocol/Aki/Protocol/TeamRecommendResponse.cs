using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TeamRecommendResponse)]
public sealed class TeamRecommendResponse : IMessage<TeamRecommendResponse>, IMessage, IEquatable<TeamRecommendResponse>, IDeepCloneable<TeamRecommendResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TeamRecommendListFieldNumber = 6;

	private static readonly FieldCodec<TeamRecommendRole> _repeated_teamRecommendList_codec = FieldCodec.ForMessage<TeamRecommendRole>(50u, TeamRecommendRole.Parser);

	private readonly RepeatedField<TeamRecommendRole> teamRecommendList_ = new RepeatedField<TeamRecommendRole>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TeamRecommendRole> TeamRecommendList => teamRecommendList_;

	public static TeamRecommendResponse Create()
	{
		return new TeamRecommendResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamRecommendResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamRecommendResponse(TeamRecommendResponse other)
		: this()
	{
		teamRecommendList_ = other.teamRecommendList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamRecommendResponse Clone()
	{
		return new TeamRecommendResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TeamRecommendResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TeamRecommendResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!teamRecommendList_.Equals(other.teamRecommendList_))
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
		num ^= ((object)teamRecommendList_).GetHashCode();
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
		teamRecommendList_.WriteTo(ref output, _repeated_teamRecommendList_codec);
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
		num += teamRecommendList_.CalculateSize(_repeated_teamRecommendList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TeamRecommendResponse other)
	{
		if (other != null)
		{
			teamRecommendList_.Add((IEnumerable<TeamRecommendRole>)other.teamRecommendList_);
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
				teamRecommendList_.AddEntriesFrom(ref input, _repeated_teamRecommendList_codec);
			}
		}
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewTowerRecommendLevel : IMessage<NewTowerRecommendLevel>, IMessage, IEquatable<NewTowerRecommendLevel>, IDeepCloneable<NewTowerRecommendLevel>, IBufferMessage
{
	private static readonly MessageParser<NewTowerRecommendLevel> _parser = new MessageParser<NewTowerRecommendLevel>((Func<NewTowerRecommendLevel>)(() => new NewTowerRecommendLevel()));

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int RecommendIdFieldNumber = 2;

	private int recommendId_;

	public const int RecommendTeamsFieldNumber = 3;

	private static readonly FieldCodec<NewTowerRecommendTeam> _repeated_recommendTeams_codec = FieldCodec.ForMessage<NewTowerRecommendTeam>(26u, NewTowerRecommendTeam.Parser);

	private readonly RepeatedField<NewTowerRecommendTeam> recommendTeams_ = new RepeatedField<NewTowerRecommendTeam>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NewTowerRecommendLevel> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelId
	{
		get
		{
			return levelId_;
		}
		set
		{
			levelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RecommendId
	{
		get
		{
			return recommendId_;
		}
		set
		{
			recommendId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NewTowerRecommendTeam> RecommendTeams => recommendTeams_;

	public static NewTowerRecommendLevel Create()
	{
		return new NewTowerRecommendLevel();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerRecommendLevel()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerRecommendLevel(NewTowerRecommendLevel other)
		: this()
	{
		levelId_ = other.levelId_;
		recommendId_ = other.recommendId_;
		recommendTeams_ = other.recommendTeams_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerRecommendLevel Clone()
	{
		return new NewTowerRecommendLevel(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTowerRecommendLevel);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTowerRecommendLevel other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (RecommendId != other.RecommendId)
		{
			return false;
		}
		if (!recommendTeams_.Equals(other.recommendTeams_))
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (RecommendId != 0)
		{
			num ^= RecommendId.GetHashCode();
		}
		num ^= ((object)recommendTeams_).GetHashCode();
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
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelId);
		}
		if (RecommendId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RecommendId);
		}
		recommendTeams_.WriteTo(ref output, _repeated_recommendTeams_codec);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (RecommendId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecommendId);
		}
		num += recommendTeams_.CalculateSize(_repeated_recommendTeams_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTowerRecommendLevel other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.RecommendId != 0)
			{
				RecommendId = other.RecommendId;
			}
			recommendTeams_.Add((IEnumerable<NewTowerRecommendTeam>)other.recommendTeams_);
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
			case 8u:
				LevelId = input.ReadInt32();
				break;
			case 16u:
				RecommendId = input.ReadInt32();
				break;
			case 26u:
				recommendTeams_.AddEntriesFrom(ref input, _repeated_recommendTeams_codec);
				break;
			}
		}
	}
}

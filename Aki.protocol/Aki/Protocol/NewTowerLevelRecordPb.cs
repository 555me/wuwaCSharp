using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewTowerLevelRecordPb : IMessage<NewTowerLevelRecordPb>, IMessage, IEquatable<NewTowerLevelRecordPb>, IDeepCloneable<NewTowerLevelRecordPb>, IBufferMessage
{
	private static readonly MessageParser<NewTowerLevelRecordPb> _parser = new MessageParser<NewTowerLevelRecordPb>((Func<NewTowerLevelRecordPb>)(() => new NewTowerLevelRecordPb()));

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int NewTowerTeamRecordPbsFieldNumber = 2;

	private static readonly FieldCodec<NewTowerTeamRecordPb> _repeated_newTowerTeamRecordPbs_codec = FieldCodec.ForMessage<NewTowerTeamRecordPb>(18u, NewTowerTeamRecordPb.Parser);

	private readonly RepeatedField<NewTowerTeamRecordPb> newTowerTeamRecordPbs_ = new RepeatedField<NewTowerTeamRecordPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NewTowerLevelRecordPb> Parser => _parser;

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
	public RepeatedField<NewTowerTeamRecordPb> NewTowerTeamRecordPbs => newTowerTeamRecordPbs_;

	public static NewTowerLevelRecordPb Create()
	{
		return new NewTowerLevelRecordPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerLevelRecordPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerLevelRecordPb(NewTowerLevelRecordPb other)
		: this()
	{
		levelId_ = other.levelId_;
		newTowerTeamRecordPbs_ = other.newTowerTeamRecordPbs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerLevelRecordPb Clone()
	{
		return new NewTowerLevelRecordPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTowerLevelRecordPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTowerLevelRecordPb other)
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
		if (!newTowerTeamRecordPbs_.Equals(other.newTowerTeamRecordPbs_))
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
		num ^= ((object)newTowerTeamRecordPbs_).GetHashCode();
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
		newTowerTeamRecordPbs_.WriteTo(ref output, _repeated_newTowerTeamRecordPbs_codec);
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
		num += newTowerTeamRecordPbs_.CalculateSize(_repeated_newTowerTeamRecordPbs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTowerLevelRecordPb other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			newTowerTeamRecordPbs_.Add((IEnumerable<NewTowerTeamRecordPb>)other.newTowerTeamRecordPbs_);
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
			case 18u:
				newTowerTeamRecordPbs_.AddEntriesFrom(ref input, _repeated_newTowerTeamRecordPbs_codec);
				break;
			}
		}
	}
}

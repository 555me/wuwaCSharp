using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhotoFightLevelPb : IMessage<PhotoFightLevelPb>, IMessage, IEquatable<PhotoFightLevelPb>, IDeepCloneable<PhotoFightLevelPb>, IBufferMessage
{
	private static readonly MessageParser<PhotoFightLevelPb> _parser = new MessageParser<PhotoFightLevelPb>((Func<PhotoFightLevelPb>)(() => new PhotoFightLevelPb()));

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int InstIdFieldNumber = 2;

	private int instId_;

	public const int RolesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_roles_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> roles_ = new RepeatedField<int>();

	public const int ClearTimesFieldNumber = 4;

	private int clearTimes_;

	public const int IsOpenFieldNumber = 5;

	private bool isOpen_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhotoFightLevelPb> Parser => _parser;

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
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Roles => roles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ClearTimes
	{
		get
		{
			return clearTimes_;
		}
		set
		{
			clearTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsOpen
	{
		get
		{
			return isOpen_;
		}
		set
		{
			isOpen_ = value;
		}
	}

	public static PhotoFightLevelPb Create()
	{
		return new PhotoFightLevelPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoFightLevelPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoFightLevelPb(PhotoFightLevelPb other)
		: this()
	{
		levelId_ = other.levelId_;
		instId_ = other.instId_;
		roles_ = other.roles_.Clone();
		clearTimes_ = other.clearTimes_;
		isOpen_ = other.isOpen_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoFightLevelPb Clone()
	{
		return new PhotoFightLevelPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhotoFightLevelPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhotoFightLevelPb other)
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
		if (InstId != other.InstId)
		{
			return false;
		}
		if (!roles_.Equals(other.roles_))
		{
			return false;
		}
		if (ClearTimes != other.ClearTimes)
		{
			return false;
		}
		if (IsOpen != other.IsOpen)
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		num ^= ((object)roles_).GetHashCode();
		if (ClearTimes != 0)
		{
			num ^= ClearTimes.GetHashCode();
		}
		if (IsOpen)
		{
			num ^= IsOpen.GetHashCode();
		}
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
		if (InstId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(InstId);
		}
		roles_.WriteTo(ref output, _repeated_roles_codec);
		if (ClearTimes != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ClearTimes);
		}
		if (IsOpen)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsOpen);
		}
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		num += roles_.CalculateSize(_repeated_roles_codec);
		if (ClearTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClearTimes);
		}
		if (IsOpen)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhotoFightLevelPb other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			roles_.Add((IEnumerable<int>)other.roles_);
			if (other.ClearTimes != 0)
			{
				ClearTimes = other.ClearTimes;
			}
			if (other.IsOpen)
			{
				IsOpen = other.IsOpen;
			}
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
				InstId = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				roles_.AddEntriesFrom(ref input, _repeated_roles_codec);
				break;
			case 32u:
				ClearTimes = input.ReadInt32();
				break;
			case 40u:
				IsOpen = input.ReadBool();
				break;
			}
		}
	}
}

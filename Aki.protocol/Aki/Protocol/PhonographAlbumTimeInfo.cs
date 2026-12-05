using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhonographAlbumTimeInfo : IMessage<PhonographAlbumTimeInfo>, IMessage, IEquatable<PhonographAlbumTimeInfo>, IDeepCloneable<PhonographAlbumTimeInfo>, IBufferMessage
{
	private static readonly MessageParser<PhonographAlbumTimeInfo> _parser = new MessageParser<PhonographAlbumTimeInfo>((Func<PhonographAlbumTimeInfo>)(() => new PhonographAlbumTimeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int AlbumIdFieldNumber = 1;

	private int albumId_;

	public const int BeginTimeFieldNumber = 2;

	private long beginTime_;

	public const int EndTimeFieldNumber = 3;

	private long endTime_;

	public const int MusicIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_musicIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> musicIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhonographAlbumTimeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AlbumId
	{
		get
		{
			return albumId_;
		}
		set
		{
			albumId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BeginTime
	{
		get
		{
			return beginTime_;
		}
		set
		{
			beginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MusicIds => musicIds_;

	public static PhonographAlbumTimeInfo Create()
	{
		return new PhonographAlbumTimeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhonographAlbumTimeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhonographAlbumTimeInfo(PhonographAlbumTimeInfo other)
		: this()
	{
		albumId_ = other.albumId_;
		beginTime_ = other.beginTime_;
		endTime_ = other.endTime_;
		musicIds_ = other.musicIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhonographAlbumTimeInfo Clone()
	{
		return new PhonographAlbumTimeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhonographAlbumTimeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhonographAlbumTimeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AlbumId != other.AlbumId)
		{
			return false;
		}
		if (BeginTime != other.BeginTime)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (!musicIds_.Equals(other.musicIds_))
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
		if (AlbumId != 0)
		{
			num ^= AlbumId.GetHashCode();
		}
		if (BeginTime != 0L)
		{
			num ^= BeginTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		num ^= ((object)musicIds_).GetHashCode();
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
		if (AlbumId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(AlbumId);
		}
		if (BeginTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(BeginTime);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(EndTime);
		}
		musicIds_.WriteTo(ref output, _repeated_musicIds_codec);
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
		if (AlbumId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AlbumId);
		}
		if (BeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		num += musicIds_.CalculateSize(_repeated_musicIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhonographAlbumTimeInfo other)
	{
		if (other != null)
		{
			if (other.AlbumId != 0)
			{
				AlbumId = other.AlbumId;
			}
			if (other.BeginTime != 0L)
			{
				BeginTime = other.BeginTime;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			musicIds_.Add((IEnumerable<int>)other.musicIds_);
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
				AlbumId = input.ReadInt32();
				break;
			case 16u:
				BeginTime = input.ReadInt64();
				break;
			case 24u:
				EndTime = input.ReadInt64();
				break;
			case 32u:
			case 34u:
				musicIds_.AddEntriesFrom(ref input, _repeated_musicIds_codec);
				break;
			}
		}
	}
}

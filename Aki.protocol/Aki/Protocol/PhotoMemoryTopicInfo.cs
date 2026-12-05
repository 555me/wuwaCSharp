using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhotoMemoryTopicInfo : IMessage<PhotoMemoryTopicInfo>, IMessage, IEquatable<PhotoMemoryTopicInfo>, IDeepCloneable<PhotoMemoryTopicInfo>, IBufferMessage
{
	private static readonly MessageParser<PhotoMemoryTopicInfo> _parser = new MessageParser<PhotoMemoryTopicInfo>((Func<PhotoMemoryTopicInfo>)(() => new PhotoMemoryTopicInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int CollectInfosFieldNumber = 2;

	private static readonly FieldCodec<PhotoMemoryCollectInfo> _repeated_collectInfos_codec = FieldCodec.ForMessage<PhotoMemoryCollectInfo>(18u, PhotoMemoryCollectInfo.Parser);

	private readonly RepeatedField<PhotoMemoryCollectInfo> collectInfos_ = new RepeatedField<PhotoMemoryCollectInfo>();

	public const int IsUnlockFieldNumber = 3;

	private bool isUnlock_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhotoMemoryTopicInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhotoMemoryCollectInfo> CollectInfos => collectInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUnlock
	{
		get
		{
			return isUnlock_;
		}
		set
		{
			isUnlock_ = value;
		}
	}

	public static PhotoMemoryTopicInfo Create()
	{
		return new PhotoMemoryTopicInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoMemoryTopicInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoMemoryTopicInfo(PhotoMemoryTopicInfo other)
		: this()
	{
		id_ = other.id_;
		collectInfos_ = other.collectInfos_.Clone();
		isUnlock_ = other.isUnlock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoMemoryTopicInfo Clone()
	{
		return new PhotoMemoryTopicInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhotoMemoryTopicInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhotoMemoryTopicInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (!collectInfos_.Equals(other.collectInfos_))
		{
			return false;
		}
		if (IsUnlock != other.IsUnlock)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= ((object)collectInfos_).GetHashCode();
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		collectInfos_.WriteTo(ref output, _repeated_collectInfos_codec);
		if (IsUnlock)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsUnlock);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += collectInfos_.CalculateSize(_repeated_collectInfos_codec);
		if (IsUnlock)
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
	public void MergeFrom(PhotoMemoryTopicInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			collectInfos_.Add((IEnumerable<PhotoMemoryCollectInfo>)other.collectInfos_);
			if (other.IsUnlock)
			{
				IsUnlock = other.IsUnlock;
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
				Id = input.ReadInt32();
				break;
			case 18u:
				collectInfos_.AddEntriesFrom(ref input, _repeated_collectInfos_codec);
				break;
			case 24u:
				IsUnlock = input.ReadBool();
				break;
			}
		}
	}
}

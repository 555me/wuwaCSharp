using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SolarSchoolGalleryUpdateNotify)]
public sealed class SolarSchoolGalleryUpdateNotify : IMessage<SolarSchoolGalleryUpdateNotify>, IMessage, IEquatable<SolarSchoolGalleryUpdateNotify>, IDeepCloneable<SolarSchoolGalleryUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 5;

	private int activityId_;

	public const int GalleryFieldNumber = 7;

	private static readonly FieldCodec<SolarSchoolGalleryPb> _repeated_gallery_codec = FieldCodec.ForMessage<SolarSchoolGalleryPb>(58u, SolarSchoolGalleryPb.Parser);

	private readonly RepeatedField<SolarSchoolGalleryPb> gallery_ = new RepeatedField<SolarSchoolGalleryPb>();

	public const int GalleryEntryUnlockedFieldNumber = 6;

	private bool galleryEntryUnlocked_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolGalleryPb> Gallery => gallery_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GalleryEntryUnlocked
	{
		get
		{
			return galleryEntryUnlocked_;
		}
		set
		{
			galleryEntryUnlocked_ = value;
		}
	}

	public static SolarSchoolGalleryUpdateNotify Create()
	{
		return new SolarSchoolGalleryUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolGalleryUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolGalleryUpdateNotify(SolarSchoolGalleryUpdateNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		gallery_ = other.gallery_.Clone();
		galleryEntryUnlocked_ = other.galleryEntryUnlocked_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolGalleryUpdateNotify Clone()
	{
		return new SolarSchoolGalleryUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolGalleryUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolGalleryUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!gallery_.Equals(other.gallery_))
		{
			return false;
		}
		if (GalleryEntryUnlocked != other.GalleryEntryUnlocked)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= ((object)gallery_).GetHashCode();
		if (GalleryEntryUnlocked)
		{
			num ^= GalleryEntryUnlocked.GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ActivityId);
		}
		if (GalleryEntryUnlocked)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(GalleryEntryUnlocked);
		}
		gallery_.WriteTo(ref output, _repeated_gallery_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += gallery_.CalculateSize(_repeated_gallery_codec);
		if (GalleryEntryUnlocked)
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
	public void MergeFrom(SolarSchoolGalleryUpdateNotify other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			gallery_.Add((IEnumerable<SolarSchoolGalleryPb>)other.gallery_);
			if (other.GalleryEntryUnlocked)
			{
				GalleryEntryUnlocked = other.GalleryEntryUnlocked;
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
			case 40u:
				ActivityId = input.ReadInt32();
				break;
			case 48u:
				GalleryEntryUnlocked = input.ReadBool();
				break;
			case 58u:
				gallery_.AddEntriesFrom(ref input, _repeated_gallery_codec);
				break;
			}
		}
	}
}

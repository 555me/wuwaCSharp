using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolActivityPb : IMessage<SolarSchoolActivityPb>, IMessage, IEquatable<SolarSchoolActivityPb>, IDeepCloneable<SolarSchoolActivityPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TaskTypeFieldNumber = 2;

	private static readonly FieldCodec<SolarSchoolTaskTypePb> _repeated_taskType_codec = FieldCodec.ForMessage<SolarSchoolTaskTypePb>(18u, SolarSchoolTaskTypePb.Parser);

	private readonly RepeatedField<SolarSchoolTaskTypePb> taskType_ = new RepeatedField<SolarSchoolTaskTypePb>();

	public const int GalleryFieldNumber = 3;

	private static readonly FieldCodec<SolarSchoolGalleryPb> _repeated_gallery_codec = FieldCodec.ForMessage<SolarSchoolGalleryPb>(26u, SolarSchoolGalleryPb.Parser);

	private readonly RepeatedField<SolarSchoolGalleryPb> gallery_ = new RepeatedField<SolarSchoolGalleryPb>();

	public const int SavePreviewFieldNumber = 4;

	private static readonly FieldCodec<SolarSchoolSavePreviewPb> _repeated_savePreview_codec = FieldCodec.ForMessage<SolarSchoolSavePreviewPb>(34u, SolarSchoolSavePreviewPb.Parser);

	private readonly RepeatedField<SolarSchoolSavePreviewPb> savePreview_ = new RepeatedField<SolarSchoolSavePreviewPb>();

	public const int GalleryEntryUnlockedFieldNumber = 5;

	private bool galleryEntryUnlocked_;

	public const int LimitTaskProgressRewardedFieldNumber = 6;

	private bool limitTaskProgressRewarded_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolTaskTypePb> TaskType => taskType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolGalleryPb> Gallery => gallery_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolSavePreviewPb> SavePreview => savePreview_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LimitTaskProgressRewarded
	{
		get
		{
			return limitTaskProgressRewarded_;
		}
		set
		{
			limitTaskProgressRewarded_ = value;
		}
	}

	public static SolarSchoolActivityPb Create()
	{
		return new SolarSchoolActivityPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolActivityPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolActivityPb(SolarSchoolActivityPb other)
		: this()
	{
		taskType_ = other.taskType_.Clone();
		gallery_ = other.gallery_.Clone();
		savePreview_ = other.savePreview_.Clone();
		galleryEntryUnlocked_ = other.galleryEntryUnlocked_;
		limitTaskProgressRewarded_ = other.limitTaskProgressRewarded_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolActivityPb Clone()
	{
		return new SolarSchoolActivityPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolActivityPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolActivityPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!taskType_.Equals(other.taskType_))
		{
			return false;
		}
		if (!gallery_.Equals(other.gallery_))
		{
			return false;
		}
		if (!savePreview_.Equals(other.savePreview_))
		{
			return false;
		}
		if (GalleryEntryUnlocked != other.GalleryEntryUnlocked)
		{
			return false;
		}
		if (LimitTaskProgressRewarded != other.LimitTaskProgressRewarded)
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
		num ^= ((object)taskType_).GetHashCode();
		num ^= ((object)gallery_).GetHashCode();
		num ^= ((object)savePreview_).GetHashCode();
		if (GalleryEntryUnlocked)
		{
			num ^= GalleryEntryUnlocked.GetHashCode();
		}
		if (LimitTaskProgressRewarded)
		{
			num ^= LimitTaskProgressRewarded.GetHashCode();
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
		taskType_.WriteTo(ref output, _repeated_taskType_codec);
		gallery_.WriteTo(ref output, _repeated_gallery_codec);
		savePreview_.WriteTo(ref output, _repeated_savePreview_codec);
		if (GalleryEntryUnlocked)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(GalleryEntryUnlocked);
		}
		if (LimitTaskProgressRewarded)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(LimitTaskProgressRewarded);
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
		num += taskType_.CalculateSize(_repeated_taskType_codec);
		num += gallery_.CalculateSize(_repeated_gallery_codec);
		num += savePreview_.CalculateSize(_repeated_savePreview_codec);
		if (GalleryEntryUnlocked)
		{
			num += 2;
		}
		if (LimitTaskProgressRewarded)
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
	public void MergeFrom(SolarSchoolActivityPb other)
	{
		if (other != null)
		{
			taskType_.Add((IEnumerable<SolarSchoolTaskTypePb>)other.taskType_);
			gallery_.Add((IEnumerable<SolarSchoolGalleryPb>)other.gallery_);
			savePreview_.Add((IEnumerable<SolarSchoolSavePreviewPb>)other.savePreview_);
			if (other.GalleryEntryUnlocked)
			{
				GalleryEntryUnlocked = other.GalleryEntryUnlocked;
			}
			if (other.LimitTaskProgressRewarded)
			{
				LimitTaskProgressRewarded = other.LimitTaskProgressRewarded;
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
			case 18u:
				taskType_.AddEntriesFrom(ref input, _repeated_taskType_codec);
				break;
			case 26u:
				gallery_.AddEntriesFrom(ref input, _repeated_gallery_codec);
				break;
			case 34u:
				savePreview_.AddEntriesFrom(ref input, _repeated_savePreview_codec);
				break;
			case 40u:
				GalleryEntryUnlocked = input.ReadBool();
				break;
			case 48u:
				LimitTaskProgressRewarded = input.ReadBool();
				break;
			}
		}
	}
}
